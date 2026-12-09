using System.Collections;
using System.Collections.Generic;
using UnityEngine;

    //Namo_BowSlowShot
public class BowSlowShowSkill3 : SkillDeco
{
    private Namo namo;


    public BowSlowShowSkill3(IComponent component, Namo namo) : base(component)
    {
        this.namo = namo;

    }

    public override void Operate()
    {
        if (namo.GetTargetDis() && namo.IsSkill(2))
        {
            namo.UseSkill(2);
            namo.AddQueueAnimation("Namo_BowSlowShot");
        }
    }
}