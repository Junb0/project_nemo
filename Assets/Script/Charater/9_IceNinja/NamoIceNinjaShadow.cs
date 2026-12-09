using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoIceNinjaShadow : Namo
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


    public override void Init()
    {
        base.Init();
        SetImage(whiteNamo, whiteRightHand, whiteLeftHand, blackNamo, blackRightHand, blackLeftHand);

        SetHandEffect(effect, true);
        //updateOperate.Add(new FighterSkill(this, this, effect));
        // updateOperate.Add(new NamoIceNinjaSkill2(this, this, CreateMe));
        fixedUpdateOperate.Add(new NamoTargetMove(this, GetMoveSpeed(), this));
        updateOperate.Add(new NamoFindEnemy(this, this));
        deadOperate.Add(new SkillBase(this, this, CreateAttObj));
        //if(Skill1()) updateOperate.Add(new SkillBase(this, this, null, "IceSkill1", 16,0));
        
    }
    public void CreateAttObj()
    {
        GameObject G = SummonAttackObj(attackObj);
        G.transform.position = GetMyTransform().position;
        G.GetComponent<AttExplodeObject>().SetDefault(this, 5, GetMyTeam(), persent: 200);
    }
}