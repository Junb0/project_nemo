using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UniRx;
using Unity.VisualScripting;

//디버프 받으면 발광
public class TowerStageBossDebuf: TowerStage
{
    TowerStageData data;
    Namo bossNamo2;
    public override void Init(TowerStageData data)
    {
        this.data = data;
        NemoInfoDatabase.NemoStatData s = data.bossNamo.statData;
        
        data.bossNamo.OnGetBuff.Subscribe(buf =>
        {
            {
                data.bossNamo.GetHeal(data.bossNamo.GetHpm());
                data.bossNamo.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Damage,
                    type = NamoStat.ModifierType.Additive,
                    value = 3f,
                    layer = StatLayer.FinalMultiply,
                });
                data.bossNamo.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.AttackSpeed,
                    type = NamoStat.ModifierType.Additive,
                    value = 1f,
                    layer = StatLayer.FinalMultiply,
                });
                data.bossNamo.SetDef(90f);
                data.bossNamo.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.MoveSpeed,
                    type = NamoStat.ModifierType.Additive,
                    value = 1f,
                    layer = StatLayer.FinalMultiply,
                });
                data.bossNamo.GetComponent<SpriteRenderer>().color = Color.red;
            }
        });
    }

}
