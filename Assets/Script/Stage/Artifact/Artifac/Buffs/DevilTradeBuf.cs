using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class DevilTradeBuf : BufBase
{
    public DevilTradeBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        namo.AddDamageAttackerChain(new DChainPoisonx2());
    }
    public override void UpdateBuf()
    {
    }
}
