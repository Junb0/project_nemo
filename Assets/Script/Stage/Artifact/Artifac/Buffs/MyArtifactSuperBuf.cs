using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class MyArtifactSuperBuf : BufBase
{
    BuffData buffData;
    public MyArtifactSuperBuf(Namo namo, float time, BuffData buffData) : base(namo, time)
    {
        this.buffData = buffData;
    }
    public override void Init()
    {
        namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Damage,
            type = NamoStat.ModifierType.Additive,
            value = NemoStageStatGetter.GetStat(StatType.Damage) * 0.5f / 100,
            layer = StatLayer.Multiply,
        });
        namo.StatAdd(new modifierStat()            
        {
            statType = NamoStat.StatType.Hp,
            type = NamoStat.ModifierType.Additive,
            value = NemoStageStatGetter.GetStat(StatType.Hp) * 0.5f / 100,
            layer = StatLayer.Multiply,
        });
    }
}
