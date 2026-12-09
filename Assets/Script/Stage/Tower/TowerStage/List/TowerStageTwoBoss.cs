using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UniRx;
using Unity.VisualScripting;

//슬라임 15초마다 소환 10초후 제거 및 힐
public class TowerStageTwoBoss: TowerStage
{
    TowerStageData data;
    Namo bossNamo2;
    public override void Init(TowerStageData data)
    {
        this.data = data;
        NemoInfoDatabase.NemoStatData s = data.bossNamo.statData;
        StageFlowInfoDatabase.StageActSpawn stageActSpawn = new StageFlowInfoDatabase.StageActSpawn()
        {
            spawnPreset = -1
        };
        TowerInfoDataBase towerDB = DatabaseCenter.Get<TowerInfoDataBase>();

        {
            stageActSpawn.enemyId = data.bossNamo.GetId();
            stageActSpawn.spawnPosition = StageBattleWaveSystem.GetPos(21);
            bossNamo2 = data.stageEnemySpawner.SpawnEnemyTower(stageActSpawn, s.hp, (float)s.damage, 3, 1, true, true, true);
        }
        data.bossNamo.transform.position = StageBattleWaveSystem.GetPos(30);

        data.bossNamo.OnDieCheck.Subscribe(_ =>
        {
            StageBinder.normalStageSystem.StartCoroutine(BossUpgrade());
        });
        bossNamo2.OnDieCheck.Subscribe(_ =>
        {
            StageBinder.normalStageSystem.StartCoroutine(BossUpgrade());
        });
    }
    IEnumerator BossUpgrade()
    {
        yield return new WaitForSeconds(5f);
        if (bossNamo2 != null && bossNamo2.gameObject.activeSelf)
        {
            bossNamo2.GetHeal(bossNamo2.GetHpm());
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
        }
        else if(data.bossNamo != null && data.bossNamo.gameObject.activeSelf)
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
        }
    }
}
