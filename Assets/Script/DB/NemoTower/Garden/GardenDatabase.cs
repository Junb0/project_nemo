using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LitJson;
using System;
using UniRx;
using BackEnd;
using System.Linq;
using System.Numerics;

[DatabaseDependency(typeof(GardenInfoDatabase), typeof(OutGameValueDatabase), typeof(ItemsDB))]
public class GardenDatabase : Database, IDatabaseLoad
{
    [System.Serializable]
    public class PlantData
    {
        public int id;
        public float addWaterPercent;
        public float addLeafCountPercent;
        public PlantSaveData saveData;
        public GardenInfoDatabase.PlantInfo plantInfo;

        public Subject<int> OnChangeWater = new Subject<int>();
        public Subject<BigInteger> OnChangeLeap = new Subject<BigInteger>(); 
        public Subject<BigInteger> OnAddLeap = new Subject<BigInteger>(); 
        public Subject<int> OnChangeLevel = new Subject<int>();

        public int GetMaxTime()
        {
            if(plantInfo == null)
            {
                return 0;
            }

            float premium = 1;
            if(DatabaseCenter.IsRegistered(typeof(GardenDatabase)))
            {
                GardenDatabase gardenDatabase = DatabaseCenter.Get<GardenDatabase>();
                if(gardenDatabase.IsActivePremium)
                {
                    premium = 1.5f; 
                }
            }

            return (int)((plantInfo.GetMaxWaterSecond() + plantInfo.GetMaxWaterSecond() * (addWaterPercent) / 100f) * premium);
        }

        public int GetLeafCountPerSecond()
        {
            if(plantInfo == null)
            {
                return 0;
            }
            float premium = 1;
            if(DatabaseCenter.IsRegistered(typeof(GardenDatabase)))
            {
                GardenDatabase gardenDatabase = DatabaseCenter.Get<GardenDatabase>();
                if(gardenDatabase.IsActivePremium)
                {
                    premium = 3f; 
                }
            }

            int leafPerSecond = plantInfo.leap_per_sec;
            leafPerSecond += (int)((leafPerSecond * addLeafCountPercent / 100f) * premium);
            return leafPerSecond;
        }

        public void Update()
        {
            int second = (int)(BackEndManager.Instance.GetCurrentServerTime() - saveData.lastCalculateTime).TotalSeconds;
            if(second < 1)
            {
                return;
            }
            int discount = saveData.water - second;
            int totalLeftSecond = discount > 0 ? discount : 0;

            BigInteger multifier = discount > 0 ? second : saveData.water;
            BigInteger addLeap = GetLeafCountPerSecond() * multifier;
            saveData.leapStack += addLeap;
            saveData.water = totalLeftSecond;
            saveData.lastCalculateTime = BackEndManager.Instance.GetCurrentServerTime();
            
            OnAddLeap.OnNext(addLeap);
            OnChangeLeap.OnNext(saveData.leapStack);
            OnChangeWater.OnNext(saveData.water);
        }

