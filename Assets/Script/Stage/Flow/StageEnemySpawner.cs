using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class StageEnemySpawner
{
    private NamoCreateManager namoCreateManager;
    private List<Namo> spawnedNamoList = new List<Namo>();
    public Subject<bool> OnAllEnemyDie = new Subject<bool>();


    private bool isForceClear = false;
    public void ClearSpawnedEnemies()
    {
        isForceClear = true;
        for (int i = spawnedNamoList.Count - 1; i >= 0; i--)
        {
            if (spawnedNamoList[i] != null)
            {
                spawnedNamoList[i].SetDie();
            }
        }
        spawnedNamoList.Clear();
    }
    public Namo SpawnEnemyTower(StageFlowInfoDatabase.StageActSpawn stageActSpawn, float FinalHP = 1, float FinalDamage = 1, float FinalSize = 1, float FinalAttSpeed = 1, bool skill1 = false, bool skill2 = false, bool skill3 = false)
    {
         if(namoCreateManager == null)
        {
            namoCreateManager = StageBinder.namoDeckCreate.GetComponent<NamoCreateManager>();
        }
        isForceClear = false;
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();

        string nemoKey = "Nemo/" + stageActSpawn.enemyId;
        Namo createdNamo = namoCreateManager.CreateBlack(stageActSpawn.spawnPosition, nemoKey);

        if (stageActSpawn.spawnPreset == -1)
        {
            createdNamo.transform.position = stageActSpawn.spawnPosition;
        }
        else
        {
            createdNamo.transform.position = StageFlowInfoDatabase.POSITION_PRESET[stageActSpawn.spawnPreset];
        }
        NemoInfoDatabase.NemoStatData nemoStatData;
        nemoStatData = nemoInfoDatabase.GetNemoDefaultStat(stageActSpawn.enemyId);


        nemoStatData.hp =  FinalHP;
        nemoStatData.damage = nemoStatData.attFactor *FinalDamage;

        nemoStatData.size *= FinalSize;
        nemoStatData.attackSpeed *= FinalAttSpeed;


        createdNamo.SetStatData(nemoStatData, NemoStageStatGetter.GetNull(),-1,skill1, skill2, skill3);
        createdNamo.SetGold(stageActSpawn.gold);

        spawnedNamoList.Add(createdNamo);

        createdNamo.OnDie.Take(1).Subscribe(nemo =>
        {
            spawnedNamoList.Remove(nemo);

            if (spawnedNamoList.Count == 0)
            {
                if (NormalStageSystem.GetState() != NormalStageSystem.State.REVIVEWAIT)
                {
                    OnAllEnemyDie.OnNext(isForceClear);
                }
            }
        });
        return createdNamo;
    }
    public Namo SpawnEnemy(StageFlowInfoDatabase.StageActSpawn stageActSpawn, float FinalHP = 1, float FinalDamage = 1, float FinalSize = 1, float FinalAttSpeed = 1, bool skill1 = false, bool skill2 = false, bool skill3 = false, bool stageStat = true)
    {
        if(namoCreateManager == null)
        {
            namoCreateManager = StageBinder.namoDeckCreate.GetComponent<NamoCreateManager>();
        }
        isForceClear = false;
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
         StageEnemyStatDatabase enemyStatDatabase;
        if(NormalStageSystem.STAGE_TYPE == StageType.ANOTHER_STAGE)
        {
            enemyStatDatabase = DatabaseCenter.Get<AnotherEnemyStatDatabase>();
        }
        else if(NormalStageSystem.stageInfo.isHardMode)
        {
            enemyStatDatabase = DatabaseCenter.Get<HardEnemyStatDatabase>();
        }
        else
        {
            enemyStatDatabase = DatabaseCenter.Get<NormalEnemyStatDatabase>();
        }

        string nemoKey = "Nemo/" + stageActSpawn.enemyId;
        Namo createdNamo = namoCreateManager.CreateBlack(stageActSpawn.spawnPosition, nemoKey);

        if (stageActSpawn.spawnPreset == -1)
        {
            createdNamo.transform.position = stageActSpawn.spawnPosition;
        }
        else
        {
            createdNamo.transform.position = StageFlowInfoDatabase.POSITION_PRESET[stageActSpawn.spawnPreset];
        }
        NemoInfoDatabase.NemoStatData nemoStatData;
        nemoStatData = nemoInfoDatabase.GetNemoDefaultStat(stageActSpawn.enemyId);

        if (!stageStat)
        {
            nemoStatData.hp = nemoStatData.hpFactor * 500 * FinalHP;
            nemoStatData.damage = nemoStatData.attFactor * 12 * FinalDamage;
        }
        else
        {

            nemoStatData.hp = nemoStatData.hpFactor * enemyStatDatabase.GetEnemyStat(NormalStageSystem.GetStageWorld(), NormalStageSystem.GetStageLevel()).hp * FinalHP;
            nemoStatData.damage = nemoStatData.attFactor * enemyStatDatabase.GetEnemyStat(NormalStageSystem.GetStageWorld(), NormalStageSystem.GetStageLevel()).attack * FinalDamage;

        }
        nemoStatData.size *= FinalSize;
        nemoStatData.attackSpeed *= FinalAttSpeed;


        createdNamo.SetStatData(nemoStatData, NemoStageStatGetter.GetNull(), -1, skill1, skill2, skill3);
        createdNamo.SetGold(stageActSpawn.gold);

        spawnedNamoList.Add(createdNamo);

        createdNamo.OnDie.Take(1).Subscribe(nemo =>
        {
            spawnedNamoList.Remove(nemo);

            if (spawnedNamoList.Count == 0)
            {
                if (NormalStageSystem.GetState() != NormalStageSystem.State.REVIVEWAIT)
                {
                    OnAllEnemyDie.OnNext(isForceClear);
                }
            }
        });
        return createdNamo;
    }
}
