using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class ResurrectionBuf1 : ResurrectionBuf
{
    public ResurrectionBuf1(Namo namo, float time, float percent) : base(namo, time, percent){}
    public override void Init()
    {
        disposable = namo.OnDieCheck.Subscribe(_ =>
        {
            if(namo.GetHp() > 0) return;
            if(namo.IsState<GuardEngelBuf>()) return;
            namo.GetHeal(namo.GetHpm() * percent / 100f);
            RemoveBuf();
        });
    }

}
