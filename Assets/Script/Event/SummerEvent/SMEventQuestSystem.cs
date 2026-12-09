using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using System.Numerics;
using UniRx;

public class SMEventQuestSystem : ISMEvent
{
    public int ID { get; private set; }

    private int currencyId;

    private List<Mission> dailyMissions = new List<Mission>();
    public List<Mission> DailyMissions => dailyMissions;
    private List<Mission> eventMissions = new List<Mission>();
    public List<Mission> EventMissions => eventMissions;

    private MissionFactory missionFactory;

    [System.Serializable]
    private class SaveData
    {
        public Dictionary<int, Mission.SaveData> missionSaves = new();
        public bool isClaimedBonusReward = false;
    }

    private SaveData saveData;

    public class SMEventQuestData
    {
        //id,type,var,objective,reward_id,reward_amount
        [CSVColumn] public int id;
        [CSVColumn] public MissionType type;
        [CSVColumn] public int var;
        [CSVColumn] public BigInteger objective;
        [CSVColumn] public int reward_id;
        [CSVColumn] public BigInteger reward_amount;
        [CSVColumn] public int reward_id2;
        [CSVColumn] public BigInteger reward_amount2;
    }

    public string RedDotPath = "SMEvent/Quest/";
    private CompositeDisposable _disposables = new CompositeDisposable();
    
    private string dailyTableKey = "Table/event_daily_quest_summer_1";
    private string allTableKey = "Table/event_mission_summer_1";
    private string saveKey = "SMEventQuestSystem";
    private string resetkey = "SMDailyQuest";

    public SMEventQuestSystem(int id, int currencyId, MissionFactory missionFactory, PeriodicResetHandler periodicResetHandler,
        string dailyTableKey = "Table/event_daily_quest_summer_1",
        string allTableKey = "Table/event_mission_summer_1",
        string saveKey = "SMEventQuestSystem",
        string resetkey = "SMDailyQuest",
        string redDotPath = "SMEvent/Quest/")
    {
        ID = id;

        this.dailyTableKey = dailyTableKey;
        this.allTableKey = allTableKey;
        this.saveKey = saveKey;
        this.resetkey = resetkey;

        this.currencyId = currencyId;
        this.missionFactory = missionFactory;
        RedDotPath = redDotPath;
        saveData = SaveDataManager.Instance.Get<SaveData>(saveKey + id);

        Init(id);

        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, resetkey, ResetDailyQuest);
    }

    public void Init(int id)
    {
        ID = id;
        var dailyData = TableManager.Get<SMEventQuestData>(dailyTableKey);

        for(int i = 0; i < dailyData.Count; i++)
        {
            var data = dailyData[i];
            MissionData missionData = new MissionData
            {
                id = data.id,
                type = data.type,
                var = data.var,
                objective = data.objective,
                rewards = new List<ItemArgs> { new ItemArgs(data.reward_id, data.reward_amount) }
            };

            if (data.reward_id2 > 0 && data.reward_amount2 > 0)
            {
                missionData.rewards.Add(new ItemArgs(data.reward_id2, data.reward_amount2));
            }

            Mission.SaveData targetSaveData = null;

            if(saveData.missionSaves.ContainsKey(missionData.id))
            {
                targetSaveData = saveData.missionSaves[missionData.id];
            }
            else
            {
                targetSaveData = new Mission.SaveData();
                saveData.missionSaves.Add(missionData.id, targetSaveData);
            }

            var mission = missionFactory.Create(missionData, targetSaveData);
            if (mission != null)
            {
                dailyMissions.Add(mission);
            }
            RegistSubscriptions(mission, UpdateDailyRedDots);
        }

        var eventData = TableManager.Get<SMEventQuestData>(allTableKey);
        for (int i = 0; i < eventData.Count; i++)
        {
            var data = eventData[i];
            MissionData missionData = new MissionData
            {
                id = data.id,
                type = data.type,
                var = data.var,
                objective = data.objective,
                rewards = new List<ItemArgs> { new ItemArgs(data.reward_id, data.reward_amount) }
            };
            Mission.SaveData targetSaveData = null;
            if (data.reward_id2 > 0 && data.reward_amount2 > 0)
            {
                missionData.rewards.Add(new ItemArgs(data.reward_id2, data.reward_amount2));
            }


            if(saveData.missionSaves.ContainsKey(missionData.id))
            {
                targetSaveData = saveData.missionSaves[missionData.id];
            }
            else
            {
                targetSaveData = new Mission.SaveData();
                saveData.missionSaves.Add(missionData.id, targetSaveData);
            }
            var mission = missionFactory.Create(missionData, targetSaveData);
            if (mission != null)
            {
                eventMissions.Add(mission);
            }

            RegistSubscriptions(mission, UpdateMissionRedDots);
        }
    
    
        UpdateDailyRedDots();
        UpdateMissionRedDots();
    }

    public void ResetDailyQuest()
    {
        foreach(var mission in dailyMissions)
        {
            if(saveData.missionSaves.ContainsKey(mission.Id))
            {
                saveData.missionSaves[mission.Id].progress.Value = 0;
                saveData.missionSaves[mission.Id].isRewardsClaimed = false;
            }
        }

        saveData.isClaimedBonusReward = false;
    }

    public void RegistSubscriptions(Mission mission, System.Action action)
    {
        _disposables.Add(mission.OnMissionComplete.Subscribe(m =>
        {
            action?.Invoke();
        }));

        _disposables.Add(mission.Progress.Subscribe(progress =>
        {
            action?.Invoke();
        }));
    }

    public void UpdateDailyRedDots()
    {
        UpdateRedDots(dailyMissions, RedDotPath + "Daily/");
    }
    public void UpdateMissionRedDots()
    {
        UpdateRedDots(eventMissions, RedDotPath + "Mission/");
    }
    
    private void UpdateRedDots(List<Mission> targetMission, string redDotPath)
    {
        foreach (var mission in targetMission)
        {
            string missionRedDotPath = $"{redDotPath}{mission.Id}";
            if (mission.IsRewardsClaimable)
            {
                RedDotController.ActiveRedDot(missionRedDotPath);
            }
            else
            {
                RedDotController.DisableRedDot(missionRedDotPath);
            }
        }
    }

    public bool IsCanClaimBonusReward()
    {
        if(GetClearDailyMissionCount() >= 5)
        {
            return !saveData.isClaimedBonusReward;;
        }
        else
        {
            return false;
        }
    }

    public int GetClearDailyMissionCount()
    {
        int count = 0;
        foreach(var mission in dailyMissions)
        {
            if (mission.IsRewardsClaimed)
            {
                count++;
            }
        }
        return count;
    }
    
    public List<ItemArgs> GetDailyRewardItem()
    {
        return new List<ItemArgs> { new ItemArgs(115, 5), new ItemArgs( 151, 2)};
    }


    public List<ItemArgs> ClaimDailyBonusReward()
    {
        if(!IsCanClaimBonusReward())
        {
            return null;
        }

        saveData.isClaimedBonusReward = true;
        List<ItemArgs> reward = GetDailyRewardItem();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        itemsDB.AddItem(reward);
        return reward;
    }
}
