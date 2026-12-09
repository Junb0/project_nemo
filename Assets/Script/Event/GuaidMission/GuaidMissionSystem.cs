using UnityEngine;
using System.Numerics;
using System.Collections.Generic;
using UniRx;
using System;

[System.Serializable]
public class GuaidMissionElement
{
    [CSVColumn] public int id;
    [CSVColumn] public int day;
    [CSVColumn] public MissionType missionType;
    [CSVColumn] public int var;
    [CSVColumn] public int objective;
    [CSVColumn] public int item_id;
    [CSVColumn] public BigInteger item_count;
    [CSVColumn] public int premium_item_id;
    [CSVColumn] public BigInteger premium_item_count;
}

[System.Serializable]
public class GuaidDayReward
{
    [CSVColumn] public int day;
    [CSVColumn] public int item_id;
    [CSVColumn] public BigInteger item_amount;
}

public class GuaidMissionSystem
{
    [System.Serializable]
    public class SaveData
    {
        public Dictionary<int, Mission.SaveData> missions = new Dictionary<int, Mission.SaveData>();
        public bool isActivePriemium = false;
        public System.DateTime startDate = System.DateTime.MinValue;

        public List<int> claimedDayClearRewards = new List<int>();
        public bool isRewardedTotal = false;
    }
    //day, element
    private Dictionary<int, List<GuaidMissionElement>> firstMissionElements = new Dictionary<int, List<GuaidMissionElement>>();
    private Dictionary<int, List<Mission>> missions = new Dictionary<int, List<Mission>>();
    private Dictionary<int, GuaidDayReward> dayRewards = new Dictionary<int, GuaidDayReward>();
    private SaveData saveData;

    public Subject<Unit> OnClaimAll { get; } = new Subject<Unit>();
    public Subject<Unit> OnBuyPremium { get; } = new Subject<Unit>();

    public static int MAX_DAY = 14;

    public static string RED_DOT_KEY = "GuaidMission/";

    public GuaidMissionSystem(MissionFactory missionFactory)
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("GuaidMission");
        var data = TableManager.Get<GuaidMissionElement>("Table/guaid_mission");

        if(saveData.startDate == System.DateTime.MinValue)
        {
            saveData.startDate = Clock.Now;
        }

        foreach (var element in data)
        {
            if (!firstMissionElements.ContainsKey(element.day))
            {
                firstMissionElements[element.day] = new List<GuaidMissionElement>();
            }
            firstMissionElements[element.day].Add(element);

            MissionData missionData = new MissionData
            {
                id = element.id,
                type = element.missionType,
                var = element.var,
                objective = element.objective,
                rewards = new List<ItemArgs>(new ItemArgs[] {
                    new ItemArgs(element.item_id, element.item_count)
                })
            };

            Mission.SaveData targetMissionData = null;
            if (saveData.missions.ContainsKey(element.id))
            {
                targetMissionData = saveData.missions[element.id];
            }
            else
            {
                targetMissionData = new Mission.SaveData();
                saveData.missions.Add(element.id, targetMissionData);
            }

            Mission mission = missionFactory.Create(missionData, targetMissionData);
            if(!missions.ContainsKey(element.day))
            {
                missions[element.day] = new List<Mission>();
            }
            missions[element.day].Add(mission);

            if(IsUnlockDay(element.day))
            {
                mission.LinkRedDot(RED_DOT_KEY + $"Day{element.day}/Mission{element.id}");
            }
        }

