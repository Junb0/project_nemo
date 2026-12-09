using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoHealerSkill3 : SkillDeco
{
    private Namo namo;


    public NamoHealerSkill3(IComponent component, Namo namo) : base(component)
    {
        this.namo = namo;

    }

    public override void Operate()
    {
        if ( namo.GetTargetDis() && namo.IsSkill(2))
        {
            namo.UseSkill(2);
            namo.AddQueueAnimation("NamoHealerExplode");
        }
    }
}