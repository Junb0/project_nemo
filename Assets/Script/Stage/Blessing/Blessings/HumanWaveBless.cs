using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class HumanWaveBless : StageBlessing//인해전술
{
    public HumanWaveBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreateAfter.Subscribe(_ =>
        {
            int count = StageBinder.namoDeckCreate.CreatedNamoList.Count;
            foreach(var namo in StageBinder.namoDeckCreate.CreatedNamoList)
            {
                namo.StatAdd(new modifierStat()
                {
                    statType = NamoStat.StatType.Damage,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.03f * count,
                    layer = StatLayer.FinalMultiply,
                });
                namo.StatAdd(new modifierStat()
                {
                    statType = NamoStat.StatType.Hp,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.03f * count,
                    layer = StatLayer.FinalMultiply,
                });
            }
            
        });
    }
}
