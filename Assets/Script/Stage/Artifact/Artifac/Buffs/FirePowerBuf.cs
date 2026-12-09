using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class FirePowerBuf : BufBase
{
    public FirePowerBuf(Namo namo, float time) : base(namo, time)
    {
        percent = 0;
    }
    float baseDamage = 0;
    int percent;
    public override void Init()
    {
        baseDamage = namo.GetAttDamage();
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        int now = (int)((namo.GetHp() / namo.GetHpm())*100f);
        if (now != percent)
        {
            namo.AddBlessPlusDamage(now*baseDamage*0.01f);

            percent = now;
        }
    }
}
