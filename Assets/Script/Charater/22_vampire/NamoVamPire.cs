using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoVamPire : Namo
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
    private GameObject vampireAttackObj;
    [SerializeField]
    private Sprite batSprite;
    public bool isWarp = false;


    public override void Init()
    {
        id = 1022;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        SetHandEffect(effect, true,501);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "Namo_Punch"));

        if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"VampireStealHp"));
        //if(Skill1()) updateOperate.Add(new SpaceTeleport(this, this, TargetTeleport, 4,0,_addDis:1.2f));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, null, 1,animation:"VampireThrowBat"));
        if(Skill3()) hitEnemyOperate.Add(new SkillBase(this, this, StillHp));
        //if(Skill3()) updateOperate.Add(new SkillBase(this, this, null, 15,2,animation:"SpaceSpinAttack"));
    }
    public void StillHp()
    {
        GetHeal((isEnemyHitdamage/100*GetSkillFactorSkill3(0)));
    }

    public void BaseHandAttack()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(100).
        SetAttObject(att).
        SetSpeed(0).
        SetAttType(AttType.Melee).
        SetMeetDestroy(false).
        SetSize(Vector2.one * 0.16f * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(501).
        SetPosition(GetMyRightHand().position).
        SetLife(0.3f).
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

    public void Skill1AttackObjSummon()
    {
        GameObject G = SummonAttackObj(vampireAttackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(GetSkillFactorSkill1(0)).
        SetAttObject(att).
        SetSpeed(0).
        SetAttType(AttType.Melee).
        SetMeetDestroy(false).
        SetSize(Vector2.one * 0.32f * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(501).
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

    public void ThrowBat()
    {
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = GetMyTransform().position;
        AttThrowObject att = G.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0, GetMyTeam(), batSprite, transform.position, GetSkillFactorSkill2(0) * GetSkillDamagePersent(1), 3, (int)critical, (int)criticalDamage, 1);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.transform.localScale = att.transform.localScale * 2;

        transform.position = transform.position + Vector3.up * 11000;

        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.white;

        att.AddEventDead(Back);
        att.SetHitEffect(effect, false, 501);

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
    }
    public void Back(Vector2 attObjPos)
    {
        transform.position = attObjPos;
    }
    
}