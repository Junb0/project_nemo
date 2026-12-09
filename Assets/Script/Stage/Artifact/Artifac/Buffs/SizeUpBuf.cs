using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class SizeUpBuf : BufBase
{
    public SizeUpBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        //namo.SetSize(1.5f);
        namo.AddBlessPlusDamage(namo.GetHpm() * 0.01f);
    }
}
