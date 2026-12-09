using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class IceFreezeRealBuf : HideBuf
{
    public IceFreezeRealBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        base.Init();
        namo.AddState(new TimeScaleBuff(namo, time, 0f));
    }
}
