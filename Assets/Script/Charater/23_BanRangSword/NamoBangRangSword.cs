using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class NamoBangRangSword : Namo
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
    private GameObject attackObj;
    [SerializeField]
    private GameObject throwAttackObj;
    [SerializeField]
    private Sprite SwordFrontHand;
    [SerializeField]
    private Sprite SwordZip;

    public GameObject SwordZipObj;

    [SerializeField]
    private Sprite ZipBase;
    [SerializeField]
    private GameObject effectPosTarget;
    [SerializeField]
    private GameObject effectBlack;

    public override void Init()
    {
        id = 1023;

        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        SetHandEffect(effect, true,524);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new  NamoNormalAttackBangRang(this, this, "BangRangAttack"));

        if(Skill1()) updateOperate.Add(new Skill1(this, this, null, 0,animation:"BangRangSkill1"));
        //if(Skill1()) updateOperate.Add(new SpaceTeleport(this, this, TargetTeleport, 4,0,_addDis:1.2f));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, null,1, animation:"BangRangSkill2"));
        if(Skill3()) updateOperate.Add(new Skill3(this, this, null,effectPosTarget));
        //if(Skill3()) updateOperate.Add(new SkillBase(this, this, null, 15,2,animation:"SpaceSpinAttack"));
    }
    public void TargetAttack()
    {
        if (GetTargetNamo() == null) return;
        GetTargetNamo().GetDamage(GetAttDamage(), critical, criticalDamage, this, 100);
        GameObject G = SummonAttackObj(effect);
        G.transform.position = GetTargetNamo().GetMyTransform().position;
        //360도 안에서 랜덤
        G.transform.rotation = Quaternion.Euler(0, 0, UnityEngine.Random.Range(0, 360)); 
        EventBroadcaster.Broadcast(new PlaySFX(524, transform.position));
    }
    public void CreateRightHandAttack()
    {
        GameObject G = SummonAttackObj(throwAttackObj);
        AttObject att = G.GetComponent<AttObject>();
            AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(this).
            SetMyTeam(GetMyTeam()).
            SetPersent( GetSkillFactorSkill2(1) * GetSkillDamagePersent(1)).
            SetAttObject(att).
            SetAttType(AttType.Melee).
            SetSpeed(0).
            SetMeetDestroy(false).
            SetSize(Vector2.right*0.5f + Vector2.up*0.8f * GetSize()).
            SetHitEffect(effect, true).
            SetSoundEffect(524).
            SetRotation(GetMyRightHand().rotation).
            SetKnockPower(3).
            SetOffset(Vector2.right * 0.2f).
            SetPosition(GetMyRightHand().position).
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

    public void OnSkill1()
    {
        Vector3 pos = GetMyTransform().position;
        transform.Translate(Vector3.up * 2.5f);
        AddState(new SleepBuf(this, 1), null);

        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = (pos + transform.position) / 2;
        G.transform.rotation = transform.rotation;
        G.transform.Rotate(0, 0, 90);
        G.GetComponent<AttThrowObject>().SetSoundEffect(524);
        G.GetComponent<AttThrowObject>().SetDefault(this, 5, GetMyTeam(), GetSkillFactorSkill1(0) * GetSkillDamagePersent(0));

            AttackObjChain(new AttObjectChainData()
            {
                myNamo = this,
                attObject = G.GetComponent<AttObject>(),
                attType = AttType.Melee,
                isInjection = false,
                isCopy = false
            });
    }
    public void OnSkill2()
    {
        GetMyLeftHand().GetComponent<SpriteRenderer>().sprite = SwordZip;
        SwordZipObj.GetComponent<SpriteRenderer>().sprite = null;
        SetDis(0.6f);
        GameObject G = SummonAttackObj(effectBlack,GetMyTransform());
        G.transform.position = GetMyTransform().position;
    }
    public void OnSkill2_2()
    {
        GetMyRightHand().GetComponent<SpriteRenderer>().sprite = SwordFrontHand;
        AddState(new DummyBuff(this,GetSkillFactorSkill2(0)),null);
        AddTimer(GetSkillFactorSkill2(0),BackSword);
        AddState(new moveSpeedBuf(this, GetSkillFactorSkill2(0), 1));
    }
    public void BackSword()
    {
        if(GetMyTeam() == Team.White)
        {
            GetMyLeftHand().GetComponent<SpriteRenderer>().sprite = whiteLeftHand;
            GetMyRightHand().GetComponent<SpriteRenderer>().sprite = whiteRightHand;
        }
        else
        {
            GetMyLeftHand().GetComponent<SpriteRenderer>().sprite = blackLeftHand;
            GetMyRightHand().GetComponent<SpriteRenderer>().sprite = blackRightHand;
        }
        SwordZipObj.GetComponent<SpriteRenderer>().sprite = ZipBase;
        SetDis(1.2f);
    }
}
public class Skill3 : SkillBase
{
    GameObject effectPosTarget;
    public Skill3(IComponent component, Namo namo, UnityAction action, GameObject tar) : base(component, namo, action)
    {
        effectPosTarget = tar;
    }
    public override void Operate()
    {
        if (namo.GetHp() / namo.GetHpm() <= namo.GetSkillFactorSkill3(0)/100f && namo.IsSkill(2))
        {
            GameObject G = BattlePullingManager.InstantiatePulling(effectPosTarget.gameObject);
            G.GetComponent<EffectPosTarget>().target = namo.GetMyTransform();

            namo.UseSkill(2);
            namo.statData.attackSpeed+=namo.GetSkillFactorSkill3(1)/100f;
        }
    }

}
public class Skill1 : SkillBase
{
    GameObject effectPosTarget;
    public Skill1(IComponent component, Namo namo, UnityAction action, int type, string animation = null) : base(component, namo, action, type, animation)
    {
    }
    public override void Operate()
    {
        if(type!=-1)
        {
            if (namo.IsSkill(type) && namo.GetTargetDis(addDis) && !namo.IsState<DummyBuff>())
            {
                namo.UseSkill(type);
                if(animation != null)
                {
                    namo.AddQueueAnimation(animation, action);
                }
                else
                {
                    action();
                }
            }
        }
        else
        {   
            action();
        }
    }

}
public class NamoNormalAttackBangRang : NamoNormalAttack
{
    private Namo namo;
    private string animation;
    public NamoNormalAttackBangRang(IComponent component, Namo namo, string animation) : base(component, namo, animation)
    {
        this.namo = namo;
        this.animation = animation;
    }

    public override void Operate()
    {
        if (namo.GetTargetDis())
        {
            if(namo.IsState<DummyBuff>())
            {
                namo.SetAnimationNormalAttack("BangRangOpenSwordAttack");
                namo.SetDis(0.6f);
            }
            else
            {
                namo.SetAnimationNormalAttack(animation);
            }
        }

    }
}
