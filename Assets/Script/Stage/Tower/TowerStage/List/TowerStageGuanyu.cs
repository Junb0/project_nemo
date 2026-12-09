using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UniRx;

//슬라임 15초마다 소환 10초후 제거 및 힐
public class TowerStageGuanyu : TowerStage
{
    TowerStageData data;
    private bool isSpawn = false;
    public override void Init(TowerStageData data)
    {
        this.data = data;
        isSpawn = false;
        data.bossNamo.OnDieCheck.Subscribe(_ =>
        {

            if (isSpawn) return;
            isSpawn = true;
            for (int i = 0; i < 50; i++)
            {
                NemoInfoDatabase.NemoStatData s = data.bossNamo.statData;
                StageFlowInfoDatabase.StageActSpawn stageActSpawn = new StageFlowInfoDatabase.StageActSpawn()
                {
                    spawnPreset = -1
                };
                TowerInfoDataBase towerDB = DatabaseCenter.Get<TowerInfoDataBase>();

                {
                    stageActSpawn.enemyId = 1033;
                    stageActSpawn.spawnPosition = StageBattleWaveSystem.GetPos(25);
                    data.stageEnemySpawner.SpawnEnemyTower(stageActSpawn, s.hp / 10, (float)s.damage / 5, 1, 1, true, true, true);
                }
            }
        });
        
    }

}