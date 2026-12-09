using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class TimeAccelerationGateBless : StageBlessing//시간 가속 관문
{
    public TimeAccelerationGateBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            foreach(var namo in StageBinder.namoDeckCreate.DeckNamoList)
            {
                namo.StatAdd(new modifierStat()
                {
                    statType = NamoStat.StatType.AttackSpeed,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.15f,
                    layer = StatLayer.FinalMultiply,
                });
            }
        });
    }
}
