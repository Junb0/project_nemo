using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using BackEnd;

public class NemoLandAttendanceSystem
{
    [System.Serializable]
    public class NemoLandAttData
    {
        public int day = 0;
        public int lastRewardDay = 0;
    }

    [System.Serializable]
    public class NemoLandReward
    {
        [CSVColumn] public int day;
        [CSVColumn] public int reward_id;
        [CSVColumn] public int reward_amount;
        [CSVColumn] public int reward_2_id = 0;
        [CSVColumn] public int reward_2_amount;
    }

    private NemoLandAttData saveData;
    private Dictionary<int, NemoLandReward> rewards = new Dictionary<int, NemoLandReward>();
    public NemoLandAttData SaveData
    {
        get { return saveData; }
    }
    public Dictionary<int, NemoLandReward> Rewards
    {
        get { return rewards; }
    }

    public NemoLandAttendanceSystem()
    {
        saveData = SaveDataManager.Instance.Get<NemoLandAttData>("NLAtt");
        List<NemoLandReward> rewardList = TableManager.Get<NemoLandReward>("Table/nemo_land_attendance");
        foreach (var reward in rewardList)
        {
            rewards.Add(reward.day, reward);
        }
        RestoreRedDot();
    }

    public void SetPeriodicResetHandler(PeriodicResetHandler handler)
    {
        handler.AddResetCallback(ResetPeriod.Daily, "NLAtt", AddDay);

        Debug.Log("NOW DAY: " + saveData.day);
    }

    public void AddDay()
    {
        saveData.day++;
        
        RestoreRedDot();
    }

    public List<ItemArgs> ClaimReward()
    {
        List<ItemArgs> claimedItems = new List<ItemArgs>();

        int start = saveData.lastRewardDay;
        List<int> gettedDays = new List<int>();
        for(int i = start; i <= saveData.day; ++i)
        {
            if(rewards.ContainsKey(i) == false)
            {
                continue;
            }
            if(IsClaimable(i))
            {
                var reward = rewards[i];
                claimedItems.Add(new ItemArgs(reward.reward_id, reward.reward_amount));

                if(reward.reward_2_id != 0)
                {
                    claimedItems.Add(new ItemArgs(reward.reward_2_id, reward.reward_2_amount));
                }
                gettedDays.Add(i);
            }
        }
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(claimedItems);
        saveData.lastRewardDay = saveData.day;
        RestoreRedDot();

        SetLog(gettedDays);

        return claimedItems;
    }

    public void SetLog(List<int> claimedDays)
    {
        Param param = new Param();
        foreach(var day in claimedDays)
        {
            param.Add("day_" + day.ToString(), true);
        }

        Backend.GameLog.InsertLogV2("NLAtt", param);
    }

    public bool IsClaimable(int day)
    {
        if(saveData.day >= day)
        {
            if(!IsClaimed(day))
            {
                return true;
            }
        }

        return false;
    }

    public bool IsClaimed(int day)
    {
        return saveData.lastRewardDay >= day;
    }

    public void RestoreRedDot()
    {
        
        int[] days = rewards.Keys.ToArray();

        for(int i = 0; i < days.Length; ++i)
        {
            if (IsClaimable(days[i]))
            {
                RedDotController.ActiveRedDot("NemoLand/Attendance/" + days[i]);
            }
            else
            {
                RedDotController.DisableRedDot("NemoLand/Attendance/" + days[i]);
            }
        }
    }
}
