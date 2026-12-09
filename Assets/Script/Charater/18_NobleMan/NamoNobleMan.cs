using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoNobleMan : Namo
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
    private Sprite attackObjSprite;
    [SerializeField]
    private Sprite attExplodeSprite;

    [SerializeField]
    private GameObject hitEffect;
    [SerializeField]
    private GameObject attackObjExplode;

    [SerializeField]
    private GameObject targetEffect;
    [SerializeField]
    private Sprite Skill1Spr;
    [SerializeField] private GameObject windAttackObj;

    public override void Init()
    {
        id = 1018;
        base.Init();
        SetImage(whiteNamo, whiteRightHand1, whiteLeftHand, blackNamo, blackRightHand1, blackLeftHand);

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //if (Skill2()) updateOperate.Add(new BowSpeedSkill(this, this, effect));
        if (Skill3()) updateOperate.Add(new SkillBase(this, this, null, 2,animation:"NamoNobleManSkill3"));
        if (Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"NamoNobleManSkill1"));
        if (Skill2()) updateOperate.Add(new SkillBase(this, this, CreateAttSkill2, 1,addDis:-1f));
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
        att.SetDefault(this, 0.5f, GetMyTeam(), 100, critical, criticalDamage, statData.ignoreGuard);

        att.SetSpeed(3);
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        att.SetSprite(attackObjSprite);
        att.SetHitEffect(hitEffect,false,503);
        att.GetComponent<TrailRenderer>().startColor = Color.green;
        att.GetComponent<TrailRenderer>().endColor = Color.green;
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
    public void CreateAttObj2()
    {
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0.5f, GetMyTeam(), 100*GetSkillDamagePersent(2), critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(3);
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        att.SetSprite(attackObjSprite);
        att.SetHitEffect(hitEffect,false,503);
        att.GetComponent<TrailRenderer>().startColor = Color.green;
        att.GetComponent<TrailRenderer>().endColor = Color.green;
        att.AddEventDead(CreateExplodeObj);

        G = SummonAttackObj(targetEffect);
        G.GetComponent<EffectPosTarget>().target = att.transform;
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
    public void CreateAttSkill1()
    {
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 7f, GetMyTeam(), GetSkillFactorSkill1(0)*GetSkillDamagePersent(0), critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(1);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.SetSprite(Skill1Spr);
        att.transform.localScale = Vector3.one * 2;
        att.SetHitEffect(hitEffect,false,503);
        att.GetComponent<TrailRenderer>().startColor = Color.green;
        att.GetComponent<TrailRenderer>().endColor = Color.green;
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
    public void CreateExplodeObj(Vector2 attObjPos, float persent)
    {
        //if (!gameObject.activeSelf) return;

        GameObject G = SummonAttackObj(attackObjExplode);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 10, GetMyTeam(), attExplodeSprite, attObjPos, speed: 0, persent: GetSkillFactorSkill3(0) * GetSkillDamagePersent(2) * persent / 100);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;

        att.GetComponent<TrailRenderer>().startColor = Color.green;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetAnimation("ExplodeAnimator");
        att.SetSoundEffect(507);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Explode,
            isInjection = false,
            isCopy = false
        });
        
    }
    public void CreateAttSkill2()
    {
        GameObject G = SummonAttackObj(windAttackObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 13f, GetMyTeam(),  GetSkillFactorSkill2(0)*GetSkillDamagePersent(1), critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(0);
        att.transform.localScale = Vector3.one * 0.4f;
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.SetHitEffect(hitEffect,false,507);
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