        var dayRewardData = TableManager.Get<GuaidDayReward>("Table/guaid_mission_day_reward");
        foreach(var dayReward in dayRewardData)
        {
            dayRewards.Add(dayReward.day, dayReward);
        }
    }

    public Mission GetMission(int day, int id)
    {
        if (missions.ContainsKey(day))
        {
            foreach (var mission in missions[day])
            {
                if (mission.Id == id)
                {
                    return mission;
                }
            }
        }
        return null;
    }

    public int[] GetGuaidMissionIDs()
    {
        int[] ids = new int[firstMissionElements.Count];
        firstMissionElements.Keys.CopyTo(ids, 0);
        return ids;
    }

    public bool IsCanClaimPremium()
    {
        return saveData.isActivePriemium;
    }

    public bool IsActivePriemium()
    {
        return saveData.isActivePriemium;
    }

    public bool ActivatePremium()
    {
        if (saveData.isActivePriemium)
            return false;

        saveData.isActivePriemium = true;
        SaveDataManager.Instance.SaveImmediately();
        OnBuyPremium.OnNext(Unit.Default);
        return true;
    }

    public bool IsCanAnyRewards()
    {
        foreach (var kvp in missions)
        {
            int id = kvp.Key;

        }

        return false;
    }

    public int GetNowDay()
    {
        System.TimeSpan timeSpan = Clock.Now.Date - saveData.startDate.Date;
        Debug.Log("NOWALL" + Clock.Now);
        Debug.Log("NOW DATE: " + Clock.Now.Date + " START DATE: " + saveData.startDate.Date + " DIFF DAYS: " + timeSpan.Days);
        return timeSpan.Days + 1;
    }

    public GuaidMissionElement[] GetDayMissions(int day)
    {
        if (firstMissionElements.ContainsKey(day))
        {
            return firstMissionElements[day].ToArray();
        }
        return new GuaidMissionElement[0];
    }

    public int GetDayMissionCount(int day)
    {
        if (missions.ContainsKey(day))
        {
            return missions[day].Count;
        }
        return 0;
    }

    public int GetCompletedDayMissionCount(int day)
    {
        int count = 0;
        if (missions.ContainsKey(day))
        {
            List<Mission> missions = this.missions[day];
            foreach (var mission in missions)
            {
                if (mission.IsRewardsClaimed)
                {
                    count++;
                }
            }
        }
        return count;
    }

    public bool IsAllClearDayMissions(int day)
    {
        if (missions.ContainsKey(day))
        {
            List<Mission> missions = this.missions[day];
            foreach (var mission in missions)
            {
                if (!mission.IsRewardsClaimed)
                {
                    return false;
                }
            }
            return true;
        }
        return false;
    }

    public ItemArgs GetDayAllClearReward(int day)
    {
        if (dayRewards.ContainsKey(day))
        {
            GuaidDayReward dayReward = dayRewards[day];
            return new ItemArgs(dayReward.item_id, dayReward.item_amount);
        }
        return null;
    }

    public bool IsCanClaimDayReward(int day)
    {
        if (saveData.claimedDayClearRewards.Contains(day))
        {
            return false;
        }

        if (!IsAllClearDayMissions(day))
        {
            return false;
        }

        return true;
    }

    public ItemArgs ClaimDayAllClearReward(int day)
    {
        if (saveData.claimedDayClearRewards.Contains(day))
        {
            return null;
        }

        if (!IsAllClearDayMissions(day))
        {
            return null;
        }

        ItemArgs reward = GetDayAllClearReward(day);
        if (reward != null)
        {
            ItemsDB itemDB = DatabaseCenter.Get<ItemsDB>();
            itemDB.AddItem(new List<ItemArgs>() { reward });

            saveData.claimedDayClearRewards.Add(day);
            SaveDataManager.Instance.SaveImmediately();
            return reward;
        }
        return null;
    }

    public bool IsUnlockDay(int day)
    {
        int nowDay = GetNowDay();
        return day <= nowDay;
    }

    public int GetRewardedDayCount()
    {
        return saveData.claimedDayClearRewards.Count;
    }

    public ItemArgs GetTotalClearItem()
    {
        return new ItemArgs(1040, 1);
    }

    public bool IsCanReciveTotalReward()
    {
        if (saveData.isRewardedTotal)
        {
            return false;
        }

        int totalDayCount = 14;
        int rewardedDayCount = GetRewardedDayCount();
        return rewardedDayCount >= totalDayCount;
    }

    public ItemArgs OnReciveTotalReward()
    {
        if (saveData.isRewardedTotal)
        {
            return null;
        }

        if(IsCanReciveTotalReward())
        {
            ItemArgs reward = GetTotalClearItem();
            saveData.isRewardedTotal = true;

            ItemsDB itemDB = DatabaseCenter.Get<ItemsDB>();
            itemDB.AddItem(new List<ItemArgs>() { reward });

            SaveDataManager.Instance.SaveImmediately();
            return reward;
        }
        
        return null;
    }
}
