using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class HolyGrailDebuf : BufBase
{
    public HolyGrailDebuf(Namo namo, float time, int level) : base(namo, time)
    {
        this.level = level;
    }
    public override void Init()
    {
        namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = (1f - level*0.05f),
            layer = StatLayer.DeBuff,
        });
        namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.MoveSpeed,
            type = NamoStat.ModifierType.Additive,
            value = (1f - level*0.05f),
            layer = StatLayer.DeBuff,
        });
    }
}
