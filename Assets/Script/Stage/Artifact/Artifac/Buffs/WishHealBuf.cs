using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class WishHealBuf : BufBase
{
    float count = 0;
    public WishHealBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        count += Time.deltaTime;
        if (count >= 5)
        {
            count = 0;
            namo.GetHeal(namo.GetHpm() * 0.01f);
        }
    }
}
