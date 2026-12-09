using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UniRx;
using System;
public class AnotherWorldBonusStatSystem : IDisposable
{
    [System.Serializable]
    public class StatData
    {
        [CSVColumn] public int level;
        [CSVColumn] public int req_piece;
    }

    public class SaveData
    {
        public int level = 0;
    }

    private Dictionary<int, StatData> statDataDict = new Dictionary<int, StatData>();
    private SaveData saveData;

    public static int LEVELUP_COST_ID = 125;
    public Subject<int> onLevelUp = new Subject<int>();

    private System.IDisposable levelUpRedDotCheck;

    public AnotherWorldBonusStatSystem(int saveVersion)
    {
        List<StatData> statDataList = TableManager.Get<StatData>("Table/another_world_bonus_stat");
        foreach (var statData in statDataList)
        {
            statDataDict.Add(statData.level, statData);
        }
        saveData = SaveDataManager.Instance.Get<SaveData>("aw_bonus_stat" + saveVersion);

        CheckLevelUpRedDot();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        levelUpRedDotCheck = itemsDB.OnChangedItemValue.Where(item => item == LEVELUP_COST_ID).Subscribe(_ => CheckLevelUpRedDot());
    }

    public void Dispose()
    {
        levelUpRedDotCheck?.Dispose();
    }

    public NemoInfoDatabase.NemoStatData GetAddStats()
    {
        NemoInfoDatabase.NemoStatData totalStats = new NemoInfoDatabase.NemoStatData();
        totalStats.hp = saveData.level * 5;
        totalStats.damage = saveData.level * 5;
        return totalStats;
    }

    public NemoInfoDatabase.NemoStatData GetNextAddStats()
    {
        NemoInfoDatabase.NemoStatData nextStats = new NemoInfoDatabase.NemoStatData();
        if (saveData.level < MaxLevel())
        {
            nextStats.hp = (saveData.level + 1) * 5;
            nextStats.damage = (saveData.level + 1) * 5;
        }
        else
        {
            nextStats.hp = saveData.level * 5;
            nextStats.damage = saveData.level * 5;
        }
        return nextStats;
    }

    public int MaxLevel()
    {
        return 100;
    }

    public int GetNowLevel()
    {
        return saveData.level;
    }

    public int GetCost()
    {
        if (statDataDict.ContainsKey(saveData.level))
        {
            return statDataDict[saveData.level].req_piece;
        }
        return int.MaxValue;
    }

    public void CheckLevelUpRedDot()
    {
        if (CanLevelUp())
        {
            RedDotController.ActiveRedDot(AnotherWorldEventSystem.REDDOT_BASE + "BonusStat");
        }
        else
        {
            RedDotController.DisableRedDot(AnotherWorldEventSystem.REDDOT_BASE + "BonusStat");
        }
    }

    public bool CanLevelUp()
    {
        if (saveData.level >= MaxLevel())
            return false;

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger pieces = itemsDB.GetItem(LEVELUP_COST_ID).value;

        int cost = GetCost();
        if (pieces >= cost)
            return true;

        return false;
    }

    public void LevelUp()
    {
        if (!CanLevelUp())
            return;

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(LEVELUP_COST_ID, -GetCost());

        saveData.level += 1;
        onLevelUp.OnNext(saveData.level);
        CheckLevelUpRedDot();
    }
}