        public void AddWater()
        {
            saveData.water = GetMaxTime();
            OnChangeWater.OnNext(saveData.water);
            EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.GardenWater, 1));
        }

        public void AddLevel(int addLevel = 1)
        {
            saveData.level += addLevel;
            OnChangeLevel.OnNext(saveData.level);
        }

        public void ClearLeap()
        {
            saveData.leapStack = 0;
            OnChangeLeap.OnNext(0);
        }
    }

    [System.Serializable]
    public class SaveData
    {
        public Dictionary<int, PlantSaveData> plantData = new Dictionary<int, PlantSaveData>();
    }


    [System.Serializable]
    public class PlantSaveData
    {
        public int id;
        public int water;
        public int level;
        public BigInteger leapStack;
        public DateTime lastCalculateTime;
    }

    private SaveData saveData;
    private bool isCanSave = false;
    public bool IsCanSave => isCanSave;
    public Subject<Unit> OnTaskDone => new Subject<Unit>();

    public Subject<Unit> OnLevelUp = new Subject<Unit>();
    public float Progress
    {
        get;
        set;
    }

    private DateTime lastPopupTime = DateTime.MinValue;

    private Dictionary<int, PlantData> plantData = new Dictionary<int, PlantData>();

    public static string PlantWaterRedDotPath = "NemoTower/Garden/Water/";
    public static string PlantLevelRedDotPath = "NemoTower/Garden/Level/";

    private bool isActivePremium = false;
    public bool IsActivePremium
    {
        get => isActivePremium;
    }
    
    public GardenDatabase()
    {
        GardenInfoDatabase gardenInfoDatabase = DatabaseCenter.Get<GardenInfoDatabase>();
        int[] keys = gardenInfoDatabase.GetKeys(); 
        saveData = SaveDataManager.Instance.Get<SaveData>("GardenDatabase");

        for(int i = 0; i < keys.Length; i++)
        {
            PlantSaveData plantSaveData = null;

            if(saveData.plantData.ContainsKey(keys[i]))
            {
                plantSaveData = saveData.plantData[keys[i]];
            }
            else
            {
                plantSaveData = new PlantSaveData()
                {
                    id = keys[i],
                    water = 0,
                    level = 0,
                    leapStack = 0,
                    lastCalculateTime = BackEndManager.Instance.GetCurrentServerTime(),
                };
                saveData.plantData.Add(keys[i], plantSaveData);
            }

            PlantData plantData = new PlantData()
            {
                id = keys[i],
                addWaterPercent = 0,
                addLeafCountPercent = 0,
                saveData = plantSaveData,
                plantInfo = gardenInfoDatabase.GetPlantInfo(keys[i], plantSaveData.level)
            };

            this.plantData.Add(keys[i], plantData);
        }

        for(int i = 0; i < keys.Length; i++)
        {
            SetGardenAddPower(keys[i]);
        }


        foreach(var plant in plantData)
        {
            plant.Value.addWaterPercent = GetAddMaxWaterPercentage(plant.Value.id);
            plant.Value.addLeafCountPercent = GetAddLeafCountPerSecond(plant.Value.id);

            plant.Value.OnChangeWater.Subscribe(_ =>
            {
                plant.Value.addWaterPercent = GetAddMaxWaterPercentage(plant.Value.id);
                plant.Value.addLeafCountPercent = GetAddLeafCountPerSecond(plant.Value.id);
                RestoreWaterRedDot();
            });
        }

        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        outGameValueDatabase.OnChangeValue.Where(outType => outType == OutGameValueDatabase.OutGameValueType.WaterMaxTime).Subscribe(_ =>
        {
            foreach(var plant in plantData)
            {
                plant.Value.addWaterPercent = GetAddMaxWaterPercentage(plant.Value.id);
            }
        });
        outGameValueDatabase.OnChangeValue.Where(outType => 
            outType == OutGameValueDatabase.OutGameValueType.Plant0LeapCountProd ||
            outType == OutGameValueDatabase.OutGameValueType.Plant1LeapCountProd ||
            outType == OutGameValueDatabase.OutGameValueType.Plant2LeapCountProd ||
            outType == OutGameValueDatabase.OutGameValueType.Plant3LeapCountProd ||
            outType == OutGameValueDatabase.OutGameValueType.Plant4LeapCountProd ||
            outType == OutGameValueDatabase.OutGameValueType.Plant5LeapCountProd ||
            outType == OutGameValueDatabase.OutGameValueType.AllLeapCountProd ||
            outType == OutGameValueDatabase.OutGameValueType.LeapCountProd).Subscribe(_ =>
        {
            foreach(var plant in plantData)
            {
                plant.Value.addLeafCountPercent = GetAddLeafCountPerSecond(plant.Value.id);
            }
        });

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.OnChangedItemValue.Where(itemId => itemId == 50).Subscribe(_ =>
        {
            RestoreLevelRedDot();
        });

        
        RestoreWaterRedDot();
        RestoreLevelRedDot();
    }

    public void SetLastPopupTime(DateTime dateTime)
    {
        lastPopupTime = dateTime;
    }


    public PlantData GetPlantData(int id)
    {
        if (plantData.ContainsKey(id))
        {
            return plantData[id];
        }
        return null;
    }

    public void Update()
    {
        foreach(var plant in plantData)
        {
            plant.Value.Update();
        }
    }

    public void OpenPlant(int id)
    {
        AddLevel(id);
    }

    public void AddLevel(int id)
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        GardenInfoDatabase gardenInfoDatabase = DatabaseCenter.Get<GardenInfoDatabase>();
        Debug.Log(itemsDB.GetItem(50).value);
        BigInteger req = gardenInfoDatabase.GetUpgradeCost(id, saveData.plantData[id].level + 1);
        if(itemsDB.GetItem(50).value < req)
        {
            return;
        }
        itemsDB.AddItem(50, -req);
        plantData[id].AddLevel();
        plantData[id].plantInfo = gardenInfoDatabase.GetPlantInfo(id, saveData.plantData[id].level);
        ApplyAddPower(id, saveData.plantData[id].level);
        OnLevelUp.OnNext(Unit.Default);
    }

    public (int level, BigInteger cost) GetMaxUpgrade(int id)
    {
        (int level, BigInteger cost) result = (0, 0);

        GardenInfoDatabase gardenInfoDatabase = DatabaseCenter.Get<GardenInfoDatabase>();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        PlantData plantData = GetPlantData(id);
        int maxLevel = 100;

        int targetLevel = saveData.plantData[id].level;
        BigInteger nowLeap = itemsDB.GetItem(50).value;

        for(int i = 0; i < 200; ++i)
        {
            if(targetLevel >= maxLevel)
            {
                break;
            }

            BigInteger req = gardenInfoDatabase.GetUpgradeCost(id, targetLevel + 1);
            if(nowLeap < req)
            {
                break;
            }

            result.level++;
            result.cost += req;
            targetLevel++;
            nowLeap -= req;
        }

        return result;
    }

    public void AddMaxLevel(int id)
    {
        GardenInfoDatabase gardenInfoDatabase = DatabaseCenter.Get<GardenInfoDatabase>();
        (int level, BigInteger cost) upgradeInfo = GetMaxUpgrade(id);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        PlantData plantData = GetPlantData(id);
        itemsDB.AddItem(50, -upgradeInfo.cost);
        plantData.AddLevel(upgradeInfo.level);
        plantData.plantInfo = gardenInfoDatabase.GetPlantInfo(id, saveData.plantData[id].level);
        SetGardenAddPower(id);

        OnLevelUp.OnNext(Unit.Default);
    }

    public void AddWater(int id)
    {
        plantData[id].AddWater();
    }

    public void Harvest(int id)
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(50, saveData.plantData[id].leapStack);
        plantData[id].ClearLeap();
    }

    public void SetGardenAddPower(int id)
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        PlantData plantData = GetPlantData(id);

        for(int i = 0; i <= plantData.saveData.level; ++i)
        {
            ApplyAddPower(id, i);
        }
    }

    public void ApplyAddPower(int id, int level)
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        PlantData plantData = GetPlantData(id);
        GardenInfoDatabase gardenInfoDatabase = DatabaseCenter.Get<GardenInfoDatabase>();
        GardenInfoDatabase.PlantInfo[] infos = gardenInfoDatabase.GetAddPowerInfo(id);

        GardenInfoDatabase.PlantInfo targetInfo = System.Array.Find(infos, info => info.level == level);

        if(targetInfo == null)
        {
            return;
        }

        OutGameValueDatabase.OutGameValueData outGameValueData = new OutGameValueDatabase.OutGameValueData()
        {
            value1 = targetInfo.addPowerValue,
            value2 = targetInfo.value2
        };

        if(Enum.TryParse(targetInfo.addPower, out OutGameValueDatabase.OutGameValueType outType))
        {
            outGameValueDatabase.AddValue(outType,
                targetInfo.GetHashCode(),
                outGameValueData);
        }
        else
        {
            // Debug.LogError($"OutGameValueType not found: {plantData.plantInfo.addPower}");
        }
    }

    public float GetAddMaxWaterPercentage(int plantId)
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        Func<OutGameValueDatabase.OutGameValueData, bool> func = (data) => 
        {
            return data.value2 == plantId;
        };
        OutGameValueDatabase.OutGameValueData[] outGameValueData 
            = outGameValueDatabase.GetValues(OutGameValueDatabase.OutGameValueType.WaterMaxTime, func);

        float result = 0;
        for(int i = 0; i < outGameValueData.Length; ++i)
        {
            result += outGameValueData[i].value1;
        }

        return result;
    }

    public float GetAddLeafCountPerSecond(int plantId)
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        Func<OutGameValueDatabase.OutGameValueData, bool> func = (data) => 
        {
            return data.value2 == plantId;
        };
        OutGameValueDatabase.OutGameValueData[] outGameValueData 
            = outGameValueDatabase.GetValues(OutGameValueDatabase.OutGameValueType.LeapCountProd, func);

        float result = 0;
        for(int i = 0; i < outGameValueData.Length; ++i)
        {
            result += outGameValueData[i].value1;
        }

        OutGameValueDatabase.OutGameValueData allDatas 
            = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.AllLeapCountProd);
        result += allDatas.value1;

        //Plant0LeapCountProd
        string plantKey = "Plant" + plantId + "LeapCountProd";
        OutGameValueDatabase.OutGameValueType plantType = (OutGameValueDatabase.OutGameValueType)Enum.Parse(typeof(OutGameValueDatabase.OutGameValueType), plantKey);
        OutGameValueDatabase.OutGameValueData targetingData 
            = outGameValueDatabase.GetValue(plantType);

        result += targetingData.value1;

        return result;
    }

    public bool IsAllPlantOverLevel(int level)
    {
        foreach(var plant in plantData)
        {
            if(plant.Value.saveData.level < level)
            {
                return false;
            }
        }
        return true;
    }

    public void RestoreWaterRedDot()
    {
        for(int i = 0; i < plantData.Count; ++i)
        {
            if(plantData[i].saveData.level >= 1)
            {
                if(plantData[i].saveData.water <= 0)
                {
                    RedDotController.ActiveRedDot(PlantWaterRedDotPath + i);
                }
                else
                {
                    RedDotController.DisableRedDot(PlantWaterRedDotPath + i);
                }
            }
        }
    }

    public void RestoreLevelRedDot()
    {
        for(int i = 0; i < plantData.Count; ++i)
        {
            if(IsCanLevelUp(i))
            {
                RedDotController.ActiveRedDot(PlantLevelRedDotPath + i);
            }
            else
            {
                RedDotController.DisableRedDot(PlantLevelRedDotPath + i);
            }
        }
    }

    public bool IsCanLevelUp(int id)
    {
        if(!saveData.plantData.ContainsKey(id))
        {
            return false;
        }

        if(saveData.plantData[id].level >= 100)
        {
            return false;
        }


        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        GardenInfoDatabase gardenInfoDatabase = DatabaseCenter.Get<GardenInfoDatabase>();
        Debug.Log(itemsDB.GetItem(50).value);
        BigInteger req = gardenInfoDatabase.GetUpgradeCost(id, saveData.plantData[id].level + 1);
        if(itemsDB.GetItem(50).value < req)
        {
            return false;
        }

        return true;
    }

    public void SetActivePremium(bool isActive)
    {
        isActivePremium = isActive;
    }
}
