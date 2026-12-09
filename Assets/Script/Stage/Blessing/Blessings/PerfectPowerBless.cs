using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class PerfectPowerBless : StageBlessing // 완성된 힘
{
    public PerfectPowerBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        StageBinder.stageTraitController.OnTraitLevelUp.Subscribe(_ =>
        {
            if (StageBinder.stageTraitController.GetLevel(_) > 2)
            {
                for (int i = 0; i < NemoStageStatGetter.GetNemoCount(); i++)
                {
                    NemoStageStatGetter.AddUnitStatModifier(i, new modifierStat()
                    {
                        statType = NamoStat.StatType.Damage,
                        type = NamoStat.ModifierType.Additive,
                        value = 0.3f,
                        layer = StatLayer.FinalMultiply,
                    });
                    NemoStageStatGetter.AddUnitStatModifier(i, new modifierStat()
                    {
                        statType = NamoStat.StatType.Hp,
                        type = NamoStat.ModifierType.Additive,
                        value = 0.3f,
                        layer = StatLayer.FinalMultiply,
                    });
                }
            }
        });
        foreach (var trait in StageBinder.stageTraitController.StageTraits)
        {
            if (trait.Value.level > 2)
            {
                for (int i = 0; i < NemoStageStatGetter.GetNemoCount(); i++)
                {
                    NemoStageStatGetter.AddUnitStatModifier(i, new modifierStat()
                    {
                        statType = NamoStat.StatType.Damage,
                        type = NamoStat.ModifierType.Additive,
                        value = 0.3f,
                        layer = StatLayer.FinalMultiply,
                    });
                    NemoStageStatGetter.AddUnitStatModifier(i, new modifierStat()
                    {
                        statType = NamoStat.StatType.Hp,
                        type = NamoStat.ModifierType.Additive,
                        value = 0.3f,
                        layer = StatLayer.FinalMultiply,
                    });
                }
            }
        }
    }
}
