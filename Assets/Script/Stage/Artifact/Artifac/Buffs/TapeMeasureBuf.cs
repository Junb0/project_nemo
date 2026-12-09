using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class TapeMeasureBuf : BufBase
{
    private int count;
    private float timer;
    public TapeMeasureBuf(Namo namo, float time) : base(namo, time)
    {
        count = 0;
        timer = 0;
    }
    public override void Init()
    {
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if (timer >= 1f)
        {
            Transform t = namo.transform.parent.parent.Find("Black");
            int tempCount = 0;
            for (int i = 0; i < t.childCount; i++)
            {
                if (t.GetChild(i).gameObject.activeSelf)
                {
                    if (Vector2.Distance(t.GetChild(i).position, namo.transform.position) < 1f)
                        tempCount++;
                }
            }

            if (tempCount != count)
            {
                namo.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Damage,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.1f * (tempCount - count),
                    layer = StatLayer.FinalMultiply,
                });
                count = tempCount;
            }
            timer = 0;
        }
    }
}
