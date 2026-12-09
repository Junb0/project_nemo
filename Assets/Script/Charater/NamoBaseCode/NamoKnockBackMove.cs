using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoKnockBackMove : Decorator
{
    public Namo namo;
    private float xspeed;
    private float yspeed;
    public NamoKnockBackMove(IComponent component, Namo namo) : base(component)
    {
        this.namo = namo;
    }

    public override void Operate()
    {
        xspeed = namo.GetXspeed();
        yspeed = namo.GetYspeed();
        if (xspeed != 0 || yspeed != 0)
        {

            xspeed = xspeed * Mathf.Pow(0.000001f, namo.GetTimeScale());
            yspeed = yspeed * Mathf.Pow(0.000001f, namo.GetTimeScale());

            if (Mathf.Abs(xspeed) < 0.05f) xspeed = 0;
            if (Mathf.Abs(yspeed) < 0.05f) yspeed = 0;

            namo.GetMyTransform().position += new Vector3(xspeed, yspeed) * namo.GetTimeScale() * (1-namo.KnockBackGuard);



            namo.SetXspeed(xspeed);
            namo.SetYspeed(yspeed);
        }
    }


}
