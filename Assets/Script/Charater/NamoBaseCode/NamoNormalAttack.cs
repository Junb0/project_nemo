using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class NamoNormalAttack : ActionDeco
{
    protected Namo namo;
    protected string animation;
    public NamoNormalAttack(IComponent component, Namo namo, string animation) : base(component)
    {
        this.namo = namo;
        this.animation = animation;
    }

    public override void Operate()
    {
        if (namo.GetTargetDis())
        {
            namo.SetAnimationNormalAttack(animation);
        }

    }
}
