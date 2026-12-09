using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class HealerHealMagic : AttThrowObject
{
    public float healPower = 0;
    public float shieldPower = 0;
    public float time = 4;
    protected override void OnEnable()
    {
        base.OnEnable();
        life = time;
        ResetEvent();
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        //base.OnTriggerEnter2D(collision);
        if (collision.tag != "Namo") return;
        HitHeal(collision, healPower, shieldPower);
        
    }
}
