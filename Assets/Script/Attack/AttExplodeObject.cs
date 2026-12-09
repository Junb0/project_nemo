using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttExplodeObject : AttThrowObject
{
    private Animator animator;

    public void SetDefault(Namo namo, float knockPower, Team team, float persent = 100)
    {
        base.SetDefault(namo, knockPower, team, persent);
        if (animator == null) animator = GetComponent<Animator>();
        attType = AttType.Explode;
    }
    public void SetAnimation(string str)
    {
        attType = AttType.Explode;
        if (animator == null) animator = GetComponent<Animator>();
        animator.Play(str, 0, 0);

    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag != "Namo")return;
        if (HitDamage(collision).Item1 && meetDestroy)
            DestorySelf();
    }
    protected override void KnockBack(Namo namo)
    {
        if (knockPower > 0)
        {
            namo.SetXspeed(namo.GetMyTransform().up.x * -knockPower);
            namo.SetYspeed(namo.GetMyTransform().up.y * -knockPower);
        }
    }
}
