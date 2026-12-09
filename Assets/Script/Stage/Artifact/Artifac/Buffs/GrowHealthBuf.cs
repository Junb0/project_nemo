using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class GrowHealthBuf : BufBase
{
    private float timer;
    public GrowHealthBuf(Namo namo, float time, BuffData buffData) : base(namo, time)
    {
        timer = 0;
    }
    public override void Init()
    {
        
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if(timer >= 5f)
        {
            timer = 0;
            namo.GetHeal(namo.GetHpm() / 200 * namo.GetStat(NamoStat.StatType.k_Grow));
        }
    }
}
