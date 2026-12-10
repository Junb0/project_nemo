using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;
using UniRx;
using UnityEngine.SceneManagement;
using Unity.Mathematics;
using System.Linq;

// Namo의 피격 데미지 계산, 사망, 보호막·회복·체력바, 손 공격 데미지, 데미지 점수. Namo는 partial 클래스로 나뉘어 있다(본체·필드는 Namo.cs).
public abstract partial class Namo
{
    public float GetIsEnemyHitDamage()
    {
        return isEnemyHitdamage;
    }

    public void AddKnockBackGuard(float guard)
    {
        knockbackGuard += guard;
    }

    public void AddDamageScore(float score)
    {
        damageScore += score;
    }
    public float GetDamageScore()
    {
        return damageScore;
    }
    public void SetDie()
    {
        SetHp(0);
        //Dead 의 시스템 관리 필요
        
        if(parentNamo != null)
        {
            parentNamo.RemoveSummonNamo(this);
        }
        OnDie.OnNext(this);
        gameObject.SetActive(false);
    }
    virtual public float GetDamage(float damage, float CriticalPersent, float CriticalPower, Namo attacker, float persent, AttType attType = AttType.Melee)
    {
        float poisonDamage = 0;
        float fireDamage = 0;
        bool isCritical = CriticalPersent > UnityEngine.Random.Range(0, 100);
        if (attacker != null)
        {
            hitEnemyRecent = attacker.GetMyTransform().GetComponent<Namo>();

            float critMultiplier = isCritical ? (CriticalPower + 100) / 100f : 1f;

            poisonDamage = damage * attacker.GetStat(NamoStat.StatType.k_Poison) / 2f * persent / 100f * critMultiplier;
            fireDamage = damage * attacker.GetStat(NamoStat.StatType.k_Fire) * 0.3f * persent / 100f * critMultiplier;
        }

        damage = damage * ((Mathf.Max(0, 100 - GetDef())) / 100);

        damage *= Mathf.Max(0, 100 - resistGuard[attType]) / 100;

        damage *= Mathf.Max(0, 100 - statData.guard) / 100;

        if(damageChains != null)
        foreach (var chain in damageChains)
        {
            if(chain == null) continue;
            DamageChainData data = new DamageChainData();
            data.myNamo = this;
            data.damage = damage;
            data.isCritical = isCritical;
            data.attacker = attacker;
            data.poisonDamage = poisonDamage;
            data.fireDamage = fireDamage;
            data.attType = attType;
            data = chain.OnDamageChain(data);
            damage = data.damage;
            poisonDamage = data.poisonDamage;
            fireDamage = data.fireDamage;
        }
        if(attacker != null && attacker.damageAttackerChains != null)
        foreach (var chain in attacker.damageAttackerChains)
        {
            DamageChainData data = new DamageChainData();
            data.myNamo = this;
            data.damage = damage;
            data.isCritical = isCritical;
            data.attacker = attacker;
            data.poisonDamage = poisonDamage;
            data.fireDamage = fireDamage;
            data.attType = attType;
            data = chain.OnDamageChain(data);
            damage = data.damage;
            poisonDamage = data.poisonDamage;
            fireDamage = data.fireDamage;
        }

        GetStateDamage(ref damage);
        if(attType == AttType.Poison)
        {
            damage = damage * persent / 100;
            if (damage >= 0.1f)
                GetComponentInParent<DamageManager>().ShowPoison(transform, damage, GetMyTeam());
        }
        else if(attType == AttType.Fire)
        {
            damage = damage * persent / 100;
            if (damage >= 0.1f)
                GetComponentInParent<DamageManager>().ShowFire(transform, damage, GetMyTeam());
        }
        else if (isCritical)
        {
            damage = damage * persent / 100 * ((CriticalPower + 100) / 100);
            if (damage >= 0.1f)
                GetComponentInParent<DamageManager>().ShowCritDamage(transform, damage, GetMyTeam());
        }
        else
        {
            damage = damage * persent / 100;
            if (damage >= 0.1f)
                GetComponentInParent<DamageManager>().ShowDamage(transform, damage, GetMyTeam());
        }
        
        if(attacker != null)
        {
            if (attacker.GetStat(NamoStat.StatType.k_Poison) > 0 && !attacker.poisonDamageDisabled && attacker.GetMyTeam() != GetMyTeam())
            {
                poisonComponent.AddPoison(poisonDamage);
            }
            if (attacker.GetStat(NamoStat.StatType.k_Fire) > 0 && attacker.GetMyTeam() != GetMyTeam() && fireDamage > 0)
            {
                GetDamage(fireDamage, 0, 0, null, 100, AttType.Fire);
            }
            if(attacker.GetAttackState() != null)
            {
                foreach(var buf in attacker.GetAttackState())
                {
                    AddState(buf);
                }
            }
        }
        if (shield > 0)
        {
            shield -= damage;
            if (shield < 0)
            {
                hp -= -shield;
                shield = 0;
            }
            else
            {
                hp -= 0;
            }
        }
        else
        {
            hp -= damage;
            OnHitDamage.OnNext((attacker,damage));
        }

        TakeDamageOperate();
        UpdateHpBar();

        if (attacker != null)
        {
            attacker.AddDamageScore(damage);
            attacker.HitEnemyOperate(damage, this);
        }

        if (hp <= 0) Dead();
        return damage;
    }
    public void GetStateDamage(ref float damage)
    {
        damage *= GetStat(NamoStat.StatType.HitDamageScale);
    }    
    public void AddShield(float persent)
    {
        shield += hpm * persent / 100;
        UpdateHpBar();
        GetComponentInParent<DamageManager>().ShowShield(transform, shield, GetMyTeam());
    }
    public float GetShield()
    {
        return shield;
    }
    public void UpdateHpBar()
    {
        if (hp > hpm) hp = hpm;
        if (hpbar == null) return;
        if (!hpbar.gameObject.activeSelf)
        {
            if (hp < hpm || shield > 0)
            {
                hpbar.gameObject.SetActive(true);
                hpbarOutline.gameObject.SetActive(true);
            }
        }
        if (hpm != 0)
        {
            if (shield > 0)
            {
                float realHpm = Mathf.Max(hp + shield, hpm);
                hpbar.localScale = Vector3.one + Vector3.right * hp / realHpm - Vector3.right;
                shieldbar.localScale = Vector3.one + Vector3.right * shield / realHpm - Vector3.right;
                shieldbar.transform.localPosition = Vector3.right * (0.28f * (hp / realHpm) - 0.14f);
                shieldbar.gameObject.SetActive(true);
            }
            else
            {
                hpbar.localScale = Vector3.one + Vector3.right * this.hp / this.hpm - Vector3.right;
                shieldbar.gameObject.SetActive(false);

            }
        }
    }
    public void GetHeal(float heal)
    {
        hp += heal * healPercent / 100f;
        UpdateHpBar();
        GetComponentInParent<DamageManager>().ShowHeal(transform, heal, GetMyTeam());
    }
    private void Dead()
    {
        DeadEventCheck();
        OnDieCheck.OnNext(this);
        if (GetHp() <= 0)
        {
            DeadCallEvent();
            gameObject.SetActive(false);
        }
    }
    private void DeadEventCheck()
    {
        foreach (var a in deadOperate)
        {
            a.Operate();
        }
        if(GetHp() <= 0)
        {
            foreach (var a in deadNextOperate)
            {
                a.Operate();
            }
        }
    }
    private void DeadCallEvent()
    {
        if (gold > 0 && !(SteamMode.Enabled && SteamDevRun.CurrentRunNo > 0)) // 골드는 모바일 재화라 스팀 판에서는 떨어지지 않는다
        {
            for (int i = 0; i < 5; i++)
            {
                GameObject G = BattlePullingManager.InstantiatePulling(AddressableLoader.Load<GameObject>("Stage/GoldIcon"));
                G.transform.position = transform.position;
                G.GetComponent<GoldMove>().SetGold(gold);
                gold = 0;
            }
            OnDropGold.OnNext(gold);
        }
        if(parentNamo != null)
        {
            parentNamo.RemoveSummonNamo(this);
        }
        OnDieOther.OnNext(this);
        OnDie.OnNext(this);
        OnDie = new Subject<Namo>();
    }

