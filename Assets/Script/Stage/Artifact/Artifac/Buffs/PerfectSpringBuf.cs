using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class PerfectSpringBuf : BufBase
{
    public PerfectSpringBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.AttackSpeed,
            type = NamoStat.ModifierType.Additive,
            value = 0.5f,
            layer = StatLayer.FinalMultiply,
        });
        namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.MoveSpeed,
            type = NamoStat.ModifierType.Additive,
            value = 0.5f,
            layer = StatLayer.FinalMultiply,
        });
    }
}
