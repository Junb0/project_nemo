using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class AttackFirstGuardBless : StageBlessing//공격만이 최선의 방어
{
    public AttackFirstGuardBless(int id) : base(id){}

    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            int level = (int)(NemoStageStatGetter.GetStat(StatType.Hp) / 100) + 1;
            for(int i=0;i<StageBinder.namoDeckCreate.GetNemoCount();i++)
            {
                StageBinder.namoDeckCreate.DeckNamoList[i].StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Damage,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.15f * level,
                    layer = StatLayer.FinalMultiply,
                });
            }
        });
    }
}
