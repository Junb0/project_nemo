using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class PartyFDamageBuf : BufBase
{
    public PartyFDamageBuf(Namo namo, float time) : base(namo, time)
    {
    }
    public override void Init()
    {
        for (int i = 0; i < StageBinder.namoDeckCreate.DeckNamoList.Count; i++)
        {
            StageBinder.namoDeckCreate.DeckNamoList[i].StatAdd(new modifierStat()
            {
                statType = NamoStat.StatType.Damage,
                type = NamoStat.ModifierType.Additive,
                value = 0.2f,
                layer = StatLayer.RFinalMultiply,
            });
        }
    }
}
