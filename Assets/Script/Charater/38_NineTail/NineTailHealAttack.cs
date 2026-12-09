using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class NineTailHealAttack : AttThrowObject
{
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        //base.OnTriggerEnter2D(collision);
        if (collision.tag != "Namo") return;
        (bool, float) hitResult = HitDamage(collision);
        if (hitResult.Item1 && meetDestroy)
        {
            Transform p = myNamo.transform.parent;
            for (int i = 0; i < p.childCount; i++)
            {
                if (p.GetChild(i).tag != "Namo") continue;
                Namo namo = p.GetChild(i).GetComponent<Namo>();
                if (namo != null && namo.gameObject.activeSelf)
                {
                    namo.GetHeal(hitResult.Item2);
                }
            }
            DestorySelf();
        }
    }
}