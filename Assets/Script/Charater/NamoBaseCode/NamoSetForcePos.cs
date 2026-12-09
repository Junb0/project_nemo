using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoSetForcePos : Decorator
{
    private Namo namo;
    private float time;
    public  NamoSetForcePos(IComponent component, Namo namo) : base(component)
    {
        this.namo = namo;
    }

    public override void Operate()
    {
        if(namo.GetForceSetPos() != Vector2.right*1000)
        {
            time+=Time.deltaTime;
            if(time > 2f)
            {
                namo.SetForceSetPos(Vector2.right*1000);
                time = 0;
                return;
            }
            namo.SetXspeed(0);
            namo.SetYspeed(0);
            namo.GetMyTransform().position += ( (Vector3)namo.GetForceSetPos()-namo.GetMyTransform().position)*Time.deltaTime*10;
            if((namo.GetMyTransform().position - (Vector3)namo.GetForceSetPos()).magnitude < 0.1f)
            {
                namo.SetForceSetPos(Vector2.right*1000);
                time = 0;
            }
        }
    }
}
