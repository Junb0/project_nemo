
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using BackEnd;

[DatabaseDependency(typeof(PvpTierDatabase))]
public class NewPvpDB : WritableDatabase
{
    [System.Serializable]
    public class SaveData
    {
        public string recentUuid;
        public string recentNickname;
        public int recentRating;
        public int recentDeckPower;

        public List<(string, int)> findEnemyUserList;


        public int highTier;
        public Dictionary<int, bool> getTierRewards;
        public SaveData()
        {
            recentUuid = "";
            recentRating = 0;
            recentNickname = "";
            recentDeckPower = 0;
            highTier = 0;
            getTierRewards = new Dictionary<int, bool>();
            findEnemyUserList = new List<(string, int)>();
        }
    }


    public PVPCoinShopSystem pvpCoinShopSystem;
    private SaveData saveData = new SaveData();

    public Subject<string> OnUUIDChanged = new Subject<string>();

    private string RewardRedDotPath = "PvpTierReward";
    public NewPvpDB()
    {
        pvpCoinShopSystem = new PVPCoinShopSystem(1, 1001);
        saveData = SaveDataManager.Instance.Get<SaveData>("NewPvpDB");
        RestoreRedDot();
    }
    public string GetUUID()
    {
        const string suffix = "SAVE";
        string uuid = saveData.recentUuid;
        if (uuid.EndsWith(suffix))
        {
            return uuid.Substring(0, uuid.Length - suffix.Length);
        }
        return uuid;
    }
    public List<(string, int)> GetFindEnemyUserList()
    {
        const string suffix = "SAVE";
        List<(string, int)> temp = new List<(string, int)>();
        for (int i = 0; i < saveData.findEnemyUserList.Count; i++)
        {
            var item = saveData.findEnemyUserList[i];
            if (item.Item1.EndsWith(suffix))
            {
                temp.Add((item.Item1.Substring(0, item.Item1.Length - suffix.Length), item.Item2));
            }
            else
            {
                temp.Add(item);
            }
        }
        return temp;
    }
    public string GetNickname()
    {
        return saveData.recentNickname;
    }
    public int GetRating()
    {
        return saveData.recentRating;
    }

    public int GetHighTier()
    {
        return saveData.highTier;
    }
    public int GetDeckPower()
    {
        return saveData.recentDeckPower;
    }

    public void SetFindEnemyUserList(List<(string, int)> list)
    {
        const string suffix = "SAVE";
        for (int i = 0; i < list.Count; i++)
        {
            list[i] = (list[i].Item1 + suffix, list[i].Item2);
        }
        saveData.findEnemyUserList = list;
        SaveDataManager.Instance.SaveImmediately();
    }
    public void ResetFindEnemyUserList()
    {
        saveData.findEnemyUserList.Clear();
        SaveDataManager.Instance.Save();
    }

    public void CheckHighTier(int tier)
    {
        if (tier > saveData.highTier)
        {
            saveData.highTier += 1;
            SaveDataManager.Instance.Save();
        }
    }
    public bool IsGetTierReward(int tier)
    {
        return saveData.getTierRewards.ContainsKey(tier);
    }
    public void SetGetTierReward(int tier)
    {
        if (!saveData.getTierRewards.ContainsKey(tier))
        {
            saveData.getTierRewards.Add(tier, true);
            SaveDataManager.Instance.Save();
        }

        RestoreRedDot();
    }
    public bool PvpTime()
    {
        System.DateTime now = BackEndManager.Instance.GetCurrentServerTime();
        if (now.Day == 1 && now.Hour <= 6)
        {
            return false;
        }
        return true;
    }
    public void SetUser(string uuid, int rating, string nickname, int deckPower)
    {
        saveData.recentUuid = uuid + "SAVE";
        saveData.recentRating = rating;
        saveData.recentNickname = nickname;
        saveData.recentDeckPower = deckPower;

        OnUUIDChanged.OnNext(uuid);
        SaveDataManager.Instance.Save();
        RestoreRedDot();
    }

    public void Reset()
    {
        saveData.recentUuid = "";
        saveData.recentNickname = "";
        saveData.recentRating = 0;
        saveData.recentDeckPower = 0;

        OnUUIDChanged.OnNext(saveData.recentUuid);
        SaveDataManager.Instance.SaveImmediately();
        RestoreRedDot();
    }

    public void RewardReset()
    {
        saveData.highTier = 0;
        saveData.getTierRewards.Clear();
        SaveDataManager.Instance.Save();
        
        RestoreRedDot();
    }

    public override void Load()
    {

    }

    public override void Save()
    {
        
    }

    public void RestoreRedDot()
    {
        PvpTierDatabase pvpTierDatabase = DatabaseCenter.Get<PvpTierDatabase>();
        foreach (var tierData in pvpTierDatabase.pvpTierDataDic.Values)
        {
            if (GetHighTier() >= tierData.id && !IsGetTierReward(tierData.id))
            {
                RedDotController.ActiveRedDot(RewardRedDotPath);
                return;
            }
        }

        RedDotController.DisableRedDot(RewardRedDotPath);
    }
}
