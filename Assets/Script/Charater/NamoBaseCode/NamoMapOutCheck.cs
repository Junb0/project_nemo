using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoMapOutCheck : Decorator
{
    public Namo namo;

    public float backTime = 0;

    public NamoMapOutCheck(IComponent component, Namo namo) : base(component)
    {
        this.namo = namo;
    }

    public override void Operate()
    {
        Move();
    }
    private void Move()
    {

        Vector3 pos = namo.GetMyTransform().position;
        if(NamoOutLine.outLeft > pos.x - namo.GetSize()*0.16f) pos.x = NamoOutLine.outLeft + namo.GetSize()*0.16f;
        if(NamoOutLine.outRight < pos.x + namo.GetSize()*0.16f) pos.x = NamoOutLine.outRight - namo.GetSize()*0.16f;
        if(NamoOutLine.outBottom > pos.y - namo.GetSize()*0.16f) pos.y = NamoOutLine.outBottom + namo.GetSize()*0.16f;
        if(NamoOutLine.outTop < pos.y + namo.GetSize()*0.16f && pos.y < 500) pos.y = NamoOutLine.outTop - namo.GetSize()*0.16f;
        if (pos.y >= 500)
        {
            backTime += Time.deltaTime;
            if (backTime > 6f)
            {
                pos.y = 0;
                backTime = 0;
            }
        }
        else
        {
            backTime -= Time.deltaTime;
            if (backTime < 0) backTime = 0;
        }
        namo.GetMyTransform().position = pos;
    }
}

