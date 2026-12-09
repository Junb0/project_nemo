using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class PowerDeflationBless : StageBlessing//파워 디플레이션
{
    public PowerDeflationBless(int id) : base(id) { }
    protected override void BlessingEffect()
    {
        StageBinder.namoDeckCreate.OnNamoDeckAllCreateAfter.Subscribe(_ =>
        {
            foreach(var namo in StageBinder.namoDeckCreate.CreatedNamoList)
            {
                namo.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Hp,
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
                    statType = NamoStat.StatType.Hp,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.6f,
                    layer = StatLayer.FinalMultiply,
                });
        });
        StageBinder.stageActSystem.OnSpawnMonsterSubject.Subscribe(_ =>
        {
            _.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Hp,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.6f,
                    layer = StatLayer.FinalMultiply,
                });
        });
    }
}
