using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoNightLoad : Namo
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
    private GameObject attackObjOrigin;
    [SerializeField]
    private Sprite attSprite;

    public override void Init()
    {

        id = 1015;
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        SetHandEffect(effect, true,525);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "IdolAttack"));

        if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 0,animation:"IdolAttackSkill1"));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, null, 1,animation:"NightLoadSkill2"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 12,0,animation:"NamoPsychicSkill1"));
        //if(Skill2()) updateOperate.Add(new SkillBase(this, this, StarAttackSummon, 18,1));
        if(Skill3()) updateOperate.Add(new SkillBase(this, this, BackJump, 2,addDis:-1));
    }
    public void CreateAttObj()
    {
        for(int i=0;i<3;i++)
        {
        GameObject G = SummonAttackObj(attackObj);
         NightLoadAttObj  att = G.transform.GetComponent< NightLoadAttObj>();

        att.SetDefault(this, 0f, GetMyTeam(), null, transform.position, speed: 3,persent:33);
        att.meetDestroy = false;
        att.Lcount = 4;
        att.SetLife(3f);
        if(GetTargetNamo() != null)
        att.target = GetTargetNamo().GetMyTransform();
        att.team = GetMyTransform().parent;
        att.transform.rotation = transform.rotation;
        att.transform.Rotate(0,0,60*i-60);
        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetHitEffect(effect,false,526);
        OnCreateAttObj.OnNext(att);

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
        public void  AttSkill1()
    {
        for(int i=0;i<7;i++)
        {
            if(GetTargetNamo() == null) return;

        GameObject G = SummonAttackObj(attackObj);
         NightLoadAttObj  att = G.transform.GetComponent< NightLoadAttObj>();

        att.SetDefault(this, 0, GetMyTeam(), null, transform.position, speed: 3,persent:GetSkillFactorSkill1(0)*GetSkillDamagePersent(0));
        att.meetDestroy = false;
        att.SetLife(3f);
        att.Lcount = 4;
        att.target = GetTargetNamo().GetMyTransform();
        att.team = GetMyTransform().parent;
        att.transform.rotation = transform.rotation;
        att.transform.Rotate(0,0,45*i-135);
        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetHitEffect(effect,false,526);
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
    public void CreateAttObjOrigin(int i)
    {
        if(i==0)i=-1;
        GameObject G = SummonAttackObj(attackObjOrigin);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();

        att.SetDefault(this, 0f, GetMyTeam(),  attSprite, transform.position, speed: 3, persent: GetSkillFactorSkill2(0)*GetSkillDamagePersent(1));
        att.meetDestroy = true;
        att.SetLife(3f);
        att.transform.rotation = transform.rotation;
        att.transform.Translate(Vector3.right*(i*0.1f));
        att.GetComponent<TrailRenderer>().startColor = Color.red;
        att.GetComponent<TrailRenderer>().endColor = Color.white;
        att.SetHitEffect(effect,false,526);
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
    public void BackJump()
    {
        SetFrontSpeed(-15);
    }
}