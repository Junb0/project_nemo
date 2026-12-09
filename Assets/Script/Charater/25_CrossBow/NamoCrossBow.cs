using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoCrossBow : Namo
{
    [SerializeField]
    private Sprite whiteNamo;
    [SerializeField]
    private Sprite blackNamo;
    [SerializeField]
    private Sprite whiteLeftHand;
    [SerializeField]
    private Sprite whiteRightHand1;
    [SerializeField]
    private Sprite whiteRightHand2;
    [SerializeField]
    private Sprite whiteRightHand3;
    [SerializeField]
    private Sprite blackLeftHand;
    [SerializeField]
    private Sprite blackRightHand1;
    [SerializeField]
    private Sprite blackRightHand2;
    [SerializeField]
    private Sprite blackRightHand3;
    [SerializeField]
    private GameObject effect;
    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private GameObject explodeObj;
    [SerializeField]
    private Sprite attackObjSprite;
    [SerializeField]
    private Sprite OilBottle;

    [SerializeField]
    private GameObject hitEffect;
    [SerializeField]
    private Sprite OilExplode;
    [SerializeField]
    private GameObject BottleObj;
    [SerializeField]
    private Sprite fireArrow;
    [SerializeField]
    private GameObject fireArrowObj;
    [SerializeField]
    private Sprite FireExplode;
    [SerializeField]
    private GameObject fireExplodeObj;


    public override void Init()
    {
        id = 1025;
        base.Init();
        SetImage(whiteNamo, whiteRightHand1, whiteLeftHand, blackNamo, blackRightHand1, blackLeftHand);

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,"FireShow"));
        if (Skill2()) updateOperate.Add(new SkillBase(this, this, null,1,"FireBottleAttack"));
       // if (Skill3()) updateOperate.Add(new BowSlowShowSkill3(this, this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"Namo_BowShot"));
    }
    public void ChangeRightArm(int id)
    {
        if (id == 0)
        {
            if (GetMyTeam() == Team.White)
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = whiteRightHand1;
            else
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = blackRightHand1;
        }
        else if (id == 1)
        {
            if (GetMyTeam() == Team.White)
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = whiteRightHand2;
            else
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = blackRightHand2;
        }
        else if (id == 2)
        {
            if (GetMyTeam() == Team.White)
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = whiteRightHand3;
            else
                GetMyRightHand().GetComponent<SpriteRenderer>().sprite = blackRightHand3;
        }
    }

    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  80, critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(2);
        att.meetDestroy = false;
           att.SetSprite(attackObjSprite);
        att.transform.rotation = transform.rotation;
        att.SetHitEffect(hitEffect,false,503);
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
    public void CreateFireAttObj()
    {
        GameObject G = SummonAttackObj(fireArrowObj);
        G.transform.position = transform.position;
        AttackObjCrossBow att = G.transform.GetComponent<AttackObjCrossBow>();
        att.SetDefault(this, 0, GetMyTeam(),  GetSkillFactorSkill1(0)*GetSkillDamagePersent(0), critical, criticalDamage,  statData.ignoreGuard);
        att.SetEvent(CreateFireExplode);
        att.SetSpeed(2);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.SetSprite(fireArrow);
        att.SetHitEffect(hitEffect,false,503);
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
    public void CreateFireExplode(Vector2 attObjPos, float persent)
    {
        GameObject G = SummonAttackObj(fireExplodeObj);
        G.transform.position = attObjPos;
        AttackExplodeCrossBow att = G.GetComponent<AttackExplodeCrossBow>();
        att.SetDefault(this, 0, GetMyTeam(),  GetSkillFactorSkill1(0)*GetSkillDamagePersent(0), critical, criticalDamage,  statData.ignoreGuard);
        att.SetSprite(FireExplode);
        att.SetAnimation("BigExplode");
        att.SetSoundEffect(521);

        att.SetEvent(CreateFireExplode);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
    }
    public void ThrowOilBottle()
    {
        GameObject G = SummonAttackObj(BottleObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(),  GetSkillFactorSkill2(1)*GetSkillDamagePersent(1), critical, criticalDamage,  statData.ignoreGuard);
        att.SetSpeed(2);
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        att.SetSprite(OilBottle);
        att.SetHitEffect(hitEffect,false,529);
        att.AddEventDead(CreateOilExplode);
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
    public void CreateOilExplode(Vector2 attObjPos, float persent)
    {
        GameObject G = SummonAttackObj(explodeObj);
        G.transform.position = attObjPos;
        AttExplodeObject att = G.GetComponent<AttExplodeObject>();
        att.SetDefault(this, 0, GetMyTeam(),  GetSkillFactorSkill2(0)*GetSkillDamagePersent(1), critical, criticalDamage,  statData.ignoreGuard);
        att.SetSprite(OilExplode);
        att.SetAnimation("FadeOff");
        att.SetAttackDebuf(()=>new Debuf_Oil(this,10),OilBottle);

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
