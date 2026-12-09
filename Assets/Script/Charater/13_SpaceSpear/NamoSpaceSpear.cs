using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoSpaceSpear : Namo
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
    private GameObject hitEffect;

    [SerializeField]
    private Sprite attackObjSprite;


    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private GameObject attackObjNormal;
    [SerializeField]
    private GameObject explodeObj;
    [SerializeField]
    private Sprite icon;
    [SerializeField] private GameObject portalEffect;

    public override void Init()
    {
        id = 1013;
        

        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        SetHandEffect(effect, true,501);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "SpearAttack"));
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0, addDis:1.5f,animation:"SpearThrow"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 10,0,animation:"NamoInFernoSkill1"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 12,0,animation:"NamoPsychicSkill1"));
        if(Skill2()) takeDamageOperate.Add(new SkillBase(this, this, SelfBuf, 1, addDis:54444f));
        //if(Skill3()) updateOperate.Add(new SkillBase(this, this, CreateExplode,2));
    }

    public void BaseHandAttack()
    {
        GameObject G = SummonAttackObj(attackObjNormal);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetAttType(AttType.Melee).
        SetPersent(100).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize(Vector2.one * 0.32f  * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(501).
        SetPosition(GetMyRightHand().position).
        SetLife(0.1f).
        Build();

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = attObject,
            attType = AttType.Melee,
            isInjection = false,
            isCopy = false
        });
    }
    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = transform.position;
        SpaceSpearAttackObj att = G.transform.GetComponent<SpaceSpearAttackObj>();
        att.SetDefault(this, 0.5f, GetMyTeam(), GetSkillFactorSkill1(0), critical, criticalDamage, statData.ignoreGuard);
        att.SetSpecial(portalEffect);

        att.SetSpeed(3);
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        att.SetSprite(attackObjSprite);
        att.SetHitEffect(hitEffect);
        //att.GetComponent<TrailRenderer>().startColor = Color.blue;
        //att.GetComponent<TrailRenderer>().endColor = Color.blue;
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
    public void CreateExplode()
    {
        GameObject G = SummonAttackObj(explodeObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 12f, GetMyTeam(), GetSkillFactorSkill3(0)*GetSkillDamagePersent(2), critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(0);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.SetHitEffect(hitEffect,false, 515);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }
    public void SelfBuf()
    {
        AddState(new KnightDefenceBuf(this,2),icon);
        if(Skill3())AddTimer(2,CreateExplode);
    }
    public override float GetDamage(float damage, float CriticalPersent, float CriticalPower, Namo attacker, float persent, AttType attType = AttType.Melee)
    {
        if (IsState<KnightDefenceBuf>()) damage = damage / 100 * (100-GetSkillFactorSkill2(0));
        return base.GetDamage(damage, CriticalPersent, CriticalPower, attacker, persent, attType);
    }
}
public class KnightDefenceBuf : BufBase
{
    public KnightDefenceBuf(Namo namo, float time) : base(namo, time){}
    public override void Init(){}
}