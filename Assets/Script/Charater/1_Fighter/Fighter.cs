using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fighter : Namo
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
    private GameObject effecthit;
    [SerializeField]
    private GameObject effecthitblack;
    [SerializeField]
    private Sprite icon;

    [SerializeField]
    private GameObject attackObj;


    [SerializeField]
    private bool test;

    public override void Init()
    {
        id = 1001; 
        base.Init();
        SetImage(whiteNamo, whiteLeftHand, whiteRightHand, blackNamo, blackLeftHand, blackRightHand);

        if(GetMyTeam() == Team.Black)
        SetHandEffect(effecthitblack,true,501);
        else SetHandEffect(effecthit,true,501);
        if (!test)
        {
            if (Skill1()) updateOperate.Add(new FighterSkill(this, this, effect));
            if (Skill2()) updateOperate.Add(new FighterSkill2(this, this));
            if (Skill3()) badstateOperate.Add(new FighterSkill3(this, this, icon));

            fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
            updateOperate.Add(new NamoFindEnemy(this, this));
            updateOperate.Add(new NamoNormalAttack(this, this, "Namo_Punch"));
        }
    }
    public void BaseHandAttack()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetAttType(AttType.Melee).
        SetPersent(100).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize(Vector2.one * 0.16f  * GetSize()).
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

    public void Skill1_1()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetAttType(AttType.Melee).
        SetPersent(GetSkillFactorSkill1(0) * GetSkillDamagePersent(0)).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize(Vector2.one * 0.48f  * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(501).
        SetKnockPower(1).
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
        public void Skill1_2()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetAttType(AttType.Melee).
        SetPersent(GetSkillFactorSkill1(0) * GetSkillDamagePersent(0)).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize(Vector2.one * 0.48f  * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(501).
        SetKnockPower(10).
        SetPosition(GetMyLeftHand().position).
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
    public void Skill1_3()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetAttType(AttType.Melee).
        SetPersent(GetSkillFactorSkill1(1) * GetSkillDamagePersent(0)).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize(Vector2.one * 0.6f  * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(501).
        SetKnockPower(16).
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

        public void OnSkill2()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetAttType(AttType.Melee).
        SetPersent(GetSkillFactorSkill2(0) * GetSkillDamagePersent(1)).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize(Vector2.one * 1f  * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(501).
        SetKnockPower(16).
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

    public override float GetDamage(float damage, float CriticalPersent, float CriticalPower, Namo attacker, float persent, AttType attType = AttType.Melee)
    {
        return base.GetDamage(damage, CriticalPersent, CriticalPower, attacker, persent, attType);
    }

}
