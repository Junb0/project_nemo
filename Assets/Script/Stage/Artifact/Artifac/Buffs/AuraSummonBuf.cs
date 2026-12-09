using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class AuraSummonBuf : BufBase
{
    public AuraSummonBuf(Namo namo, float time, BuffData buffData) : base(namo, time)
    {
        priority = 8;
    }
    public override void Init()
    {
        namo.AddSummonChain(new SummonAuraChain());
    }
    public override void UpdateBuf()
    {
    }
}
