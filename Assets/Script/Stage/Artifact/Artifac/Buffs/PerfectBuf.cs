using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class PerfectBuf : BufBase
{
    public PerfectBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        int count = 0;
        count += (int)namo.GetStat(NamoStat.StatType.k_Poison);
        count += (int)namo.GetStat(NamoStat.StatType.k_Fire);
        count += (int)namo.GetStat(NamoStat.StatType.k_Electric);
        count += (int)namo.GetStat(NamoStat.StatType.k_Grow);
        namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = 0.05f * count,
            layer = StatLayer.FinalMultiply,
        });
        namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Hp,
            type = NamoStat.ModifierType.Additive,
            value = 0.05f * count,
            layer = StatLayer.FinalMultiply,
        });
    }
}
