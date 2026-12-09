using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoInFerno : Namo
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
    private GameObject Skill1Obj;
    [SerializeField]
    private Sprite Skill1ObjSprite;

    [SerializeField]
    private Sprite[] debufSprite;
    
    [SerializeField]
    private GameObject attackObjExplode;
    [SerializeField]
    private Sprite explodeObjSprite;
    public override void Init()
    {
        id = 1011;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        SetHandEffect(effect, true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoNormalAttack(this, this, "NamoInFernoAttack"));
        updateOperate.Add(new NamoFindEnemy(this, this));
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"NamoInFernoSkill1"));
        //if(Skill2()) updateOperate.Add(new SkillBase(this, this, null, 12,1,animation:"DarkBanditSkill2"));
        if(Skill3()) updateOperate.Add(new SkillBase(this, this, BigExplode, 2));
    }

    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        NamoInFernoAttackBack att = G.transform.GetComponent<NamoInFernoAttackBack>();

        att.SetDebufSprite(debufSprite, Explode, false, this);
        att.SetDefault(this, 0.5f, GetMyTeam(), attackObjSprite, transform.position, speed: 3);
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        att.transform.localScale = Vector3.one;
        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetHitEffect(effect, false, 521);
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

    public void FernoSkill1()
    {
        GameObject G = SummonAttackObj(Skill1Obj);
        NamoInFernoAttackBack att = G.transform.GetComponent<NamoInFernoAttackBack>();


        att.SetDebufSprite(debufSprite,Explode, true, this);
        att.SetDefault(this, 3f, GetMyTeam(),  Skill1ObjSprite, transform.position, speed: 4, persent:GetSkillFactorSkill1(0)*GetSkillDamagePersent(0));
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.transform.localScale = Vector3.one;
        att.SetHitEffect(effect,false, 521);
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
    public void Explode(Vector2 attObjPos, float persent)
    {
        GameObject G = SummonAttackObj(attackObjExplode);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 0, GetMyTeam(),  explodeObjSprite, attObjPos, speed: 0, persent: GetSkillFactorSkill2(0)*GetSkillDamagePersent(1)*persent/100);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;

        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("ExplodeAnimator");
        att.SetHitEffect(effect,false, 521);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }

    public void BigExplode()
    {
        GameObject G = SummonAttackObj(attackObjExplode);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 0, GetMyTeam(), Skill1ObjSprite, transform.position, speed: 0, persent: GetSkillFactorSkill3(0)*GetSkillDamagePersent(2));
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;

        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("InfernoExplode");
        att.SetHitEffect(effect,false, 521);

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