    public void SetLeftHandDamage(int a)
    {
        l_hand.GetComponent<AttHandObject>().SetPersent(a);
    }
    public void SetLeftHandDamageSkill1(int a)
    {
        float b = skill1Factor[a];
        l_hand.GetComponent<AttHandObject>().SetPersent((int)(b * (100 + skill1Damage) / 100));
    }
    public void SetLeftHandDamageSkill2(int a)
    {
        float b = skill2Factor[a];
        l_hand.GetComponent<AttHandObject>().SetPersent((int)(b * (100 + skill2Damage) / 100));
    }
    public void SetLeftHandDamageSkill3(int a)
    {
        float b = skill3Factor[a];
        l_hand.GetComponent<AttHandObject>().SetPersent((int)(b * (100 + skill3Damage) / 100));
    }
    public void SetRightHandDamage(int a)
    {
        r_hand.GetComponent<AttHandObject>().SetPersent(a);
    }
    public void SetRightHandDamageSkill1(int a)
    {
        float b = skill1Factor[a];
        r_hand.GetComponent<AttHandObject>().SetPersent((int)(b * (100 + skill1Damage) / 100));
    }
    public void SetRightHandDamageSkill2(int a)
    {
        float b = skill2Factor[a];
        r_hand.GetComponent<AttHandObject>().SetPersent((int)(b * (100 + skill2Damage) / 100));
    }
    public void SetRightHandDamageSkill3(int a)
    {
        float b = skill3Factor[a];
        r_hand.GetComponent<AttHandObject>().SetPersent((int)(b * (100 + skill3Damage) / 100));
    }
    public void SetLeftHandKnockBackPower(float a)
    {
        l_hand.GetComponent<AttHandObject>().SetKnockBackPower(a);
    }
    public void SetRightHandKnockBackPower(float a)
    {
        r_hand.GetComponent<AttHandObject>().SetKnockBackPower(a);
    }
    public void TakeDamageOperate()
    {
        foreach (var operate in takeDamageOperate)
        {
            if (StateCheck(operate))
                operate.Operate();
        }
    }
    public void HitEnemyOperate(float damage, Namo enemy)
    {
        isEnemyHitdamage = damage;
        isHitEnemy = enemy;
        foreach (var operate in hitEnemyOperate)
        {
            if (StateCheck(operate))
                operate.Operate();
        }
    }
}
