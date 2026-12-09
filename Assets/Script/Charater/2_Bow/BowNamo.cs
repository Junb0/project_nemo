using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BowNamo : Namo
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
    private GameObject hitEffect;

    [SerializeField]
    private Sprite Debuf1;
    [SerializeField]
    private Sprite Debuf2;
    [SerializeField]
    private Sprite Debuf3;

    public override void Init()
    {
        id = 1002;
        base.Init();
        SetImage(whiteNamo, whiteRightHand1, whiteLeftHand, blackNamo, blackRightHand1, blackLeftHand);


        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        if (Skill2()) updateOperate.Add(new BowSpeedSkill(this, this, effect));
        if (Skill3()) updateOperate.Add(new BowSlowShowSkill3(this, this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this,"Namo_BowShot"));
    }
    public void PlayShotArrow()
    {
        EventBroadcaster.Broadcast(new PlaySFX(502, transform.position));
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
        PlayShotArrow();
        GameObject G = SummonAttackObj(attackObj);
        BowSpecialAttackObj att = G.transform.GetComponent<BowSpecialAttackObj>();
        att.SetDebufSprite(Debuf1, Debuf2, this);
        AttObject attObject = new AttThrowObjectBuilder().
            SetMyNamo(this).
            SetMyTeam(GetMyTeam()).
            SetPersent(100).
            SetAttObject(att as AttThrowObject).
            SetSpeed(3).
            SetMeetDestroy(true).
            SetSprite(attackObjSprite).
            SetHitEffect(hitEffect, false).
            SetSoundEffect(503).
            SetRotation(transform.rotation).
            SetPosition(transform.position).
            Build();

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = attObject,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });

        
        /*G.transform.position = transform.position;
        att.SetDefault(this, 0, GetMyTeam(),  100, critical, criticalDamage,  statData.ignoreGuard);

        att.SetSpeed(3);
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        att.SetDebufSprite(Debuf1, Debuf2, this);
        att.SetSprite(attackObjSprite);
        att.SetHitEffect(hitEffect,soundEffectId:503);*/
        OnCreateAttObj.OnNext(att);
    }
    public void CreateAttObjSlow()
    {
        PlayShotArrow();
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = transform.position;
        BowSpecialAttackObj att = G.transform.GetComponent<BowSpecialAttackObj>();
        att.SetDefault(this, 0, GetMyTeam(),GetSkillFactorSkill3(1)*GetSkillDamagePersent(2),critical,criticalDamage, statData.ignoreGuard);
        att.SetAttackDebuf(() => new DebufMoveSpeedBuf(this,GetSkillFactorSkill3(0),0.8f), Debuf3);
        att.SetSpeed(3);
        att.meetDestroy = true;
        att.transform.rotation = transform.rotation;
        att.SetDebufSprite(Debuf1, Debuf2, this);
        att.SetSprite(attackObjSprite);
        att.SetHitEffect(hitEffect,soundEffectId:503);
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
