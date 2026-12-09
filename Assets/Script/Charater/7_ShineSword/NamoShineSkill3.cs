using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoShineSkill3 : SkillDeco
{
    private Namo namo;

    TimeAction timer;

    public NamoShineSkill3(IComponent component, Namo namo) : base(component)
    {
        this.namo = namo;
        timer = null;
    }

    public override void Operate()
    {
        if (namo.GetTargetDis(0.1f) && namo.IsSkill(2))
        {
            namo.UseSkill(2);
            namo.AddQueueAnimation("ShineSword_SmashAttack");
        }
    }
}