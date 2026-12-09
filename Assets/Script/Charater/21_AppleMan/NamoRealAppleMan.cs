using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class NamoRealAppleMan : Namo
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

    public Namo namo;
    public override void Init()
    {

        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        SetHandEffect(effect, true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "Namo_Punch"));
        deadOperate.Add(new SkillBase(this, this, CreateAttObj));

        AddTimer(5, deadSelf);
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 5,0,animation:"IdolAttackSkill1"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 12,0,animation:"NamoPsychicSkill1"));
        //if(Skill2()) updateOperate.Add(new SkillBase(this, this, StarAttackSummon, 18,1));
        //if(Skill3()) updateOperate.Add(new SkillBase(this, this, CreateDefObj, 15,2));
    }
    public void CreateAttObj()
    {
        GameObject G =  SummonAttackObj(attackObj);
        G.transform.position = GetMyTransform().position;
        G.GetComponent<AttExplodeObject>().SetDefault(this, 5, GetMyTeam(),  persent:namo.GetSkillFactorSkill1(1)*namo.GetSkillDamagePersent(0));

    }
    public void deadSelf()
    {
        GetDamage(GetHpm(),critical,criticalDamage,this,100);
    }
}
