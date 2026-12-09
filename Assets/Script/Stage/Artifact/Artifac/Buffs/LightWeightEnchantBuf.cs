using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class LightWeightEnchantBuf : BufBase
{
    public LightWeightEnchantBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        namo.StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.AttackSpeed,
            type = NamoStat.ModifierType.Additive,
            value = 0.25f,
            layer = StatLayer.RFinalMultiply,
        });
    }
}
