using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoGunner : Namo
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
    private GameObject effect;
    [SerializeField]
    private GameObject effectRed;
    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private Sprite attackObjSprite;
    [SerializeField]
    private Sprite attackObjRedSprite;
    [SerializeField]
    private Sprite[] Skill1Icon;

    private float Aspeed = 0;
    public override void Init()
    {
        id = 1024;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        Aspeed = 0;
        SetHandEffect(effect, true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "GunShot"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 10,0,animation:"NamoInFernoSkill1"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 12,0,animation:"NamoPsychicSkill1"));
        //if(Skill2()) updateOperate.Add(new SkillBase(this, this, null, 12,1,animation:"NamoPsychicSkill2"));
        if(Skill3()) updateOperate.Add(new SkillBase(this, this, null, 2,animation:"GunSkill3"));
    }
    public void Skill3Shot()
    {
        for(int k=0;k<abilityStat.skillAttackCopy;k++)
        {
        GameObject G = SummonAttackObj(attackObj);
        //G의 rotation이 타겟을 향하도록 설정
        G.transform.position = GetMyRightHand().position;
        Vector3 quaternionToTarget = Quaternion.Euler(0, 0, 1) * (G.transform.position - GetTargetPos());
        Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
        G.transform.rotation = targetRotation;
        G.transform.GetChild(0).localScale = new Vector3(2, GetTargetDisF()*5, 1f);
        G.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = attackObjRedSprite;
        if (GetTargetNamo() == null) break; // 방아쇠를 당기는 사이 표적이 먼저 죽었다. 전에도 예외로 여기서 멈췄다
        Vector3 hitPos = GetTargetNamo().GetMyTransform().position; // 이 한 발에 죽으면 표적이 비워진다
        GetTargetNamo().GetDamage(GetAttDamage(), critical+100, criticalDamage, this, GetSkillFactorSkill3(0)*GetSkillDamagePersent(2));
        GameObject G2 = SummonAttackObj(effectRed);
        G2.transform.position = hitPos;
        EventBroadcaster.Broadcast(new PlaySFX(528, transform.position));
        if (GetTargetNamo() == null) break; // 남은 발은 쏘지 않는다(전에도 여기서 멈춰 공격 횟수는 같다)
        KnockBack(14);

        void KnockBack(float power)
        {
            if (Mathf.Abs(power) > 0)
            {
                Vector3 v = transform.up;

                GetTargetNamo().SetXspeed(v.x * power);
                GetTargetNamo().SetYspeed(v.y * power);
            }
        }
        }
    }
    public void CreateAttObj()
    {
        int a = 0;
        if(Skill1())
        {
            if(IsState<DummyBuff>())
            {
                RemoveState<DummyBuff>();
                AddState(new DummyBuff2(this,999999), Skill1Icon[1]);
                Debug.Log("DummyBuff2");
            }
            else if(IsState<DummyBuff2>())
            {
                RemoveState<DummyBuff2>();
                AddState(new DummyBuff3(this,999999), Skill1Icon[2]);
                Debug.Log("DummyBuff3");
            }
            else if(IsState<DummyBuff3>())
            {
                RemoveState<DummyBuff3>();
                AddState(new DummyBuff4(this,999999), Skill1Icon[3]);
                Debug.Log("DummyBuff4");
            }
            else if(IsState<DummyBuff4>())
            {
                RemoveState<DummyBuff4>();
                a = 1;
                AddState(new DummyBuff(this,999999), Skill1Icon[0]);
                Debug.Log("DummyBuff");
            }
            else
            {
                AddState(new DummyBuff(this,999999), Skill1Icon[0]);
                Debug.Log("DummyBuff");
            }
        }
        if(Skill2())
        {
            if(Aspeed<GetSkillFactorSkill2(1))
            {
                Aspeed += GetSkillFactorSkill2(0);
                if(IsState<AnimationSpeedBuf>())
                {
                    RemoveState<AnimationSpeedBuf>();
                }
                AddState(new AnimationSpeedBuf(this, 1000, Aspeed/100f));
            }
        }

        for(int k=0;k<abilityStat.attackCopy;k++)
        {
        GameObject G = SummonAttackObj(attackObj);
        //G의 rotation이 타겟을 향하도록 설정
        G.transform.position = GetMyRightHand().position;
        Vector3 quaternionToTarget = Quaternion.Euler(0, 0, 1) * (G.transform.position - GetTargetPos());
        Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
        G.transform.rotation = targetRotation;
        G.transform.GetChild(0).localScale = new Vector3(1, GetTargetDisF()*5, 1f);
        if(a==0)
        {
            G.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = attackObjSprite;
            if (GetTargetNamo() == null) break; // 방아쇠를 당기는 사이 표적이 먼저 죽었다. 전에도 예외로 여기서 멈췄다
            Vector3 hitPos = GetTargetNamo().GetMyTransform().position; // 이 한 발에 죽으면 표적이 비워진다
            GetTargetNamo().GetDamage(GetAttDamage(), critical, criticalDamage, this, 100);
            GameObject G2 = SummonAttackObj(effect);
            G2.transform.position = hitPos;
        }
        else
        {
            G.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = attackObjRedSprite;
            if (GetTargetNamo() == null) break; // 방아쇠를 당기는 사이 표적이 먼저 죽었다. 전에도 예외로 여기서 멈췄다
            Vector3 hitPos = GetTargetNamo().GetMyTransform().position; // 이 한 발에 죽으면 표적이 비워진다
            GetTargetNamo().GetDamage(GetAttDamage(), critical, criticalDamage, this, GetSkillFactorSkill1(0)*GetSkillDamagePersent(0));
            GameObject G2 = SummonAttackObj(effectRed);
                G2.transform.position = hitPos;
        }
        EventBroadcaster.Broadcast(new PlaySFX(528, transform.position));
        if (GetTargetNamo() == null) break; // 남은 발은 쏘지 않는다(전에도 여기서 멈춰 공격 횟수는 같다)
        }
        
    }
}