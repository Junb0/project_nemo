using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class FireDamageAmpBuf : BufBase
{
    BuffData buffData;
    int index = -1;
    System.IDisposable disposable;
    public FireDamageAmpBuf(Namo namo, float time, BuffData buffData) : base(namo, time)
    {
        this.buffData = buffData;
    }
    public override void Init()
    {
        Apply();
        disposable = NemoOtherStat.OnChangeOtherStat[buffData.pos].Subscribe(_ => Apply()).AddTo(namo);
    }
    void Apply()
    {
        if (index != -1)
        {
            namo.StatRemove(index, NamoStat.StatType.Damage);
        }
        index = namo.StatAdd(new modifierStat()
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = 0.1f * NemoOtherStat.GetStat(buffData.pos, NamoStat.StatType.k_Fire),
            layer = StatLayer.FinalMultiply,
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
        if (index != -1)
        {
            namo.StatRemove(index, NamoStat.StatType.Damage);
            index = -1;
        }
        return true;
    }
}
