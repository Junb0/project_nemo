using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class IcicleDebuf : DebufTimeScaleBuff
{
    public IcicleDebuf(Namo namo, float time, float speed) : base(namo, time, speed)
    {
    }
    public override void Init()
    {
        base.Init();
        namo.AddState(new DebufHitDamageUpBuf(namo, time, 2f));
    }
}
