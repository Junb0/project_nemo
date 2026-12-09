using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoSheep : Namo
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

    private Namo borderCollie;
    public override void Init()
    {
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);
        SetHp(100);
        //SetMoveSpeed(1);
        SetAttDamage(5);
        SetDis(0.4f);

        SetHandEffect(effect, true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoNormalAttack(this, this, "NamoSheepAttack"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 10,0,animation:"NamoInFernoSkill1"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 12,0,animation:"NamoPsychicSkill1"));
        //if(Skill2()) updateOperate.Add(new SkillBase(this, this, null, 12,1,animation:"NamoSheepSkill2"));
        //if(Skill3()) updateOperate.Add(new SkillBase(this, this, CreateDefObj, 15,2));
        if (Skill3()) deadOperate.Add(new SkillBase(this, this, HealBorderCollie));
    }
    public void HealBorderCollie()
    {
        if(borderCollie!=null)
        {
            if(borderCollie.GetMyTransform().gameObject.activeSelf)
            {
                borderCollie.GetHeal((int)(borderCollie.GetHpm() * 0.2f));
            }
        }
    }
    public void SetParent(Namo namo)
    {
        borderCollie = namo;
        updateOperate.Add(new NamoFindEnemySheep(this, this,namo));
    }
    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj,transform);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 8, GetMyTeam(),null, transform.position, persent:200);
        att.meetDestroy = false;
        SetFrontSpeed(10);
    }
}