using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UniRx;
using UnityEngine;

[DatabaseDependency(typeof(TreasureInfoDatabase), typeof(ItemsDB), typeof(OutGameValueDatabase))]
public class TreasureDB : Database
{
    [System.Serializable]
    public class SaveData
    {
        public Dictionary<int, TreasureData> treasureDictionary = new Dictionary<int, TreasureData>();
        public bool isGivedTicket = false;
    }

    [System.Serializable]
    public class TreasureData
    {
        public int id;
        public int level;
    }

    public SaveData saveData;
    public Subject<int> OnTreasureUpdated = new Subject<int>();

    public static string REDDOT_KEY = "NemoTower/Treasure/LevelUp/";

    public TreasureDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("TreasureDB");

        TreasureInfoDatabase treasureInfoDB = DatabaseCenter.Get<TreasureInfoDatabase>();
        var allTreasureInfo = treasureInfoDB.GetAllTreasureInfo();
        foreach (var info in allTreasureInfo)
        {
            if (!saveData.treasureDictionary.ContainsKey(info.id))
            {
                saveData.treasureDictionary[info.id] = new TreasureData() { id = info.id, level = 0 };
            }
        }

        ApplyAll();

        RestoreRedDot();

        if(!saveData.isGivedTicket)
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            itemsDB.AddItem(19, 1); // 보물 뽑기권 1개 지급
            saveData.isGivedTicket = true;
        }
    }

    public TreasureData GetTreasureData(int id)
    {
        if (saveData.treasureDictionary.ContainsKey(id))
        {
            return saveData.treasureDictionary[id];
        }
        else
        {
            return new TreasureData() { id = id, level = 0 };
        }
    }

    public void AddTreasure(int id, int piece)
    {
        // if (saveData.treasureDictionary.ContainsKey(id))
        // {
        //     saveData.treasureDictionary[id].piece += piece;
        // }
        // else
        // {
        //     saveData.treasureDictionary[id] = new TreasureData() { id = id, level = 0, piece = piece };
        // }
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(id, piece);
        OnTreasureUpdated.OnNext(id);

        RestoreRedDot();
    }

    public int GetLevel(int id)
    {
        if (saveData.treasureDictionary.ContainsKey(id))
        {
            return saveData.treasureDictionary[id].level;
        }
        else
        {
            return 0;
        }
    }

    public void ApplyAll()
    {
        foreach (var kvp in saveData.treasureDictionary)
        {
            ApplyAbility(kvp.Key);
        }
    }

    public void ApplyAbility(int id)
    {
        if(GetLevel(id) <= 0)
        {
            return;
        }

        TreasureInfoDatabase treasureInfoDB = DatabaseCenter.Get<TreasureInfoDatabase>();
        OutGameValueDatabase outGameValueDB = DatabaseCenter.Get<OutGameValueDatabase>();

        TreasureInfo info = treasureInfoDB.GetTreasureInfo(id);

        outGameValueDB.AddValue(info.key_world, info.GetHashCode(), new OutGameValueDatabase.OutGameValueData()
        {
            value1 = GetValue(id),
            value2 = 0,
            value3 = 0
        });

        Debug.Log("보물 적용: " + info.key_world + " , 값: " + GetValue(id));

    }

    public float GetValue(int id)
    {
        if (GetLevel(id) <= 0)
        {
            return 0;
        }

        TreasureInfoDatabase treasureInfoDB = DatabaseCenter.Get<TreasureInfoDatabase>();
        TreasureInfo info = treasureInfoDB.GetTreasureInfo(id);
        int[] doubleLevels = info.GetDoubleLevelArray();
        float addLevel = 0;
        for(int i = 0; i < doubleLevels.Length; i++)
        {
            if(GetLevel(id) >= doubleLevels[i] && doubleLevels[i] > 0)
            {
                addLevel += 1;
            }
        }

        return info.value_default + info.value_per_level * (GetLevel(id) - 1 + addLevel);
    }
    
    public float GetValue(int id, int level)
    {
        if (level <= 0)
        {
            return 0;
        }

        TreasureInfoDatabase treasureInfoDB = DatabaseCenter.Get<TreasureInfoDatabase>();
        TreasureInfo info = treasureInfoDB.GetTreasureInfo(id);

        int[] doubleLevels = info.GetDoubleLevelArray();
        float addLevel = 0;
        for(int i = 0; i < doubleLevels.Length; i++)
        {
            if(level >= doubleLevels[i] && doubleLevels[i] > 0)
            {
                addLevel += 1;
            }
        }

        return info.value_default + info.value_per_level * (level - 1 + addLevel);
    }

    public BigInteger GetRequiredPiece(int id)
    {
        TreasureInfoDatabase treasureInfoDB = DatabaseCenter.Get<TreasureInfoDatabase>();
        int level = GetLevel(id);
        return treasureInfoDB.GetLevelUpReq(level);
    }

    public BigInteger GetPiece(int id)
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        return itemsDB.GetItem(id).value;
    }

    public bool CanLevelUp(int id)
    {
        // if (!saveData.treasureDictionary.ContainsKey(id))
        // {
        //     return false;
        // }

        BigInteger requiredPiece = GetRequiredPiece(id);
        return GetPiece(id) >= requiredPiece;
    }

    public void LevelUp(int id)
    {
        if (!CanLevelUp(id))
        {
            Debug.LogError("TreasureDB: Cannot level up treasure with id " + id);
            return;
        }

        BigInteger requiredPiece = GetRequiredPiece(id);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(id, -requiredPiece);
        saveData.treasureDictionary[id].level += 1;

        ApplyAbility(id);
        OnTreasureUpdated.OnNext(id);
        RestoreRedDot();
    }

    public bool IsMaxPeice(int id)
    {
        TreasureInfoDatabase treasureInfoDB = DatabaseCenter.Get<TreasureInfoDatabase>();
        int level = GetLevel(id);

        BigInteger nowPiece = GetPiece(id);

        for(int i = level; i < TreasureInfoDatabase.MAX_LEVEL; i++)
        {
            nowPiece -= treasureInfoDB.GetLevelUpReq(i);
            if(nowPiece < 0)
            {
                return false;
            }
        }
       return true;
    }

    public int[] GetGachableTreasureIds()
    {
        TreasureInfoDatabase treasureInfoDB = DatabaseCenter.Get<TreasureInfoDatabase>();
        List<TreasureInfo> allTreasureInfo = treasureInfoDB.GetAllTreasureInfo();
        List<int> gachaableIds = new List<int>();

        foreach (var info in allTreasureInfo)
        {
            if(IsMaxPeice(info.id))
            {
                continue;
            }
            gachaableIds.Add(info.id);
        }

        return gachaableIds.ToArray();
    }

    public bool IsCanLevelUp(int id)
    {
        if (!saveData.treasureDictionary.ContainsKey(id))
        {
            return false;
        }

        if(GetLevel(id) >= TreasureInfoDatabase.MAX_LEVEL)
        {
            return false;
        }

        BigInteger requiredPiece = GetRequiredPiece(id);
        return GetPiece(id) >= requiredPiece;
    }

    public void RestoreRedDot()
    {
        TreasureInfoDatabase treasureInfoDB = DatabaseCenter.Get<TreasureInfoDatabase>();
        int[] keys = treasureInfoDB.GetAllTreasureInfo().ConvertAll(info => info.id).ToArray();

        foreach (var key in keys)
        {
            bool canLevelUp = IsCanLevelUp(key);
            
            if(canLevelUp)
            {
                RedDotController.ActiveRedDot(REDDOT_KEY + key.ToString());
            }
            else
            {
                RedDotController.DisableRedDot(REDDOT_KEY + key.ToString());
            }
        }
    }

    public bool HasTreasure(int id)
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        
        if(itemsDB.GetItem(id).value > 0)
        {
            return true;
        }

        return GetLevel(id) > 0;
    }

    public int GradeToLevel(int level)
    {
        if(level < 4)
        {
            return 0;
        }
        else if(level < 7)
        {
            return 1;
        }
        else if(level < 10)
        {
            return 2;
        }
        else
        {
            return 3;
        }
    }

    public int GetTreasureHasCount()
    {
        int count = 0;
        TreasureInfoDatabase treasureInfoDB = DatabaseCenter.Get<TreasureInfoDatabase>();
        var allTreasureInfo = treasureInfoDB.GetAllTreasureInfo();
        foreach (var info in allTreasureInfo)
        {
            if (HasTreasure(info.id))
            {
                count++;
            }
        }
        return count;
    }
}
