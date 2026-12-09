using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PaladinNemo : Namo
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
    private GameObject hitEffectBlack;
    [SerializeField]
    private Sprite icon;

    [SerializeField]
    private GameObject attackObj;
    [SerializeField]
    private Sprite buffIcon;
    [SerializeField]
    private GameObject healMagic;

    private bool skill3Use = false;
    public override void Init()
    {
        id = 1036;
        base.Init();
        skill3Use = false;
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        if (GetMyTeam() == Team.Black)
            SetHandEffect(hitEffectBlack, true, 501);
        else SetHandEffect(hitEffect, true, 501);
        if (Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0, "PaladinSkill1"));
        if (Skill2()) updateOperate.Add(new SkillBase(this, this, OnSkill2, 1, null));
        if (Skill3()) deadOperate.Add(new SkillBase(this, this, OnSkill3));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "PaladinAttack"));

    }
    public void CreateAttackObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(100).
        SetAttObject(att).
        SetAttType(AttType.Melee).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize((Vector2.right * 0.6f + Vector2.up * 0.3f) * GetSize()).
        SetOffset((Vector2.right * 0f + Vector2.up * 0.4f) * GetSize()).
        SetHitEffect(hitEffect, true).
        SetSoundEffect(524).
        SetKnockPower(0).
        SetPosition(transform.position).
        SetRotation(this.transform.rotation).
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
    public void OnSkill1()
    {
        AddShield(10);
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(GetSkillFactorSkill1(0)).
        SetAttObject(att).
        SetAttType(AttType.Melee).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize((Vector2.right * 0.7f + Vector2.up * 0.5f) * GetSize()).
        SetOffset((Vector2.right * 0f + Vector2.up * 0.6f) * GetSize()).
        SetHitEffect(hitEffect, true).
        SetSoundEffect(524).
        SetKnockPower(15).
        SetPosition(transform.position).
        SetRotation(this.transform.rotation).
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
    public void OnSkill2()
    {
        GameObject G = BattlePullingManager.InstantiatePulling(healMagic);
        G.transform.position = GetMyTransform().position;
        G.GetComponent<AttThrowObject>().SetMyNamo(this);
        G.GetComponent<HealerHealMagic>().healPower = 0;
        G.GetComponent<HealerHealMagic>().shieldPower = GetSkillFactorSkill2(0);
    }
    public void OnSkill3()
    {
        if (skill3Use) return;
        skill3Use = true;
        OnSkill2();
        SetDef(100);
        GetHeal((int)-GetHp() + 10);
        AddTimer(GetSkillFactorSkill3(0), End);
        AddState(new TauntBuf(this, GetSkillFactorSkill3(0)), buffIcon);
    }
    private void End()
    {
        SetDef(0);
    }
}
