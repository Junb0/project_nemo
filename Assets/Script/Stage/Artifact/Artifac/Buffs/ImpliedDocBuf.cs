using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class ImpliedDocBuf : BufBase
{
    float count = 0;
    int idx= -1;
    public ImpliedDocBuf(Namo namo, float time) : base(namo, time)
    {
    }
    
    public override void Init()
    {
        namo.OnSummonNamo.Subscribe(n =>
        {
            Debug.Log("Summon Namo");
            int count = namo.GetSummonNamoList().Count;
            if(idx != -1)
            {
                namo.StatRemove(idx, NamoStat.StatType.Damage);
            }
            idx = namo.StatAdd(new modifierStat()            
            {
                statType = NamoStat.StatType.Damage,
                type = NamoStat.ModifierType.Additive,
                value = 0.2f * count,
                layer = StatLayer.RFinalMultiply,
            });
            Debug.Log("Summon Count : " + count);
        }).AddTo(namo);
    }
}
