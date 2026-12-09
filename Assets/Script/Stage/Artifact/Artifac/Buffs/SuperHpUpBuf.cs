using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using System.Linq;

public class SuperHpUpBuf : BufBase
{
    BuffData buffData;
    public SuperHpUpBuf(Namo namo, float time,BuffData buffData) : base(namo, time)
    {
        this.buffData = buffData;
    }
    public override void Init()
    {
        int level = (int)NemoOtherStat.GetStat(buffData.pos,NamoStat.StatType.k_Grow);
        if(level > 0)
        {
            namo.StatAdd(new modifierStat()            
            {
                statType = NamoStat.StatType.Hp,
                type = NamoStat.ModifierType.Additive,
                value = 0.15f * level,
                layer = StatLayer.FinalMultiply,
            });
            namo.StatAdd(new modifierStat()            
            {
                statType = NamoStat.StatType.Damage,
                type = NamoStat.ModifierType.Additive,
                value = 0.15f * level,
                layer = StatLayer.FinalMultiply,
            });
        }
    }
}
