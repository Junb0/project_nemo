using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class LastHolyGrailBuf : BufBase
{
    public LastHolyGrailBuf(Namo namo, float time) : base(namo, time)
    {
        percent = 0;
    }
    int percent;
    public override void Init()
    {
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        int now = (int)((namo.GetHp() / namo.GetHpm()) * 100f);
        if (now != percent)
        {
            namo.AddCritical( (now - percent) * 0.5f);
            percent = now;
        }

    }
}
