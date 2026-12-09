using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoFindEnemySheep : NamoFindEnemy
{
    private Namo namo;
    private Namo parent;
    public NamoFindEnemySheep(IComponent component, Namo namo, Namo parent) : base(component,namo)
    {
        this.namo = namo;
        this.parent = parent;
    }

    public override void Operate()
    {
        if(parent.GetMyTransform().gameObject.activeSelf)
        {
            namo.SetTargetNamo(parent.GetTargetNamo());
            namo.SetTargetDis((namo.GetMyTransform().position - parent.GetTargetPos()).magnitude);
            namo.SetTargetPos(parent.GetTargetPos());
            return;
        }
        base.Operate();
    }
}
