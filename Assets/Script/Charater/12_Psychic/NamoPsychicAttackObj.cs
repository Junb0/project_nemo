using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoPsychicAttackObj  : AttThrowObject
{
    private Namo namo;
    private Sprite spr;

    public void SetDebufSprite(Sprite spr, Namo namo)
    {
        this.spr = spr;
        this.namo = namo;
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag != "Namo") return;
        if (HitDamage(collision).Item1)
        {
            Debuf(collision);
            if(meetDestroy)
                DestorySelf();
        }
    }

    private void Debuf(Collider2D collision)
    {
        Namo namo = collision.GetComponent<Namo>();
        namo.AddState(new TimeScaleBuff(namo,2,0),spr);
    }
}