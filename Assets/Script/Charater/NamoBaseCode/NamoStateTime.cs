using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UniRx;

public class NamoStateTime : Decorator
{
    private Namo namo;
    public NamoStateTime(IComponent component, Namo namo) : base(component)
    {
        this.namo = namo;
    }

    public override void Operate()
    {
        if(namo == null)
        {
            return;
        }
        if(namo.GetState() == null)
        {
            return;
        }
        foreach (var i in namo.GetState().ToList()) // 리스트 복사본 사용
        {
            if (i != null)
            {
                i.UpdateBuf();
            }
        }
    }
}