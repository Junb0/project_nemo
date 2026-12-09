using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NamoIceNinjaSkill2 : SkillDeco
{
    private Namo namo;


    TimeAction timer;

    public UnityAction action;

    public NamoIceNinjaSkill2(IComponent component, Namo namo, UnityAction action) : base(component)
    {
        this.namo = namo;
        timer = null;
        this.action = action;
    }

    public override void Operate()
    {
        if ( namo.GetTargetDis() && namo.IsSkill(1) && namo.GetHpm()/2 >= namo.GetHp())
        {
            namo.UseSkill(1);
            namo.AddQueueAnimation("IceAttack", action);
        }
    }
}