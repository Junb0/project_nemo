using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class OverdoseBless : StageBlessing//과부화
{
    public OverdoseBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            int level = (int)(NemoStageStatGetter.GetStat(StatType.Damage) / 100) + 1;
            for(int i=0;i<StageBinder.namoDeckCreate.GetNemoCount();i++)
            {
                StageBinder.namoDeckCreate.DeckNamoList[i].StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Hp,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.15f * level,
                    layer = StatLayer.FinalMultiply,
                });
            }
        });
        
    }
}
