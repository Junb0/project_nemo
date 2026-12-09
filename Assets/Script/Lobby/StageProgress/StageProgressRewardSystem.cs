using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UniRx;
using System;

public class StageProgressRewardData
{
    [CSVColumn] public int id;
    [CSVColumn] public int world;
    [CSVColumn] public int stage;
    [CSVColumn] public int wave;
    [CSVColumn] public int reward_id;
    [CSVColumn] public int reward_count;

    public ItemArgs GetItemArgs()
    {
        return new ItemArgs(reward_id, reward_count);
    }
}


public class StageProgressRewardSystem : IDisposable
{
    public enum StagePrgressRewardType
    {
        Disable,
        Claimable,
        Claimed,
    }

    [System.Serializable]
    public class SaveData
    {
        public List<int> clearedIds = new List<int>();
        public int lastClearedIds = 0;

        public bool IsClaimed(int rewardId)
        {
            if(rewardId <= lastClearedIds)
            {
                return true;
            }

            if (clearedIds.Contains(rewardId))
            {
                return true;
            }
            return false;
        }

        public void Optimization()
        {
            int max = clearedIds.Max();
            for(int i = lastClearedIds + 1; i <= max; i++)
            {
                if(!clearedIds.Contains(i))
                {
                    break;
                }
             
                if(lastClearedIds < i)
                {
                    lastClearedIds = i;
                    clearedIds.Remove(i);
                }
            }
        }
    }

    private SaveData saveData;

    private Dictionary<int, Dictionary<int, List<StageProgressRewardData>>> stageProgressRewardData = new Dictionary<int, Dictionary<int, List<StageProgressRewardData>>>();
    private Dictionary<int, StageProgressRewardData> stageProgressRewardDataById = new Dictionary<int, StageProgressRewardData>();

    public Subject<Unit> OnAllClaimed = new Subject<Unit>();

    private string csvPath = "Table/stage_progress_reward";
    private string saveDataKey = "StageProgress";
    private int[] MAX_STAGE = new int[] { 100 };

    public string REDDOT_KEY = "StageReward";

    private StageDB currentStageDB;

    private IDisposable missionEventDisposable;

    public StageProgressRewardSystem(string csvPath, string saveDataKey, int[] maxStage, StageDB stageDB, string redDotKey)
    {
        this.csvPath = csvPath;
        this.saveDataKey = saveDataKey;
        this.MAX_STAGE = maxStage;
        this.currentStageDB = stageDB;
        this.REDDOT_KEY = redDotKey;
        var data = TableManager.Get<StageProgressRewardData>(csvPath);

        foreach (var item in data)
        {
            if (!stageProgressRewardData.ContainsKey(item.world))
            {
                stageProgressRewardData[item.world] = new Dictionary<int, List<StageProgressRewardData>>();
            }
            if (!stageProgressRewardData[item.world].ContainsKey(item.stage))
            {
                stageProgressRewardData[item.world][item.stage] = new List<StageProgressRewardData>();
            }
            stageProgressRewardData[item.world][item.stage].Add(item);

            stageProgressRewardDataById.Add(item.id, item);
        }
    
        saveData = SaveDataManager.Instance.Get<SaveData>(saveDataKey);

        RestoreRedDot();

        missionEventDisposable = EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>().Subscribe(_ =>
        {            
            if(_.missionType == MissionType.Stage_clear)
            {
                RestoreRedDot();
            }
        });
        // EventBroadcaster.GetSubject<FlowDot.Events.StageClear>().Subscribe(_ =>
        // {
        //     RestoreRedDot();
        // });
    } 

    public void Dispose()
    {
        missionEventDisposable.Dispose();
    }

    public void RestoreRedDot()
    {
        if(HasNotClaimedReward())
        {
            RedDotController.ActiveRedDot(REDDOT_KEY);
        }
        else
        {
            RedDotController.DisableRedDot(REDDOT_KEY);
        }
    }


    public StageProgressRewardData GetStageProgressRewardData(int world, int stage, int wave)
    {
        if (stageProgressRewardData.ContainsKey(world) && stageProgressRewardData[world].ContainsKey(stage))
        {
            foreach (var item in stageProgressRewardData[world][stage])
            {
                if (item.wave == wave)
                {
                    return item;
                }
            }
        }
        
        return null;
    }

    public StageProgressRewardData[] GetStageProgressRewardDatas(int world, int stage)
    {
        if (stageProgressRewardData.ContainsKey(world) && stageProgressRewardData[world].ContainsKey(stage))
        {
            return stageProgressRewardData[world][stage].ToArray();
        }
        
        return new StageProgressRewardData[0];
    }


    public ItemArgs ClaimReward(int id, bool isAutoSave = true)
    {
        if (saveData.IsClaimed(id))
        {
            return null;
        }
    
        ItemArgs itemArgs = stageProgressRewardDataById[id].GetItemArgs();

        saveData.clearedIds.Add(id);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(itemArgs.id, itemArgs.value, isAutoSave);

        RestoreRedDot();
        saveData.Optimization();

        return itemArgs;
    }

