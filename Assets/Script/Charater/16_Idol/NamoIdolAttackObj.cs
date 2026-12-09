using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NamoIdolAttackObj : AttThrowObject
{
    public Transform effectObj;

    protected override void OnEnable()
    {
        base.OnEnable();
        if (effectObj == null)
        {
            effectObj = transform.GetChild(0);
        }
    }

    public override void DestorySelf()
    {
        if (effectObj != null)
        {
            effectObj.gameObject.SetActive(false);
        }
        base.DestorySelf();
    }

}
