using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VamPireAttackObj : AttThrowObject
{
    protected override (bool,float) HitDamage(Collider2D collision)
    {
        (bool hit, float t_damage) = base.HitDamage(collision);
        if (hit)
        {
            myNamo.GetHeal(t_damage);
            return (true,t_damage);
        }
        return (false,0);
    }
}