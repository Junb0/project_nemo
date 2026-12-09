using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class StunPowerBuf : BufBase
{
    public StunPowerBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        //namo.AddState(new SleepBuf(namo,5));
        namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = 0.5f,
            layer = StatLayer.FinalMultiply,
        });
    }
}
