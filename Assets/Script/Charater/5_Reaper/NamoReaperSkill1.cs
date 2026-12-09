using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoReaperSkill1 : SkillDeco
{
    private Namo namo;

    public NamoReaperSkill1(IComponent component, Namo namo) : base(component)
    {
        this.namo = namo;
    }

    public override void Operate()
    {
        if ( namo.GetTargetDis(0.3f) && namo.IsSkill(0))
        {
            namo.UseSkill(0);
            namo.AddQueueAnimation("Reaper_HalfMoonAttack");
        }
    }
}
