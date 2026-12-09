using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UniRx;

public class ChiristmasSystem
{
    [System.Serializable]
    public class SaveData
    {
        public int day = 1;
        public List<int> claimedRewards = new List<int>();
        public List<int> appearedBoxes = new List<int>();
    }

    [System.Serializable]
    public class ChiristmasElement
    {
        //id,day,name,reward_id,reward_amount,message
        [CSVColumn] public int id;
        [CSVColumn] public string name;
        [CSVColumn] public int reward_id;
        [CSVColumn] public int reward_amount;
        [CSVColumn] public string message;
    }

    private Dictionary<int, ChiristmasElement> chiristmasElements = new Dictionary<int, ChiristmasElement>();
    private SaveData saveData;

    public static readonly int RANDOM_BOX_COUNT = 6;
    public Subject<int> onDayChanged = new Subject<int>();
    public Subject<int> onRewardClaimed = new Subject<int>();

    public static string REDDOT_KEY = "Christ/";

    public ChiristmasSystem(PeriodicResetHandler periodicResetHandler)
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("ChristmasEvent");
    
        var data = TableManager.Get<ChiristmasElement>("Table/christmas_event");
        foreach(var element in data)
        {
            chiristmasElements.Add(element.id, element);
        }

        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "ChristmasEvent", () =>
        {
            AddDay();
        });
    
        if(saveData.appearedBoxes == null || saveData.appearedBoxes.Count == 0)
        {
            saveData.appearedBoxes = GetRandomPick();
        }

        RestoreRedDot();
    }

    public int GetRewardedCount()
    {
        return saveData.claimedRewards.Count;
    }

    public int TotalRewardCount()
    {
        return chiristmasElements.Count;
    }

    public void RestoreRedDot()
    {
        int[] allKeys = chiristmasElements.Keys.ToArray();
        foreach(var key in allKeys)
        {
            if(saveData.appearedBoxes.Contains(key) && !saveData.claimedRewards.Contains(key))
            {
                RedDotController.ActiveRedDot(REDDOT_KEY + key.ToString());
            }
            else
            {
                RedDotController.DisableRedDot(REDDOT_KEY + key.ToString());
            }
        }
    }

    public void AddDay()
    {
        saveData.day += 1;

        saveData.appearedBoxes.Clear();
        saveData.appearedBoxes = GetRandomPick();

        onDayChanged.OnNext(saveData.day);
        RestoreRedDot();
    }

    public List<ChiristmasElement> GetTodayElements()
    {
        List<ChiristmasElement> todayElements = new List<ChiristmasElement>();
        foreach(var id in saveData.appearedBoxes)
        {
            if(chiristmasElements.ContainsKey(id))
            {
                todayElements.Add(chiristmasElements[id]);
            }
        }
        return todayElements;
    }

    public bool IsClaimed(int id)
    {
        return saveData.claimedRewards.Contains(id);
    }

    public ItemArgs ClaimReward(int id)
    {
        ChiristmasElement element;
        chiristmasElements.TryGetValue(id, out element);
        if(element != null && !IsClaimed(id))
        {
            saveData.claimedRewards.Add(id);

            ItemsDB itemDB = DatabaseCenter.Get<ItemsDB>();
            ItemArgs reward = new ItemArgs(element.reward_id, element.reward_amount);

            itemDB.AddItem(new List<ItemArgs>() { reward });
            onRewardClaimed.OnNext(id);
            RestoreRedDot();

            return reward;
        }
        return null;
    }

    public List<int> GetRandomPick()
    {
        List<int> opendedBoxes = saveData.claimedRewards;

        List<int> availableBoxes = new List<int>();
        List<int> pickList = new List<int>();
        int[] keys = chiristmasElements.Keys.ToArray();

        for(int i = 0; i < keys.Length; i++)
        {
            if(!opendedBoxes.Contains(keys[i]))
            {
                availableBoxes.Add(keys[i]);
            }
        }
        
        for(int i = 0; i < RANDOM_BOX_COUNT; i++)
        {
            if(availableBoxes.Count == 0)
            {
                break;
            }

            int randomIndex = Random.Range(0, availableBoxes.Count);
            int randomBox = availableBoxes[randomIndex];
            pickList.Add(randomBox);
            availableBoxes.RemoveAt(randomIndex);

            if(availableBoxes.Count == 0)
            {
                break;
            }
        }

        return pickList;
    }
}
