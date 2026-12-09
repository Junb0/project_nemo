using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class StageFactorySystem : ITickable
{
    [System.Serializable]
    public class SaveData
    {
        public Dictionary<int, StageFactoryElement.SaveData> stageFactoryElements = new Dictionary<int, StageFactoryElement.SaveData>();
        public int adsCount = 0;
    }

    [System.Serializable]
    public class StageFactoryData
    {
        [CSVColumn] public int machine_id;
        [CSVColumn] public int item_id;
        [CSVColumn] public float max_amount;
        [CSVColumn] public float amount_per_hour;
    }

    private List<StageFactoryElement> stageFactoryElements = new List<StageFactoryElement>();
    public List<StageFactoryElement> StageFactoryElements => stageFactoryElements;
    private SaveData saveData;

    private MemberShipSystem memberShipSystem;

    private string RedDotKey => "NemoTower/StageFactory";

    private static string ADS_KEY = "stage_factory_ads";
    public static int MAX_ADS_COUNT = 3;

    public StageFactorySystem(SaveDataManager saveDataManager, MemberShipSystem memberShipSystem, PeriodicResetHandler periodicResetHandler)
    {
        this.memberShipSystem = memberShipSystem;
        saveData = saveDataManager.Get<SaveData>("stage_factory");
        List<StageFactoryData> factoryDatas = TableManager.Get<StageFactoryData>("Table/stage_factory").ToList();
    
        for(int i = 0; i < factoryDatas.Count; i++)
        {
            if(saveData.stageFactoryElements.ContainsKey(factoryDatas[i].machine_id))
            {
                stageFactoryElements
                    .Add(new StageFactoryElement(saveData.stageFactoryElements[factoryDatas[i].machine_id], factoryDatas[i],
                        memberShipSystem.GetMemberShip(MemberShipType.VIP)));
            }
            else
            {
                StageFactoryElement.SaveData newSaveData = new StageFactoryElement.SaveData();
                newSaveData.id = factoryDatas[i].machine_id;
                newSaveData.lastCalculateTime = BackEndManager.Instance.GetCurrentServerTime();
                this.saveData.stageFactoryElements.Add(factoryDatas[i].machine_id, newSaveData);
                stageFactoryElements
                    .Add(new StageFactoryElement(saveData.stageFactoryElements[factoryDatas[i].machine_id], factoryDatas[i],
                        memberShipSystem.GetMemberShip(MemberShipType.VIP)));

            }
        }

        saveDataManager.Save();
        UpdateRedDot();

        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, ADS_KEY, OnDailyReset);
    }

    public void OnDailyReset()
    {
        saveData.adsCount = 0;
    }

    public int GetAdsCount()
    {
        return saveData.adsCount;
    }

    public List<ItemArgs> GetSkipAllReward(int minute)
    {
        List<ItemArgs> rewards = new List<ItemArgs>();

        for(int i = 0; i < stageFactoryElements.Count; i++)
        {
            ItemArgs reward = stageFactoryElements[i].GetRewardByMinute(minute);

            if(reward.value > 0)
            {
                rewards.Add(reward);
            }
        }

        return rewards;
    }

    public List<ItemArgs> OnSkipAll(int minute)
    {
        if(saveData.adsCount >= MAX_ADS_COUNT)
        {
            return null;
        }

        List<ItemArgs> rewards = new List<ItemArgs>();

        for(int i = 0; i < stageFactoryElements.Count; i++)
        {
            ItemArgs reward = stageFactoryElements[i].GetRewardByMinute(minute);

            if(reward.value > 0)
            {
                rewards.Add(reward);
            }
        }

        saveData.adsCount += 1;


        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(rewards);


        SaveDataManager.Instance.Save();
        return rewards;
    }

    public List<ItemArgs> ClaimAll()
    {
        List<ItemArgs> rewards = new List<ItemArgs>();

        for(int i = 0; i < stageFactoryElements.Count; i++)
        {
            ItemArgs reward = stageFactoryElements[i].Claim();

            if(reward.value > 0)
            {
                rewards.Add(reward);
            }
        }

        SaveDataManager.Instance.Save();
        EventBroadcaster.Broadcast
            (new FlowDot.Events.MissionEvent(MissionType.Stage_factory_claim, 1));

        return rewards;
    }

    public void Tick()
    {
        for(int i = 0; i < stageFactoryElements.Count; i++)
        {
            stageFactoryElements[i].ApplyTime();
        }
        UpdateRedDot();
    }

    public void UpdateRedDot()
    {
        bool isRedDot = false;
        for(int i = 0; i < stageFactoryElements.Count; i++)
        {
            if(stageFactoryElements[i].GetRealItemCount() >= 1)
            {
                isRedDot = true;
                break;
            }
        }

        if(isRedDot)
        {
            RedDotController.ActiveRedDot(RedDotKey);
        }
        else
        {
            RedDotController.DisableRedDot(RedDotKey);
        }
    }
}
