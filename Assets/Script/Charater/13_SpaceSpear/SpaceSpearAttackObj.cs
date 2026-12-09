using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpaceSpearAttackObj : AttThrowObject
{

    private GameObject effect;

    public void SetSpecial(GameObject effect)
    {
        this.effect = effect;
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag != "Namo") return;
        
        if (HitDamage(collision).Item1 && meetDestroy)
        {
            Debuf(collision);
            DestorySelf();
        }
    }

    private void Debuf(Collider2D collision)
    {
        Vector2 temp = collision.transform.position;
        collision.transform.position = myNamo.transform.position;
        myNamo.transform.position = temp;
        
        GameObject G = BattlePullingManager.InstantiatePulling(effect);
        G.transform.position = myNamo.transform.position;
        G = BattlePullingManager.InstantiatePulling(effect);
        G.transform.position = collision.transform.position;
        
    }
}
