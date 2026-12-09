using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NamoDragon : Namo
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
    private GameObject ExplodeObj;
    [SerializeField]
    private Sprite attackObjSprite;

    [SerializeField]
    private GameObject hitEffect;

    [SerializeField]
    private GameObject targetEffect;
    [SerializeField]
    private GameObject targetEffectSkill1;
    [SerializeField]
    private GameObject ExplodeEffect;

    [SerializeField] private GameObject missileObj;
    [SerializeField] private GameObject missileEffect;

    public override void Init()
    {
        id = 1026;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        if(Skill1()) updateOperate.Add(new SkillBase(this, this,null,0,"DragonSkill1"));
        if (Skill2()) updateOperate.Add(new SkillBase(this,this,CreateMissile,1));
       if (Skill3()) updateOperate.Add(new skill3(this, this,CreateExplodeMy));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"DragonAttack"));
    }

    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  100, critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(3);
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        att.SetSprite(attackObjSprite);
        att.SetHitEffect(hitEffect,false,521);

        GameObject T = SummonAttackObj(targetEffect);
        T.GetComponent<EffectPosTarget>().target = G.transform;
        OnCreateAttObj.OnNext(att);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
    }
    public void CreateSkill1()
    {
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  GetSkillFactorSkill1(0)*GetSkillDamagePersent(0), critical, criticalDamage,  statData.ignoreGuard);

        att.transform.localScale = new Vector3(5, 5, 1);
        att.SetSpeed(1);
        att.SetLife(1.5f);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.SetSprite(attackObjSprite);
        att.SetHitEffect(hitEffect);


        GameObject T = SummonAttackObj(targetEffectSkill1);
        T.GetComponent<EffectPosTarget>().target = G.transform;

        att.AddEventDead(CreateExplode);
        OnCreateAttObjSkill.OnNext(att);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
    }
    public void CreateExplode(Vector2 attObjPos, float persent)
    {
        GameObject G = SummonAttackObj(ExplodeObj);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 10, GetMyTeam(),  null, attObjPos, speed: 0, persent: GetSkillFactorSkill1(0)*GetSkillDamagePersent(1));
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;

        att.SetAnimation("DragonExplode");
        att.SetSoundEffect(530);
        GameObject T = SummonAttackObj(ExplodeEffect);
        T.transform.position = attObjPos;

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }
    public void CreateExplodeMy()
    {
        GameObject G = SummonAttackObj(ExplodeObj);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 10, GetMyTeam(),  null, transform.position, speed: 0, persent: GetSkillFactorSkill3(0)*GetSkillDamagePersent(2));
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.SetSoundEffect(530);

        att.SetAnimation("DragonExplode");

        GameObject T = SummonAttackObj(ExplodeEffect);
        T.transform.position = transform.position;

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }
    public void CreateMissile()
    {
        for(int i=0;i<8;i++)
        {
        GameObject G = SummonAttackObj(missileObj);
        NightLoadAttObj att = G.transform.GetComponent<NightLoadAttObj>();

        att.SetDefault(this, 0f, GetMyTeam(), null, transform.position, speed: 2,persent:GetSkillFactorSkill2(0)*GetSkillDamagePersent(1));

        att.target = GetTargetNamo().GetMyTransform();
        att.team = GetMyTransform().parent;

        att.meetDestroy = true;
        att.SetLife(3f);
        att.transform.rotation = transform.rotation;
        att.transform.Rotate(0,0,i*45);
        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.clear;
            att.SetSoundEffect(521);

        G = SummonAttackObj(missileEffect);
        G.GetComponent<EffectPosTarget>().target = att.transform;
        OnCreateAttObjSkill.OnNext(att);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
        }
    }
    public class skill3 : SkillBase
    {
    public skill3(IComponent component, Namo namo, UnityAction action) : base(component, namo, action)
    {
    }
    public override void Operate()
    {
        if (namo.GetHp() / namo.GetHpm() <= 0.5f && namo.IsSkill(2))
        {

            action();

            namo.UseSkill(2);
        }
    }

}
}

