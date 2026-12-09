using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoScareMove : MoveDeco
{
    public float speed;
public Namo namo;

public NamoScareMove(IComponent component, float speed, Namo namo) : base(component)
    {
    this.speed = speed;
    this.namo = namo;
}

public override void Operate()
{
        if (!namo.IsState<ScareBuf>()) return;
    Vector3 quaternionToTarget = Rotate();
    if (namo.GetXspeed() == 0 && namo.GetYspeed() == 0)
        Move(quaternionToTarget);
}

private Vector3 Rotate()
{
    Vector3 myPos = namo.GetMyTransform().position;
    Vector3 quaternionToTarget = Quaternion.Euler(0, 0, 1) * (myPos - namo.GetTargetPos());
    Quaternion targetRotation = Quaternion.LookRotation(forward: Vector3.forward, upwards: quaternionToTarget);
    namo.GetMyTransform().rotation = Quaternion.RotateTowards(namo.GetMyTransform().rotation, targetRotation, 250 * namo.GetTimeScale());//����
    return quaternionToTarget;
}
private void Move(Vector3 quaternionToTarget)
{
    if (namo.GetTargetDis())
        namo.GetMyTransform().position += quaternionToTarget.normalized * speed * namo.GetTimeScale() / 2;//�̵�
}
}