using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HalfMoonBear : Namo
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
    private GameObject earthquakeEffect;

    [SerializeField]
    private GameObject Zzz;
    [SerializeField]
    private Sprite whiteSleep;
    [SerializeField]
    private Sprite blackSleep;
    [SerializeField]
    private Sprite icon;

    [SerializeField]
    private GameObject scareAttack;
    [SerializeField]
    private Sprite scareicon;
    [SerializeField]
    private GameObject attackObj;
    public override void Init()
    {
        id = 1004;
        base.Init();
        SetImage(whiteNamo, whiteLeftHand, whiteRightHand, blackNamo, blackLeftHand, blackRightHand);

        SetHandEffect(effect,false, 501);

        if (Skill1()) updateOperate.Add(new HalfMoonBearSkill1(this, this, earthquakeEffect, effect));
        if (Skill2()) updateOperate.Add(new HalfMoonBearSkill2(this, this, Zzz, whiteNamo, whiteSleep, blackNamo, blackSleep, icon));
        if (Skill3()) updateOperate.Add(new HalfMoonBearSkill3(this, this, scareAttack, scareicon));
        //updateOperate.Add(new FighterSkill(this, this, effect));
        //updateOperate.Add(new FighterSkill2(this, this));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "HalfMoonBearAttack"));
    }


    public void BaseHandAttack()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetAttType(AttType.Melee).
        SetPersent(50).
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
    public void BaseHandAttackLeft()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetAttType(AttType.Melee).
        SetPersent(50).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize(Vector2.one * 0.16f  * GetSize()).
        SetHitEffect(effect, false).
        SetSoundEffect(501).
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

    public override float GetDamage(float damage, float CriticalPersent, float CriticalPower, Namo attacker, float persent, AttType attType = AttType.Melee)
    {
        if(IsState<SleepBuf>())
        {
            damage = damage * (100 - GetSkillFactorSkill2(1)) / 100;
        }
        return base.GetDamage(damage, CriticalPersent, CriticalPower, attacker, persent, attType);
    }
}
