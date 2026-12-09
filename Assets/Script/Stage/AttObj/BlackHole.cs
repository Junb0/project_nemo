using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackHole : AttExplodeObject
{
    private Animator animator;
    protected override void KnockBack(Namo namo)
    {
        if (knockPower > 0)
        {
            Vector2 dir = namo.GetMyTransform().position - transform.position;
            dir.Normalize();
            namo.SetXspeed(dir.x * -knockPower);
            namo.SetYspeed(dir.y * -knockPower);
        }
    }
}
