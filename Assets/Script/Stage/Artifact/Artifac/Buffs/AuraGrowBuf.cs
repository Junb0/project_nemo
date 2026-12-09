using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class AuraGrowBuf : BufBase
{
    public AuraGrowBuf(Namo namo, float time, BuffData buffData) : base(namo, time)
    {
        priority = 4;
    }
    public override void Init()
    {
        namo.AddAuraChain(new DAuraUpgrade());
    }
    public override void UpdateBuf()
    {
    }
}
