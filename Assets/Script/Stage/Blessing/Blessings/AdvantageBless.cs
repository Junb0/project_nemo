using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Buffers.Text;

public class AdvantageBless : StageBlessing//유리한 전장
{
    public AdvantageBless(int id) : base(id){}
    protected override void BlessingEffect()
    {        
        StageBinder.stageActSystem.OnSpawnBossSubject.Subscribe(_ =>
        {
            _.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.MoveSpeed,
                    type = NamoStat.ModifierType.Additive,
                    value = -0.25f,
                    layer = StatLayer.FinalMultiply,
                });
        });
        StageBinder.stageActSystem.OnSpawnMonsterSubject.Subscribe(_ =>
        {
            _.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.MoveSpeed,
                    type = NamoStat.ModifierType.Additive,
                    value = -0.25f,
                    layer = StatLayer.FinalMultiply,
                });
        });
    }
}
