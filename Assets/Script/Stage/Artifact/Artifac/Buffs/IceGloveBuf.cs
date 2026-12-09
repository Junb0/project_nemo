using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class IceGloveBuf : BufBase
{
    public IceGloveBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Hp,
            type = NamoStat.ModifierType.Additive,
            value = 0.4f,
            layer = StatLayer.FinalMultiply,
        });
    }
}
