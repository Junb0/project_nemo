using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class RitualSwordBuf : BufBase
{
    public RitualSwordBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        // 아군네모가 죽을떄마다 공속, 이속업
        for (int i = 0; i < StageBinder.namoDeckCreate.DeckNamoList.Count; i++)
        {
            Namo n = StageBinder.namoDeckCreate.DeckNamoList[i];
            if (n == null || n == namo) continue;
            n.OnDie.Take(1).Subscribe(_ =>
            {
                namo.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.MoveSpeed,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.1f,
                    layer = StatLayer.FinalMultiply,
                });
                namo.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.AttackSpeed,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.2f,
                    layer = StatLayer.FinalMultiply,
                });
            });
        }
    }
}
