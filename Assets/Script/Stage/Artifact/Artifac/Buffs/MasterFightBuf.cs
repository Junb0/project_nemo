using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class MasterFightBuf : BufBase
{
    System.IDisposable disposable;
    private float count = 0;
    public MasterFightBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        disposable = namo.OnAttack.Subscribe(_ =>
        {
            if (count >= 10) return;
            count++;
            namo.StatAdd(new modifierStat()            
            {
                statType = NamoStat.StatType.Damage,
                type = NamoStat.ModifierType.Additive,
                value = 0.03f,
                layer = StatLayer.FinalMultiply,
            });
        });
    }
    public override bool RemoveBuf()
    {
        if (!base.RemoveBuf()) return false;
        if (disposable != null)
        {
            disposable.Dispose();
            disposable = null;
        }
        return true;
    }
}
