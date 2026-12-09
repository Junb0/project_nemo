using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoIceSpiritKnockBack : AttThrowObject
{
    public Sprite icon;

    public Namo target;
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null) return;
        Namo namo;
        if (collision.TryGetComponent<Namo>(out namo))
        {
            if (namo.GetMyTeam() == myTeam) return;
            if (namo == myNamo) return;
            if(target != null && target != namo) return;
            namo.AddState(new DebufAnimationSpeedBuf(namo,0.5f,-1));
            base.OnTriggerEnter2D(collision);

        }
    }
}
