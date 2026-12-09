using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class WinnerOnlyBless : StageBlessing//승자독식식
{
    public WinnerOnlyBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        StageBinder.stageActSystem.OnEndActFrontSubject.Subscribe(_ =>
        {
            float damage = 0;
            int index = 0;
            for (int i = 0; i < StageBinder.namoDeckCreate.GetNemoCount(); i++)
            {
                if (StageBinder.namoDeckCreate.DeckNamoList[i].GetDamageScore() > damage)
                {
                    damage = StageBinder.namoDeckCreate.DeckNamoList[i].GetDamageScore();
                    index = i;
                }
            }
            NemoStageStatGetter.AddUnitStatModifier(index, new modifierStat()
            {
                statType = NamoStat.StatType.Damage,
                type = NamoStat.ModifierType.Additive,
                value = 0.05f,
                layer = StatLayer.FinalMultiply,
            });
            NemoStageStatGetter.AddUnitStatModifier(index, new modifierStat()
            {
                statType = NamoStat.StatType.Hp,
                type = NamoStat.ModifierType.Additive,
                value = 0.05f,
                layer = StatLayer.FinalMultiply,
            });
        });
    }
}
