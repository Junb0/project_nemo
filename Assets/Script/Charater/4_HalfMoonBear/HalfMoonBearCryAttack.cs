using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HalfMoonBearCryAttack : AttThrowObject
{
    private Sprite spr1;
    public float time;
    public void SetDebufSprite(Sprite spr1)
    {
        this.spr1 = spr1;
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag != "Namo") return;
        if (HitDamage(collision).Item1)
        {
            Debuf(collision);
        }
    }

    private void Debuf(Collider2D collision)
    {
        Namo namo = collision.GetComponent<Namo>();
        {
            namo.AddState(new ScareBuf(namo, time),spr1);
        }
    }
}