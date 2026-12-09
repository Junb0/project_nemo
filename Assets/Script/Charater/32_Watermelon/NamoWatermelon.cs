using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class NamoWatermelon : Namo
{
    [SerializeField]
    private Sprite whiteNamo;
    [SerializeField]
    private Sprite blackNamo;
    [SerializeField]
    private Sprite whiteLeftHand;
    [SerializeField]
    private Sprite whiteRightHand;
    [SerializeField]
    private Sprite blackLeftHand;
    [SerializeField]
    private Sprite blackRightHand;
    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private Sprite attackObjSprite;

    [SerializeField]
    private GameObject hitEffect;
    [SerializeField]
    private ParticleSystem skill1Effect;


    private float waterMelonFinalDamage;
    private bool skill2Used;

    private int statId = -1;

    public override void Init()
    {
        id = 1032;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

         skill2Used = false;
        waterMelonFinalDamage = 0;
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        if (Skill1()) hitEnemyOperate.Add(new SkillBase(this, this, Skill1Use, -1));
        //if (Skill2()) updateOperate.Add(new SkillBase(this, this, null, 1, "WaterMelonSuperAttack"));
        if (Skill3()) StartCoroutine(Skill3Use());
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "WaterMelonSword"));
    }


    public void CreateRightHandAttack()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetAttType(AttType.Melee).
        SetPersent(100).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize((Vector2.right * 0.5f + Vector2.up * 0.3f )* GetSize()).
        SetOffset((Vector2.right * -0.2f + Vector2.up * 0.2f) * GetSize()).
        SetHitEffect(hitEffect, true).
        SetSoundEffect(524).
        SetKnockPower(1).
        SetPosition(GetMyRightHand().position).
        SetRotation(GetMyRightHand().rotation).
        SetLife(0.1f).
        Build();

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Melee,
            isInjection = false,
            isCopy = false
        });
    }
    public void Skill1EffectPlay()
    {
        if (skill1Effect != null)
        {
            skill1Effect.gameObject.SetActive(true);
            skill1Effect.Play();
        }
    }
    public void Skill1Use()
    {
        Debug.Log("WaterMelon Skill1 Use");
        waterMelonFinalDamage += GetSkillFactorSkill1(0);
        if(waterMelonFinalDamage > GetSkillFactorSkill1(1))
        {
            waterMelonFinalDamage = GetSkillFactorSkill1(1);
            
            if(!skill2Used)AddQueueAnimation("WaterMelonSuperAttack", null);
            skill2Used = true;
        }

        StatRemove(statId, NamoStat.StatType.Damage);
        statId = StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = waterMelonFinalDamage/100f,
            layer = StatLayer.FinalMultiply,
        });
    }
    public IEnumerator Skill3Use()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            waterMelonFinalDamage += GetSkillFactorSkill3(0);
            if (waterMelonFinalDamage > GetSkillFactorSkill1(1))
            {
                waterMelonFinalDamage = GetSkillFactorSkill1(1);
                if(!skill2Used)AddQueueAnimation("WaterMelonSuperAttack", null);
                skill2Used = true;
            }
            // 이전 보너스를 지우고 새 값으로 바꾼다(Skill1Use와 같은 방식). 지우지 않으면 1초마다 수정자가 쌓여 상한을 넘었다(decisions 25).
            StatRemove(statId, NamoStat.StatType.Damage);
            statId = StatAdd(new modifierStat()
            {
                statType = NamoStat.StatType.Damage,
                type = NamoStat.ModifierType.Additive,
                value = waterMelonFinalDamage / 100f,
                layer = StatLayer.FinalMultiply,
            });

        }
    }
    public void Skill2Fin()
    {
        if (skill2Used)
        {
            skill2Used = false;
            StatRemove(statId, NamoStat.StatType.Damage);
            statId = -1;
            waterMelonFinalDamage /= 2;
        }
    }
    public void CreateRightHandAttackSkill2()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(GetSkillFactorSkill2(1)* GetSkillDamagePersent(1)).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize((Vector2.right * 2f + Vector2.up * 1f)* GetSize()).
        SetOffset((Vector2.up * 0.5f)* GetSize()).
        SetHitEffect(hitEffect, true).
        SetSoundEffect(524).
        SetKnockPower(1).
        SetPosition(GetMyRightHand().position).
        SetRotation(GetMyRightHand().rotation).
        SetLife(0.1f).
        Build();

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Melee,
            isInjection = false,
            isCopy = false
        });

    }

}

