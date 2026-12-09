using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using BackEnd;

public class PicnicFoodSystem
{
    [System.Serializable]
    public class FoodSaveData
    {
        public int id;
        public bool isNormalMode;
    }
    [System.Serializable]
    public class SaveData
    {
        public List<FoodSaveData> selectedIds = new List<FoodSaveData>();
        public bool isCanGetReward = false;
        public bool isCooking = false;
    }

    public class PicnicRewardReward
    {
        public int id;
        public ItemArgs reward;
    }

    [System.Serializable]
    public class PicnicData
    {
        public class PicnicReward
        {
            public ItemArgs reward;
            public float ratio;
        }
        [CSVColumn] public int id;
        [CSVColumn] public string normal_rewards;
        [CSVColumn] public string special_rewards;

        public PicnicReward[] GetNormalRewards()
        {
            string[] split = normal_rewards.Split("/");
            PicnicReward[] rewards = new PicnicReward[split.Length];
            for (int i = 0; i < split.Length; i++)
            {
                string[] rewardSplit = split[i].Split("-");
                rewards[i] = new PicnicReward
                {
                    reward = new ItemArgs(int.Parse(rewardSplit[0]), int.Parse(rewardSplit[2])),
                    ratio = float.Parse(rewardSplit[1])
                };
            }
            return rewards;
        }

        public PicnicRewardReward GetRandomNormalReward()
        {
            var rewards = GetNormalRewards();
            float totalRatio = rewards.Sum(r => r.ratio);
            float randomValue = Random.Range(0, totalRatio);
            float cumulativeRatio = 0f;

            foreach (var reward in rewards)
            {
                cumulativeRatio += reward.ratio;
                if (randomValue <= cumulativeRatio)
                {
                    return new PicnicRewardReward { id = id, reward = reward.reward };
                }
            }
            return null; // Should not reach here if ratios are set correctly
        }

        public PicnicReward[] GetSpecialRewards()
        {
            string[] split = special_rewards.Split("/");
            PicnicReward[] rewards = new PicnicReward[split.Length];
            for (int i = 0; i < split.Length; i++)
            {
                string[] rewardSplit = split[i].Split("-");
                rewards[i] = new PicnicReward
                {
                    reward = new ItemArgs(int.Parse(rewardSplit[0]), int.Parse(rewardSplit[2])),
                    ratio = float.Parse(rewardSplit[1])
                };
            }
            return rewards;
        }

        public PicnicRewardReward GetRandomSpecialReward()
        {
            var rewards = GetSpecialRewards();
            float totalRatio = rewards.Sum(r => r.ratio);
            float randomValue = Random.Range(0, totalRatio);
            float cumulativeRatio = 0f;

            foreach (var reward in rewards)
            {
                cumulativeRatio += reward.ratio;
                if (randomValue <= cumulativeRatio)
                {
                    return new PicnicRewardReward { id = id, reward = reward.reward };
                }
            }
            return null; // Should not reach here if ratios are set correctly
        }
    }

    private SaveData saveData;
    private Dictionary<int, PicnicData> picnicDataDict;

    public Subject<Unit> OnCompleteCooking = new Subject<Unit>();

    public PicnicFoodSystem(int saveId, PeriodicResetHandler periodicResetHandler)
    {
        List<PicnicData> picnicDataList = TableManager.Get<PicnicData>("Table/PicnicFoodData");
        
        picnicDataDict = picnicDataList.ToDictionary(data => data.id, data => data);

        saveData = SaveDataManager.Instance.Get<SaveData>("PicnicFood/"+saveId);

        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "PicnicFood" + saveId, () =>
        {
            // saveData.selectId = 0;
            // SaveDataManager.Instance.Save("PicnicFood/" + saveId, saveData);
            SetCookCompleted();
        });
    }

    public void SetCookCompleted()
    {
        saveData.isCanGetReward = true;

        OnCompleteCooking.OnNext(Unit.Default);
    }

    public List<PicnicData> GetAllPicnicData()
    {
        return picnicDataDict.Values.ToList();
    }

    public List<FoodSaveData> GetSelectedFood()
    {
        return saveData.selectedIds;
    }
    public void StartCooking(List<FoodSaveData> ids)
    {
        saveData.selectedIds = ids;
        saveData.isCanGetReward = false;
        saveData.isCooking = true;

        SaveDataManager.Instance.SaveImmediately();

        Param logParam = new Param();
        for(int i = 0; i < ids.Count; i++)
        {
            logParam.Add("food"+i, ids[i].id);
            logParam.Add("isNormal"+i, ids[i].isNormalMode);
        }
        Backend.GameLog.InsertLogV2("PicnicFood", logParam);

    }

    public PicnicRewardReward[] GetRandomReward()
    {
        List<PicnicRewardReward> rewards = new List<PicnicRewardReward>();
        List<FoodSaveData> selectedIds = saveData.selectedIds;

        if (selectedIds.Count == 0)
            return null;
        
        for(int i = 0; i < selectedIds.Count; i++)
        {
            if (selectedIds[i].id == 0)
                return null;

            if (picnicDataDict.ContainsKey(selectedIds[i].id))
            {
                if(selectedIds[i].isNormalMode)
                {
                    var reward = picnicDataDict[selectedIds[i].id].GetRandomNormalReward();
                    if (reward != null)
                        rewards.Add(reward);
                }
                else
                {
                    var reward = picnicDataDict[selectedIds[i].id].GetRandomSpecialReward();
                    if (reward != null)
                        rewards.Add(reward);
                }
            }
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        for(int i = 0; i < rewards.Count; i++)
        {
            var itemData = itemsDB.AddItem(rewards[i].reward.id, rewards[i].reward.value);
        }
        saveData.isCooking = false;

        saveData.selectedIds.Clear();

        Param logParam = new Param();
        for(int i = 0; i < rewards.Count; i++)
        {
            logParam.Add("Reward"+rewards[i].id, rewards[i].reward.id);
            logParam.Add("RewardValue"+rewards[i].id, rewards[i].reward.value.ToString());
        }
        Backend.GameLog.InsertLogV2("PicnicFoodReward", logParam);

        return rewards.ToArray();
    }

    public bool IsCanGetReward()
    {
        return saveData.isCanGetReward;
    }
    public bool IsCooking()
    {
        return saveData.isCooking;
    }
}
