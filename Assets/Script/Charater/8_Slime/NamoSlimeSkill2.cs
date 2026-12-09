using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class NamoSlimeSkill2 : SkillDeco
{
    private Namo namo;


    TimeAction timer;

    public NamoSlimeSkill2(IComponent component, Namo namo) : base(component)
    {
        this.namo = namo;
        timer = null;
    }

    public override void Operate()
    {
        if (namo.GetTargetDis() && namo.IsSkill(1))
        {
            namo.UseSkill(1);
            namo.AddQueueAnimation("SlimeBig", Effect);
        }
    }
    private void Effect()
    {

    }
}