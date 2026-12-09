using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class GuanYuNormalAttack : NamoNormalAttack
{

    int count = 0;
    List<string> attackAnimations;
    public GuanYuNormalAttack(IComponent component, Namo namo, List<string> animation) : base(component, namo, null)
    {
        attackAnimations = animation;
    }

    public override void Operate()
    {
        if (namo.GetTargetDis())
        {
            if (namo.SetAnimationNormalAttack(attackAnimations[count]))
            {
                count++;
                if (count >= attackAnimations.Count)
                {
                    count = 0;
                }
            }
        }
    }
}