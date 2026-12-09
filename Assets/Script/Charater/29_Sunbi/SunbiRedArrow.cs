using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SunbiRedArrow : AttThrowObject
{
    public Sprite icon1;
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        Namo namo;
        collision.TryGetComponent(out namo);
        if(namo!=null)
        {
            if(namo.GetDis()<0.5f || namo.IsState<DisHalf>() == true)
            {
                persent+=150;
            }
        }
        base.OnTriggerEnter2D(collision);
    }

}
