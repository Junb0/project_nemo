using UnityEngine;
using System.Collections.Generic;
using BackEnd;

public class OneYearCakeAttendanceSystem
{
    [System.Serializable]
    public class SaveData
    {
        public int day;
        public List<int> claimedDays = new List<int>();
    }

    /*
    1주년 출석
        1 - 다이아 12 5000
        2 - 강화석 30 500 
        3 - 네모 티켓 4 20
        4 - 보물 티켓 19 20
        5 - 주사위 30
        6 - 장비 티켓 18 20
        7 - 혼돈의 수정 34 800
        8 - 다이아 12 5000
        9 - 강화석 30 500 
        10 - 네모 티켓 4 20
        11 - 보물 티켓 19 20
        12 - 주사위 30
        13 - 장비 티켓 18 20
        14 - 혼돈의 수정 34 800
        15 - 다이아 12 5000
    */

    public Dictionary<int, ItemArgs> attendanceRewardList 
        = new Dictionary<int, ItemArgs>(){ 
                {1, new ItemArgs(12, 5000)},
                {2, new ItemArgs(30, 500)},
                {3, new ItemArgs(4, 20)},
                {4, new ItemArgs(19, 20)},
                {5, new ItemArgs(155, 30)},
                {6, new ItemArgs(18, 20)},
                {7, new ItemArgs(34, 800)},
                {8, new ItemArgs(12, 5000)},
                {9, new ItemArgs(30, 500)},
                {10, new ItemArgs(4, 20)},
                {11, new ItemArgs(19, 20)},
                {12, new ItemArgs(155, 30)},
                {13, new ItemArgs(18, 20)},
                {14, new ItemArgs(34, 800)},
                {15, new ItemArgs(12, 5000)}};

    private SaveData saveData;

    private string REDDOT_PATH = "Dongsan/Cake";

    public OneYearCakeAttendanceSystem(PeriodicResetHandler periodicResetHandler)
    {
        saveData = SaveDataManager.Instance.Get<SaveData>($"OneCakeAtt");

        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "OneCakeAtt", AddDay);
        RestoreRedDot();
    }

    private void AddDay()
    {
        saveData.day++;

        RestoreRedDot();
    }

    public ItemArgs GetRewardForDay(int day)
    {
        if(attendanceRewardList.TryGetValue(day, out ItemArgs reward))
        {
            return reward;
        }
        return null; // No reward for this day
    }

    public bool CanClaimReward(int day)
    {
        if(saveData.day < day)
        {
            return false; // Day not reached yet
        }

        if(saveData.claimedDays.Contains(day))
        {
            return false; // Reward already claimed
        }

        return attendanceRewardList.ContainsKey(day); // Check if there's a reward for this day
    }

    public ItemArgs ClaimReward(int day)
    {
        if(saveData.day < day)
        {
            return null; // Day not reached yet
        }

        if(saveData.claimedDays.Contains(day))
        {
            return null; // Reward already claimed
        }

        if(attendanceRewardList.TryGetValue(day, out ItemArgs reward))
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            saveData.claimedDays.Add(day);
            RestoreRedDot();

            itemsDB.AddItem(reward.id, reward.value);
            
            Param param = new Param();
            param.Add("day", day);
            param.Add("rewardId", reward.id);
            param.Add("rewardValue", reward.value.ToString());
            Backend.GameLog.InsertLogV2("DongsanAtt", param);


            return reward;
        }

        return null; // No reward for this day
    }

    public bool IsRewardClaimed(int day)
    {
        return saveData.claimedDays.Contains(day);
    }

    public void RestoreRedDot()
    {
        bool isRedDotActive = IsRedDotActive();

        if(isRedDotActive)
        {
            RedDotController.ActiveRedDot(REDDOT_PATH);
        }
        else
        {
            RedDotController.DisableRedDot(REDDOT_PATH);
        }
    }

    public bool IsRedDotActive()
    {
        for(int day = 1; day <= attendanceRewardList.Count; day++)
        {
            if(CanClaimReward(day))
            {
                return true;
            }
        }
        return false;
    }
}