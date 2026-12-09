using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class PowerInflationBless : StageBlessing//파워 인플레이션
{
    public PowerInflationBless(int id) : base(id){}
    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreate.Subscribe(_ =>
        {
            foreach(var namo in StageBinder.namoDeckCreate.CreatedNamoList)
            {
                namo.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Damage,
                    type = NamoStat.ModifierType.Additive,
                    value = 1f,
                    layer = StatLayer.FinalMultiply,
                });
            }
        });
        StageBinder.stageActSystem.OnSpawnBossSubject.Subscribe(_ =>
        {
            _.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Damage,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.6f,
                    layer = StatLayer.FinalMultiply,
                });
        });
        StageBinder.stageActSystem.OnSpawnMonsterSubject.Subscribe(_ =>
        {
            _.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Damage,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.6f,
                    layer = StatLayer.FinalMultiply,
                });
        });
    }
}
