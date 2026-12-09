using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DarkMatter : Namo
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
    private GameObject skill1Obj;
    [SerializeField]
    private GameObject attackObjExplode;

    public override void Init()
    {
        id = 1034;
        base.Init();
        SetImage(whiteNamo, whiteLeftHand, whiteRightHand, blackNamo, blackLeftHand, blackRightHand);

        if (GetMyTeam() == Team.Black)
            SetHandEffect(effecthitblack, true, 501);
        else SetHandEffect(effecthit, true, 501);
        if (Skill1()) updateOperate.Add(new SkillBase(this, this, OnSkill1, 0));
        //if (Skill2()) updateOperate.Add(new FighterSkill2(this, this));
        if (Skill3()) deadOperate.Add(new SkillBase(this, this, OnSkill3));

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "Namo_Punch"));

        knockbackGuard = 1;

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
        SetMeetDestroy(false).
        SetSize(Vector2.one * 0.16f * GetSize()).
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

    public void OnSkill1()
    {
        GameObject G = SummonAttackObj(skill1Obj);
        G.transform.position = transform.position;
        G.GetComponent<ThrowAttObjDelete>().life = 3f;
    }

    public override float GetDamage(float damage, float CriticalPersent, float CriticalPower, Namo attacker, float persent, AttType attType = AttType.Melee)
    {
        if (AttType.Throw == attType)
        {
            damage *= (100 - GetSkillFactorSkill2(0)) / 100;
        }
        return base.GetDamage(damage, CriticalPersent, CriticalPower, attacker, persent, attType);
    }

    public void OnSkill3()
    {
        GameObject G = SummonAttackObj(attackObjExplode);
        AttExplodeObject att = G.transform.GetComponent<AttExplodeObject>();

        att.SetDefault(this, 0, GetMyTeam(),  null, transform.position, speed: 0, persent: GetSkillFactorSkill3(0)* GetSkillDamagePersent(2) / 16f);
        att.SetLife(5);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.SetKnockBackPower(5);

        att.SetAnimation("BlackHole");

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
