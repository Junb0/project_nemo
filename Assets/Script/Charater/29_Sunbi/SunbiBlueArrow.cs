using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SunbiBlueArrow : AttThrowObject
{
    public Sprite icon1;
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (HitDamage(collision).Item1)
        {
            Debuf(collision);
        }
    }

    private void Debuf(Collider2D collision)
    {
        Namo namo;
        collision.TryGetComponent(out namo);
        if (namo != null && namo.IsState<DisHalf>() == false)
        {
            float dis = namo.GetDistance();
            namo.AddState(new DisHalf(namo, 5f), icon1);
            if (dis >= 0.5f)
            {
                namo.SetDis(dis / 2);
                namo.AddTimer(5f, () => { namo.SetDis(dis); });
            }
        }
    }
}
class DisHalf : DummyBuff
{
    public DisHalf(Namo namo, float time) : base(namo, time)
    {}
}
