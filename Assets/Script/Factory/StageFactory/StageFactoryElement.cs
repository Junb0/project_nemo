using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class StageFactoryElement
{
    [System.Serializable]
    public class SaveData
    {
        public int id;
        public DateTime lastCalculateTime;
        public int itemCount;
    }

    private StageFactorySystem.StageFactoryData data;
    public StageFactorySystem.StageFactoryData FactoryData => data;
    private SaveData saveData;
    public SaveData FactorySaveData => saveData;

    private MemberShip vipMemberShip;
    public MemberShip VipMemberShip => vipMemberShip;

    public float GetRealItemCount()
    {
        return saveData.itemCount / 1000f;
    }

    public void SetItemCount(float count)
    {
        if((double)count * 1000f >= int.MaxValue)
        {
            saveData.itemCount = int.MaxValue;
        }
        else
        {
            saveData.itemCount = (int)(count * 1000f);
        }

        if(saveData.itemCount < 0)
        {
            saveData.itemCount = 0;
        }
    }

    public void AddItemCount(float count)
    {
        if(saveData.itemCount + (double)(count * 1000f) >= int.MaxValue)
        {
            saveData.itemCount = int.MaxValue;
        }
        else
        {
            saveData.itemCount += (int)(count * 1000f);
        }

        if(saveData.itemCount < 0)
        {
            saveData.itemCount = 0;
        }
    }

    public void Clear()
    {
        saveData.itemCount = 0;
    }

    public StageFactoryElement(SaveData saveData, StageFactorySystem.StageFactoryData data, MemberShip vipMemberShip)
    {
        this.saveData = saveData;
        this.data = data;
        this.vipMemberShip = vipMemberShip;
    }

    public ItemArgs GetNowReward()
    {
        return new ItemArgs(data.item_id, (int)GetRealItemCount());
    }

    public ItemArgs Claim()
    {
        ItemArgs reward = GetNowReward();

        AddItemCount(-(int)reward.value);
        
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(new List<ItemArgs> { reward });

        return reward;
    }
    
    public StageInfoDatabase.StageInfo GetNowStageInfo()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        StageInfoDatabase stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>();

        var stage = stageDB.GetLastClearStageData();

        int targetWorld = stage.world;

        if(targetWorld == 0)
        {
            targetWorld = 1;
        }

        int targetStage = stage.stage;
        if(targetStage == 0)
        {
            targetStage = 1;
        }

        var stageInfo = stageInfoDatabase.GetStageInfo($"{targetWorld}-{targetStage}", true);

        return stageInfo;
    }


    public void ApplyTime()
    {
        TimeSpan progressTime = BackEndManager.Instance.GetCurrentServerTime() - saveData.lastCalculateTime;

        if(progressTime.TotalMinutes < 1)
        {
            return;
        }

        int totalMinutes = (int)progressTime.TotalMinutes;

        float addCount = 0;
        
        if(totalMinutes * GetAmountPerHour() / 60f > float.MaxValue)
        {
            addCount = float.MaxValue;
        }
        else
        {
            addCount = totalMinutes * GetAmountPerHour() / 60f;
        }

        if(addCount <= 0)
        {
            return;
        }

        AddItemCount(addCount);

        int maxCount = GetMaxCount();

        if (GetRealItemCount() > maxCount)
        {
            SetItemCount(maxCount);
        }


        saveData.lastCalculateTime = BackEndManager.Instance.GetCurrentServerTime();
    }

    public float GetStageRewardValue()
    {
        StageInfoDatabase.StageInfo stageInfo = GetNowStageInfo();

        switch(data.item_id)
        {
            case 17:
                return stageInfo.reward.nemoExp;

            case 16:
                return stageInfo.stageCostStamina;
            
            case 11:
                float middleGold 
                    = (stageInfo.reward.goldRange.x + stageInfo.reward.goldRange.y) / 2f;
                return middleGold;

            case 30:
                return stageInfo.stageCostStamina;
        }

        return 0;
    }

    public ItemArgs GetMaxReward()
    {
        int maxCount = GetMaxCount();

        return new ItemArgs(data.item_id, maxCount);
    }

    public ItemArgs GetRewardByMinute(int minute)
    {
        float rewardValue = GetAmountPerHour() * minute / 60f;

        if(rewardValue > float.MaxValue)
        {
            rewardValue = float.MaxValue;
        }

        return new ItemArgs(data.item_id, (int)rewardValue);
    }

    public int GetMaxCount()
    {
        if(vipMemberShip.IsActive())
        {
            return (int)(data.max_amount * GetStageRewardValue()) * 2;
        }
        else
        {
            return (int)(data.max_amount * GetStageRewardValue());
        }
    }

    public float GetAmountPerHour()
    {
        if(vipMemberShip.IsActive())
        {
           return data.amount_per_hour * GetStageRewardValue() * 2;
        }
        else
        {
            return data.amount_per_hour * GetStageRewardValue();
        }
    }
}
