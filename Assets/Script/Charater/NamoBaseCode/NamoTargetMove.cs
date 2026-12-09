using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoTargetMove : MoveDeco
{
    public float speed;
    public Namo namo;

    public NamoTargetMove( IComponent component, float speed, Namo namo) : base(component)
    {
        this.namo = namo;
    }

    public override void Operate()
    {
        Vector3 quaternionToTarget = Rotate();
        if(namo.GetXspeed() == 0 && namo.GetYspeed() == 0)
        if( namo.GetMyTransform().position != namo.GetTargetPos())
        Move(quaternionToTarget);
    }

    private Vector3 Rotate()
    {
        Vector3 myPos = namo.GetMyTransform().position;
        if(myPos == namo.GetTargetPos())return namo.GetMyTransform().up;
        Vector3 quaternionToTarget;
        if (namo.IsState<ScareBuf>())
            quaternionToTarget = Quaternion.Euler(0, 0, 1) * (myPos - namo.GetTargetPos());
        else
            quaternionToTarget = Quaternion.Euler(0, 0, 1) * (namo.GetTargetPos()- myPos);
        Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
        namo.GetMyTransform().rotation = Quaternion.RotateTowards(namo.GetMyTransform().rotation, targetRotation, 250 * namo.GetTimeScale());//����
        return quaternionToTarget;
    }
    private void Move(Vector3 quaternionToTarget)
    {
        float temp_speed = namo.GetMoveSpeed();

        if (!namo.GetTargetDis())
            namo.GetMyTransform().position += quaternionToTarget.normalized * temp_speed * namo.GetTimeScale()/2;//�̵�
    }
}
