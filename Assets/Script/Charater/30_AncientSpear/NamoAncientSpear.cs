using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoAncientSpear : Namo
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
    private Sprite attackObjSprite;

    [SerializeField]
    private GameObject hitEffect;

    [SerializeField]
    private Sprite explodeSprite;
    [SerializeField]
    private GameObject explodeObj;
    [SerializeField]
    private GameObject targetEffect;
    [SerializeField]
    private Sprite ExplodeIcon;
    [SerializeField]
    private Sprite ExplodeIcon2;
    [SerializeField]
    private Sprite StopIcon;


    public override void Init()
    {
        id = 1030;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new SkillBase(this, this, null,  0, animation: "AncientSkill1"));
       if (Skill2()) updateOperate.Add(new SkillBase(this, this, FSkill2,1));
       if (Skill3()) deadOperate.Add(new SkillBase(this, this, FSkill3));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"AncientAttack"));
    }
    public void FSkill2()
    {
        AddState(new UpgradeMe2Buf(this, GetSkillFactorSkill2(0)),ExplodeIcon2);
    }
    public void CreateAttObj(int dir)
    {
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(), 100, critical, criticalDamage, statData.ignoreGuard);

        att.SetSpeed(3);
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        att.transform.Rotate(Vector3.forward * dir);
        att.SetSprite(attackObjSprite);
        att.SetHitEffect(hitEffect,false,503);
        if (IsState<UpgradeMe2Buf>() || IsState<UpgradeMe1Buf>())
        {
            att.AddEventDead(ExplodeAttack);
        }
        OnCreateAttObj.OnNext(att);
        
        EventBroadcaster.Broadcast(new PlaySFX(502, transform.position));

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
    }
    public void Skill1()
    {
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 8, GetMyTeam(),  GetSkillFactorSkill1(0)*GetSkillDamagePersent(0), critical, criticalDamage,  statData.ignoreGuard);
        att.transform.localScale = new Vector3(3,3,2);
        att.SetSpeed(7);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.SetSprite(attackObjSprite);
        att.SetHitEffect(hitEffect,false, 503);

        GameObject T = SummonAttackObj(targetEffect);
        T.GetComponent<EffectPosTarget>().target = G.transform;
        OnCreateAttObjSkill.OnNext(att);
        EventBroadcaster.Broadcast(new PlaySFX(502, transform.position));

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
    }
    public void ExplodeAttack(Vector2 attObjPos, float persent)
    {
        GameObject G = SummonAttackObj(explodeObj);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 0, GetMyTeam(),  explodeSprite, attObjPos, speed: 0, persent: GetSkillFactorSkill2(1)*GetSkillDamagePersent(1)*persent/100);
        att.SetAttackDebuf(()=>new DebufTimeScaleBuff(this,0.5f,0),StopIcon);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;

        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("ExplodeAnimator");

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }
    public void FSkill3()
    {
        GameObject G = SummonAttackObj(explodeObj);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 0, GetMyTeam(),  explodeSprite, transform.position, speed: 0, persent: GetSkillFactorSkill3(0)*GetSkillDamagePersent(2));
        att.SetAttackDebuf(()=>new DebufTimeScaleBuff(this,GetSkillFactorSkill3(1),0),StopIcon);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.SetSoundEffect(522);

        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("MaxExplode");

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }
}

public class UpgradeMe1Buf : DummyBuff
{
    public UpgradeMe1Buf(Namo namo, float time) : base(namo, time)
    {}
}
public class UpgradeMe2Buf : DummyBuff
{
    public UpgradeMe2Buf(Namo namo, float time) : base(namo, time)
    {}
}