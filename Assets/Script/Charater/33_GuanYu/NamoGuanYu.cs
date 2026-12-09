using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class NamoGuanYu : Namo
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
    private GameObject attackObj;
    [SerializeField]
    private Sprite attackObjSprite;

    [SerializeField]
    private GameObject hitEffect;
    [SerializeField]
    private ParticleSystem UpgradeParticle;
    [SerializeField]
    private ParticleSystem weaponParticle;

    public float knockBackPlus = 0;



    public override void Init()
    {
        id = 1033;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        knockBackPlus = 0;
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //if (Skill1()) hitEnemyOperate.Add(new SkillBase(this, this, Skill1Use, -1));
        if (Skill2()) updateOperate.Add(new SkillBase(this, this, Skill2Use, 1, null));
        if (Skill3()) updateOperate.Add(new SkillBase(this, this, null, 2, "GuanYuSkill3"));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new GuanYuNormalAttack(this, this, new List<string> { "GuanYuAttack1", "GuanYuAttack2", "GuanYuAttack3" }));
    }

    public void Skill2Use()
    {
        UpgradeParticle.Play();
        AddState(new GuanYuBuf(this, 5f, GetSkillFactorSkill2(0)/100f));
    }
    public void Skill3Use()
    {
        weaponParticle.Play();
    }
    public void CreateSkillAttack3()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(GetSkillFactorSkill3(0) * GetSkillDamagePersent(2)).
        SetAttObject(att).
        SetAttType(AttType.Melee).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize((Vector2.right * 2.7f + Vector2.up * 2.7f) * GetSize()).
        SetOffset((Vector2.right * 0f + Vector2.up * 0f) * GetSize()).
        SetHitEffect(hitEffect, true).
        SetSoundEffect(524).
        SetKnockPower(knockBackPlus*2).
        SetPosition(transform.position).
        SetRotation(this.transform.rotation).
        SetLife(0.1f).
        SetHpDrain(30).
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
    public void CreateRightHandAttack1()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(70).
        SetAttObject(att).
        SetAttType(AttType.Melee).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize((Vector2.right * 0.3f + Vector2.up * 1.4f) * GetSize()).
        SetOffset((Vector2.right * 0f + Vector2.up * 0.7f) * GetSize()).
        SetHitEffect(hitEffect, true).
        SetSoundEffect(524).
        SetKnockPower(knockBackPlus).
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
    public void CreateRightHandAttack2()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(120).
        SetAttObject(att).
        SetSpeed(0).
        SetAttType(AttType.Melee).
        SetMeetDestroy(false).
        SetSize((Vector2.right * 1.5f + Vector2.up * 1.2f) * GetSize()).
        SetOffset((Vector2.right * 0f + Vector2.up * 0.7f) * GetSize()).
        SetHitEffect(hitEffect, true).
        SetSoundEffect(524).
        SetKnockPower(knockBackPlus).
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
    public void CreateRightHandAttack3()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetMyTeam(GetMyTeam()).
        SetPersent(150).
        SetAttType(AttType.Melee).
        SetAttObject(att).
        SetSpeed(0).
        SetMeetDestroy(false).
        SetSize((Vector2.right * 2.7f + Vector2.up * 2.7f) * GetSize()).
        SetOffset((Vector2.right * 0f + Vector2.up * 0f) * GetSize()).
        SetHitEffect(hitEffect, true).
        SetSoundEffect(524).
        SetKnockPower(knockBackPlus*2).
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
}

public class GuanYuBuf : AnimationSpeedBuf
{
    private int statId = -1;
    public NamoGuanYu namoGuanYu;
    public GuanYuBuf(NamoGuanYu namo, float time, float speed) : base(namo, time, speed)
    {
        this.namoGuanYu = namo;
    }

    public override void Init()
    {
        base.Init();
        namoGuanYu.knockBackPlus += 10;
        statId = namoGuanYu.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.MoveSpeed,
            type = NamoStat.ModifierType.Additive,
            value = 1,
            layer = StatLayer.FinalMultiply,
        });
    }

    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        namoGuanYu.knockBackPlus -= 10;
        namoGuanYu.StatRemove(statId, NamoStat.StatType.MoveSpeed);
        return true;
    }
}