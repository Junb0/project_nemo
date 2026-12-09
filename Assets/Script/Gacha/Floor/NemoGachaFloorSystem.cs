using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CodeStage.AntiCheat.ObscuredTypes;
using UniRx;

public class NemoGachaFloorSystem
{
    public class SaveData
    {
        public ObscuredInt gachaCount;
    }

    private SaveData saveData;
    private SaveData star4SaveData;
    public static ObscuredInt REWARD_GACHA_COUNT = 150;
    public static ObscuredInt REWARD_4STAR_GACHA_COUNT = 100;
    public static ObscuredInt REWARD_ID = 26;

    public static ObscuredInt GetRewardGachaCount(int star)
    {
        if(star == 4)
        {
            return REWARD_4STAR_GACHA_COUNT;
        }
        return REWARD_GACHA_COUNT;
    }

    public Subject<Unit> OnGachaCountChanged = new Subject<Unit>();

    public NemoGachaFloorSystem()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("NemoFloor");
        star4SaveData = SaveDataManager.Instance.Get<SaveData>("NemoStar4Floor");
    }

    private SaveData GetSaveData(int star)
    {
        if(star == 4)
        {
            return star4SaveData;
        }
        return saveData;
    }

    public void AddGachaCount(int count, int star)
    {
        GetSaveData(star).gachaCount += count;
        OnGachaCountChanged.OnNext(Unit.Default);
    }

    public List<ItemArgs> GetGachaReward(int star)
    {
        List<ItemArgs> items = new List<ItemArgs>();
        int rewardCount = GetSaveData(star).gachaCount / GetRewardGachaCount(star);
        if (rewardCount <= 0)
        {
            return items;
        }
    
        GetSaveData(star).gachaCount -= GetRewardGachaCount(star) * rewardCount;

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        items.Add(new ItemArgs(REWARD_ID, rewardCount));
        itemsDB.AddItem(items);
        OnGachaCountChanged.OnNext(Unit.Default);

        return items;
    }

    public ItemArgs Get4StarSelectReward(int star)
    {
        List<ItemArgs> items = new List<ItemArgs>();
        int rewardCount = GetSaveData(star).gachaCount / GetRewardGachaCount(star);
        if (rewardCount <= 0)
        {
            return null;
        }
        ItemArgs itemArgs = new ItemArgs(REWARD_ID, rewardCount);
        OnGachaCountChanged.OnNext(Unit.Default);

        return itemArgs;
    }

    public void Discount4StarSelectReward(int star, int count)
    {
        GetSaveData(star).gachaCount -= GetRewardGachaCount(star) * count;
        OnGachaCountChanged.OnNext(Unit.Default);
    }

    public void SetZeroGachaCount(int star)
    {
        GetSaveData(star).gachaCount = 0;
        OnGachaCountChanged.OnNext(Unit.Default);
    }

    public int GetNowGachaReward(int star)
    {
        return GetSaveData(star).gachaCount / GetRewardGachaCount(star);
    }

    public int GetGachaCount(int star)
    {
        return GetSaveData(star).gachaCount;
    }
}
