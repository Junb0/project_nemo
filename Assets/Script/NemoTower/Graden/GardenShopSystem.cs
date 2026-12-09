using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using System.Linq;
using System;
using Zenject;
using UniRx;
using CodeStage.AntiCheat.ObscuredTypes;

public class GardenShopInfo
{
    //id,level,name,value,value_type,cost
    [CSVColumn] public int id;
    [CSVColumn] public int level;
    [CSVColumn] public string name;
    [CSVColumn] public float value;
    [CSVColumn] public string value_type;
    [CSVColumn] public BigInteger cost;
}


public class GardenShopSystem : IInitializable, IDisposable
{
    [System.Serializable]
    public class SaveData
    {
        public Dictionary<int, ShopElement> shopData = new Dictionary<int, ShopElement>();
    }

    [System.Serializable]
    public class ShopElement
    {
        public int level = 0;
        public int id;
    }
    private Dictionary<int, Dictionary<int, GardenShopInfo>> shopData = new Dictionary<int, Dictionary<int, GardenShopInfo>>();
    private SaveData saveData;

    public Subject<Unit> OnLevelUp = new Subject<Unit>();

    public string RedDotPath = "NemoTower/Garden/GardenShop/";

    private CompositeDisposable disposables = new CompositeDisposable();

    public GardenShopSystem()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("GardenShop");
        List<GardenShopInfo> shopInfos = TableManager.Get<GardenShopInfo>("Table/nemoplant_shop");

        for (int i = 0; i < shopInfos.Count; ++i)
        {
            if (!shopData.ContainsKey(shopInfos[i].id))
            {
                shopData.Add(shopInfos[i].id, new Dictionary<int, GardenShopInfo>());
            }

            if (!shopData[shopInfos[i].id].ContainsKey(shopInfos[i].level))
            {
                shopData[shopInfos[i].id].Add(shopInfos[i].level, shopInfos[i]);
            }
        }

        int[] keys = shopData.Keys.ToArray();

        for (int i = 0; i < keys.Length; ++i)
        {
            if (!saveData.shopData.ContainsKey(keys[i]))
            {
                saveData.shopData.Add(keys[i], new ShopElement() { id = keys[i], level = 0 });
            }
            int maxLevel = GetMaxLevel(keys[i]);
            if(saveData.shopData[keys[i]].level >= maxLevel)
            {
                saveData.shopData[keys[i]].level = maxLevel;
            }
        }

        RestoreRedDot();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        disposables.Add(itemsDB.OnChangedItemValue.Subscribe(id =>
        {
            if (id == 50)
            {
                RestoreRedDot();
            }
        }));
    }

    public int GetMaxLevel(int id)
    {
        if (shopData.ContainsKey(id))
        {
            return shopData[id].Keys.Max();
        }
        return 0;
    }

    public int GetTotalLevel()
    {
        int totalLevel = 0;
        int[] keys = shopData.Keys.ToArray();

        for (int i = 0; i < keys.Length; ++i)
        {
            if(saveData.shopData.ContainsKey(keys[i]))
                totalLevel += saveData.shopData[keys[i]].level;
        }
        return totalLevel;
    }

    public void Dispose()
    {
        disposables.Clear();
    }

    public void Initialize()
    {
        ApplyAddPower();
    }

    public int[] GetKeys()
    {
        return shopData.Keys.ToArray();
    }

    public GardenShopInfo GetShopInfo(int id, int level)
    {
        if (shopData.ContainsKey(id))
        {
            if(level == 0)
            {
                GardenShopInfo level1Info = GetShopInfo(id, 1);
                if (level1Info != null)
                {
                    GardenShopInfo level0Info = new GardenShopInfo
                    {
                        id = level1Info.id,
                        level = 0,
                        name = level1Info.name,
                        value = 0f,
                        value_type = level1Info.value_type,
                        cost = 0
                    };
                    return level0Info;
                }
            }

            if(shopData[id].ContainsKey(level)) 
                return shopData[id][level];
        }


        
        return null;
    }

    public bool TryLevelUp(int id)
    {
        int maxLevel = shopData[id].Keys.Max();
        if (saveData.shopData[id].level >= maxLevel)
        {
            return false;
        }

        int nowLevel = saveData.shopData[id].level;
        // GardenShopInfo nowShopInfo = shopData[id][nowLevel];
        GardenShopInfo nextInfo = shopData[id][nowLevel + 1];
        BigInteger cost = nextInfo.cost;
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger leapCount = itemsDB.GetItem(50).value;

        if (leapCount >= cost)
        {
            itemsDB.AddItem(50, -cost);
            saveData.shopData[id].level++;
            ApplyAddPower();
            OnLevelUp.OnNext(Unit.Default);
            return true;
        }
        return false;
    }

    public bool IsCanLevelUp(int id)
    {
        int maxLevel = shopData[id].Keys.Max();
        if (saveData.shopData[id].level >= maxLevel)
        {
            return false;
        }

        int nowLevel = saveData.shopData[id].level;
        GardenShopInfo nextInfo = shopData[id][nowLevel + 1];
        BigInteger cost = nextInfo.cost;
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger leapCount = itemsDB.GetItem(50).value;

        if (leapCount >= cost)
        {
            return true;
        }
        return false;
    }

    public void RestoreRedDot()
    {
        int[] keys = shopData.Keys.ToArray();
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        var lastClear = stageDB.GetLastClearStageData();

        for (int i = 0; i < keys.Length; ++i)
        {
            if (IsCanLevelUp(keys[i]) && lastClear.world >= 1 && lastClear.stage >= 15)
            {
                RedDotController.ActiveRedDot(RedDotPath + keys[i]);
            }
            else
            {
                RedDotController.DisableRedDot(RedDotPath + keys[i]);
            }
        }
    }

    public int GetLevel(int id)
    {
        if (saveData.shopData.ContainsKey(id))
        {
            return saveData.shopData[id].level;
        }
        return 0;
    }
    
    public void ApplyAddPower()
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        foreach (var element in saveData.shopData)
        {
            if(element.Value.level == 0)
            {
                continue;
            }

            var info = GetShopInfo(element.Key, element.Value.level);
            if(Enum.TryParse(info.value_type, out OutGameValueDatabase.OutGameValueType gameValueType))
            {
                OutGameValueDatabase.OutGameValueData outGameValueData = new OutGameValueDatabase.OutGameValueData();
                outGameValueData.value1 = info.value;
                outGameValueDatabase.AddValue(gameValueType, shopData[info.id].GetHashCode(), outGameValueData);
            }
        }
    }

    public bool IsMaxLevel(int id)
    {
        int maxLevel = shopData[id].Keys.Max();
        if (saveData.shopData[id].level >= maxLevel)
        {
            return true;
        }
        return false;
    }

    public bool IsAllMaxLevel()
    {
        int[] keys = shopData.Keys.ToArray();
        for (int i = 0; i < keys.Length; ++i)
        {
            if (!IsMaxLevel(keys[i]))
            {
                return false;
            }
        }
        return true;
    }
}
