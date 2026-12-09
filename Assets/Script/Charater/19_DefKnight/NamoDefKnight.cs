using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoDefKnight : Namo
{
    [SerializeField]
    private Sprite whiteNamo;
    [SerializeField]
    private Sprite blackNamo;
    [SerializeField]
    private Sprite whiteLeftHand;
    [SerializeField]
    private Sprite blackLeftHand;
    [SerializeField]
    private Sprite whiteRightHand;
    [SerializeField]
    private Sprite blackRightHand;
    [SerializeField]
    private GameObject effect;
    [SerializeField]
    private GameObject attackObj;

    [SerializeField]
    private GameObject hitEffect;
    [SerializeField]
    private Sprite icon;
    [SerializeField]
    private Sprite stunicon;
    [SerializeField]
    private GameObject namoWall;
    [SerializeField]
    private GameObject stunAttackObj;

    public override void Init()
    {
        id = 1019;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        SetHandEffect(hitEffect, true, 501);

        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        //if (Skill2()) updateOperate.Add(new BowSpeedSkill(this, this, effect));
        if (Skill3()) updateOperate.Add(new SkillBase(this, this, ForwardEnemy, 2, addDis: 1.2f));
        //if (Skill1()) updateOperate.Add(new SkillBase(this, this, null, 10,0,animation:"NamoNobleManSkill1"));
        if (Skill1()) takeDamageOperate.Add(new SkillBase(this, this, SelfBuf, 0, addDis: 30));
        if (Skill2()) updateOperate.Add(new SkillBase(this, this, SummonWall, 1, addDis: 0.2f));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "Namo_Punch"));
    }
    public void BaseHandAttack()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttObject att = G.GetComponent<AttObject>();
        AttObject attObject = new AttThrowObjectBuilder().
        SetMyNamo(this).
        SetAttType(AttType.Melee).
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
    public void SelfBuf()
    {
        AddState(new KnightDefenceBuf(this,5),icon);
    }
    public override float GetDamage(float damage, float CriticalPersent, float CriticalPower, Namo attacker, float persent, AttType attType = AttType.Melee)
    {
        if (IsState<KnightDefenceBuf>()) damage = damage / 100 * GetSkillFactorSkill1(0);
        return base.GetDamage(damage, CriticalPersent, CriticalPower, attacker, persent, attType);
    }
    public void SummonWall()
    {
        for (int i = 0; i < 3; i++)
        {

            NemoInfoDatabase.NemoStatData s = statData;
            s.hp = statData.hp * GetSkillFactorSkill2(0) / 100;
            Namo namo = StageBinder.namoDeckCreate.Spawn("Nemo/Wall", transform.position + transform.right * (i * 0.32f - 0.32f) + transform.up * 0.4f, s, plusStatData, false, false, false, GetMyTeam());
            namo.transform.rotation = transform.rotation;
        }
        EventBroadcaster.Broadcast(new PlaySFX(526, transform.position));
    }
    public void ForwardEnemy()
    {
        SetFrontSpeed(GetTargetDisF()*10);
        Debug.Log("거리 : "+GetTargetDisF()*10);
        AddTimer(0.6f,OnForwardAttack);
    }
    public void OnForwardAttack()
    {
        GameObject G = SummonAttackObj(stunAttackObj);
        G.transform.position = transform.position;
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 0f, GetMyTeam(),  GetSkillFactorSkill3(0)*GetSkillDamagePersent(2), critical, criticalDamage,  statData.ignoreGuard);

        Debug.Log(GetSkillFactorSkill3(1));
        att.SetAttackDebuf(() => new DebufTimeScaleBuff(this,GetSkillFactorSkill3(1),0),stunicon);
        att.SetSpeed(0);
        att.meetDestroy = false;
        att.SetHitEffect(hitEffect,false,526);
        att.GetComponent<TrailRenderer>().startColor = Color.green;
        att.GetComponent<TrailRenderer>().endColor = Color.green;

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
