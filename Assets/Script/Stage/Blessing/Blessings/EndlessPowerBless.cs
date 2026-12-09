using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class EndlessPowerBless : StageBlessing//끝없는 힘
{
    public EndlessPowerBless(int id) : base(id){}

    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            int level = (int)(NemoStageStatGetter.GetStat(StatType.Damage) / 100) + 1;
            foreach(var namo in StageBinder.namoDeckCreate.DeckNamoList)
            {
                namo.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Damage,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.1f * level,
                    layer = StatLayer.FinalMultiply,
                });
            }
        });
    }
}
