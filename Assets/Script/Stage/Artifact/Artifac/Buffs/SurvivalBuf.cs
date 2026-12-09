using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class SurvivalBuf : BufBase
{
    public float hpm = 0;
    public float now = 0;
    public SurvivalBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        hpm = namo.GetHpm();
        now = 0;
        namo.OnHitDamage.Subscribe(_ =>
        {
            now += _.Item2;
            if (now >= hpm * 0.1f)
            {
                now -= hpm * 0.1f;
                namo.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Damage,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.05f,
                    layer = StatLayer.FinalMultiply,
                });
                namo.AddCriticalDamage(10f);
            }
        }).AddTo(namo);
    }
}