    public bool HasBeforeNotClaimedReward(int world, int stage)
    {
        
        for(int w = world; w > 0; w--)
        {
            int maxStage = 0;

            if(w == world)
            {
                maxStage = stage;
            }
            else
            {
                maxStage = MAX_STAGE[w - 1];
            }
            for(int i = 1; i < maxStage; i++)
            {
                if (stageProgressRewardData.ContainsKey(w))
                {
                    if(!stageProgressRewardData[w].ContainsKey(i))
                    {
                        continue;
                    }
                    foreach (var item in stageProgressRewardData[w][i])
                    {
                        if (!saveData.IsClaimed(item.id))
                        {
                            return true;
                        }
                    }
                }
            }
        }
        return false;
    }

    public bool HasAfterNotClaimedReward(int world, int stage)
    {
        var lastCleared = currentStageDB.GetLastClearStageData();
        

        for(int w = world; w <= lastCleared.world; w++)
        {
            int lastClearStage = 0;
            if(w < lastCleared.world)
            {
                lastClearStage = MAX_STAGE[w - 1];
            }
            else
            {
                lastClearStage = lastCleared.stage;
            }

            for(int i = stage + 1; i <= lastClearStage; i++)
            {
                if (stageProgressRewardData.ContainsKey(w) && stageProgressRewardData[w].ContainsKey(i))
                {
                    foreach (var item in stageProgressRewardData[w][i])
                    {
                        if (!saveData.IsClaimed(item.id))
                        {
                            return true;
                        }
                    }
                }
            }
        }
        return false;
    }

    public bool HasNotClaimedReward()
    {
        var lastCleared = currentStageDB.GetLastClearStageData();

        for (int w = 1; w <= lastCleared.world; w++)
        {
            if (stageProgressRewardData.ContainsKey(w))
            {
                foreach (var stageData in stageProgressRewardData[w])
                {
                    foreach (var rewardData in stageData.Value)
                    {
                        if (GetStagePrgressRewardType(rewardData) == StagePrgressRewardType.Claimable)
                        {
                            return true;
                        }
                    }
                }
            }
        }

        return false;
    }

    public List<ItemArgs> ClaimAll()
    {
        var lastCleared = currentStageDB.GetLastClearStageData();
        lastCleared.stage += 1;

        List<ItemArgs> claimedItems = new List<ItemArgs>();
        foreach (var worldData in stageProgressRewardData)
        {
            if (worldData.Key > lastCleared.world) continue;

            foreach (var stageData in worldData.Value)
            {
                if(lastCleared.world < worldData.Key)
                {
                    if (stageData.Key > lastCleared.stage) continue;
                }

                foreach (var rewardData in stageData.Value)
                {
                    if(GetStagePrgressRewardType(rewardData) == StagePrgressRewardType.Claimable)
                    {
                        ItemArgs itemArgs = ClaimReward(rewardData.id, false);
                        if (itemArgs != null)
                        {
                            claimedItems.Add(itemArgs);
                        }
                    }
                }
            }
        }

        OnAllClaimed.OnNext(Unit.Default);
        // SaveDataManager.Instance.Save();
        SaveDataManager.Instance.SaveImmediately();
        

        return claimedItems;
    }

    public StagePrgressRewardType GetStagePrgressRewardType(StageProgressRewardData targetData)
    {
        StagePrgressRewardType stagePrgressRewardType = StagePrgressRewardType.Disable;

        var lastCleared = currentStageDB.GetLastClearStageData();
        bool IsClaimed = saveData.IsClaimed(targetData.id);
        int lastWave = currentStageDB.GetClearWave(lastCleared.world, lastCleared.stage);
        
        if(lastCleared.stage >= MAX_STAGE[lastCleared.world - 1])
        {
            lastCleared.world += 1;
            lastCleared.stage = 0;
        }

        if (lastCleared.world > targetData.world)
        {
            stagePrgressRewardType = StagePrgressRewardType.Claimable;
        }
        else if (lastCleared.world == targetData.world)
        {
            if (lastCleared.stage >= targetData.stage)
            {
                stagePrgressRewardType = StagePrgressRewardType.Claimable;
            }
            else if(lastCleared.stage + 1 == targetData.stage)
            {
                if (lastWave >= targetData.wave)
                {
                    stagePrgressRewardType = StagePrgressRewardType.Claimable;
                }
            }
        }

        if(stagePrgressRewardType == StagePrgressRewardType.Claimable && IsClaimed)
        {
            stagePrgressRewardType = StagePrgressRewardType.Claimed;
        }

        return stagePrgressRewardType;
    }



    public void Compress(int lastWorld, int lastStage)
    {
        if(lastWorld <= 2)
        {
            int id = GetMaxIdToWorldStage(lastWorld, lastStage);
            if(id > 0)
            {
                saveData.lastClearedIds = id;
            }
        }
    }

    public int GetMaxIdToWorldStage(int world, int stage)
    {
        int maxId = 0;
        if (stageProgressRewardData.ContainsKey(world) && stageProgressRewardData[world].ContainsKey(stage))
        {
            foreach (var item in stageProgressRewardData[world][stage])
            {
                if (item.id > maxId)
                {
                    maxId = item.id;
                }
            }
        }
        return maxId;
    }
}
