using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class IceFreezeBuf : BufBase
{
    float timer = 0;
    public IceFreezeBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        timer = 6f;
    }
    public override void UpdateBuf()
    {
        base.UpdateBuf();
        timer += Time.deltaTime;
        if (timer >= 8f)
        {
            timer = 0;
            namo.AddState(new IceFreezeRealBuf(namo, 2f));
            namo.StatAdd(new modifierStat()            
            {
                statType = NamoStat.StatType.Damage,
                type = NamoStat.ModifierType.Additive,
                value = 0.3f,
                layer = StatLayer.FinalMultiply,
            });
        }
    }
}
