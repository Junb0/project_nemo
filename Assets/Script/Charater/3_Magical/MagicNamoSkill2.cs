using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicNamoSkill2 : SkillDeco
{
    private Namo namo;

    public MagicNamoSkill2(IComponent component, Namo namo) : base(component)
    {
        this.namo = namo;
    }

    public override void Operate()
    {
        if ( namo.GetTargetDis() && namo.IsSkill(1))
        {
            namo.UseSkill(1);
            namo.AddQueueAnimation("Namo_MagicAttackSkill2");
        }
    }
}
