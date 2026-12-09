using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class SummonLifeUpBuf : BufBase
{
    int count = 0;
    public SummonLifeUpBuf(Namo namo, float time) : base(namo, time)
    {
        count = 0;
    }
    public override void Init()
    {
        namo.OnAttack.Subscribe(att =>
        {
            if(count>=5)return;
            count++;
            namo.AddLife(1);
            namo.StatAdd(new modifierStat()
            {
                statType = NamoStat.StatType.Damage,
                type = NamoStat.ModifierType.Additive,
                value = 0.25f,
                layer = StatLayer.FinalMultiply,
            });
        }).AddTo(namo);
    }
}
