using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class ThrepleShotBuf : BufBase
{
    
    System.IDisposable disposable;
    public ThrepleShotBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        disposable = namo.OnCreateAttObj.Subscribe(att =>
        {
            for(int i=0;i<2;i++)
            {
                GameObject attCopy =  BattlePullingManager.InstantiatePulling(att.gameObject);
                AttThrowObject attCopyObj = attCopy.GetComponent<AttThrowObject>();
                attCopyObj.Copy(att);
                attCopy.transform.position += att.transform.right * (-0.1f*i - 0.1f);
            }
        });
        
        namoAbilityStat abilityStat = namo.GetAbilityStat();
        abilityStat.attackCopy += 2;
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        if (disposable != null)
        {
            disposable.Dispose();
            disposable = null;
        }
        return true;
    }
}
