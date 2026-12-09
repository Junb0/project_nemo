using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class SolidBodyBless : StageBlessing//끝없는 힘
{
    public SolidBodyBless(int id) : base(id){}

    protected override void BlessingEffect()
    {
        
        for(int i=0;i<NemoStageStatGetter.GetNemoCount();i++)
        {
            NemoStageStatGetter.AddUnitStatModifier(i, new modifierStat()
            {
                statType = NamoStat.StatType.Hp,
                type = NamoStat.ModifierType.Additive,
                value = 0.2f,
                layer = StatLayer.FinalMultiply,
            });
        }
    }
}
