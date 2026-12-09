using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoPsychic : Namo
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
    private Sprite attackObjSprite;
    [SerializeField]
    private GameObject lighting;
    [SerializeField]
    private GameObject timeObj;
    [SerializeField]
    private Sprite timeDebuf;
    [SerializeField]
    private GameObject DefObj;

    public override void Init()
    {
        id = 1012;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        SetHandEffect(effect, true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "NamoPsychicAttack"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 10,0,animation:"NamoInFernoSkill1"));
        if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"NamoPsychicSkill1"));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, null, 1,animation:"NamoPsychicSkill2"));
        if(Skill3()) updateOperate.Add(new SkillBase(this, this, CreateDefObj, 2));
    }
    public void CreateAttObj()
    {

        for(int k=0;k<abilityStat.attackCopy;k++)
        {
        for (int i = 0; i < 3; i++)
        {

            GameObject G = SummonAttackObj(lighting);

            NamoPsychicLighting att = G.transform.GetComponent<NamoPsychicLighting>();

            att.SetBasePosition(GetMyRightHand(), GetTargetNamo().GetMyTransform());
        }
        GetTargetNamo().GetDamage(GetAttDamage(), critical, criticalDamage, this, 100);
        GameObject G2 = SummonAttackObj(effect);
        G2.transform.position = GetTargetNamo().GetMyTransform().position;
        EventBroadcaster.Broadcast(new PlaySFX(522, transform.position));
        }
    }
    public void CreateAttObjBall()
    {
        GameObject G = SummonAttackObj(attackObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

        att.SetDefault(this, 15f, GetMyTeam(), attackObjSprite, transform.position, speed: 0,persent:0);
        att.meetDestroy = false;
        att.SetLife(GetSkillFactorSkill3(0));
        att.SetSize(Vector2.one*4);
        att.transform.rotation = transform.rotation;
        att.transform.localScale = Vector3.one;
        att.GetComponent<TrailRenderer>().startColor = Color.black;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetHitEffect(effect);
        OnCreateAttObjSkill.OnNext(att);
    }
    public void CreateTimeStopAttack()
    {
        GameObject G = SummonAttackObj(timeObj);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

        att.SetDefault(this, 0, GetMyTeam(), null, GetTargetPos(), speed: 0f);
        att.SetAttackDebuf(() => new DebufTimeScaleBuff(this,GetSkillFactorSkill2(0),0),timeDebuf);
        att.meetDestroy = false;
        att.transform.rotation = transform.rotation;
        att.transform.localScale = Vector3.one;
        EventBroadcaster.Broadcast(new PlaySFX(523, transform.position));

        AttackObjChain(new AttObjectChainData()
        {
            myNamo = this,
            attObject = att,
            attType = AttType.Throw,
            isInjection = false,
            isCopy = false
        });
    }
    public void CreateDefObj()
    {
        GameObject G = SummonAttackObj(DefObj);
        G.transform.position = GetMyTransform().position;
        G.GetComponent<NamoPsychicDef>().team = GetMyTeam();
        G.GetComponent<NamoPsychicDef>().life = GetSkillFactorSkill1(0);
    }
}