using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoBorderCollie : Namo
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

    [SerializeField] private GameObject sheep;

    private List<NamoSheep> sheeps;

    [SerializeField]
    private GameObject attackObj;

    public override void Init()
    {
        id = 1013;
        sheeps = new List<NamoSheep>();
        

        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);


        SetHandEffect(effect, true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        updateOperate.Add(new NamoNormalAttack(this, this, "NamoSheepAttack"));
        if(Skill1()) startOperate.Add(new SkillBase(this, this, SummonSheep, 0, addDis:44455f));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 10,0,animation:"NamoInFernoSkill1"));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, 12,0,animation:"NamoPsychicSkill1"));
        if(Skill2()) updateOperate.Add(new SkillBase(this, this, AttackSheep, 1, addDis:0.4f));
        //if(Skill3()) updateOperate.Add(new SkillBase(this, this, CreateDefObj, 15,2));
    }
    public void SummonSheep()
    {
        Debug.Log("양소환");
        for(int i=0;i<5;i++)
        {
            GameObject G = SummonAttackObj(sheep,transform.parent);
            G.transform.position = transform.position;
            G.transform.Rotate(0,0,i*60);
            G.transform.Translate(Vector2.up*0.1f);
            NamoSheep namo = G.GetComponent<NamoSheep>();
            namo.SetStatData(statData,plusStatData,-1);
            namo.SetParent(this);
            sheeps.Add(namo);
        }
    }
    public void AttackSheep()
    {
        int check = 0;
        for(int i=0;i<sheeps.Count;i++)
        {
            if(sheeps[i] != null)
            {
                if(sheeps[i].gameObject.activeSelf)
                {
                    check = 1;
                    sheeps[i].SetAnimtion("NamoSheepSkill2");
                }
            }
        }
        if(check == 0)
        {
            SetAnimtion("NamoSheepSkill2");
        }
    }
    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj,transform);
        AttThrowObject att = G.transform.GetComponent<AttThrowObject>();
        att.SetDefault(this, 8, GetMyTeam(), null, transform.position, persent:200*GetSkillDamagePersent(1));
        att.meetDestroy = false;
        SetFrontSpeed(10);
    }
}