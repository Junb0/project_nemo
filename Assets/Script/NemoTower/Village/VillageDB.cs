using System.Collections.Generic;
using UniRx;
using UnityEngine;
using BackEnd;

[System.Serializable]
public class VillageBuildSaveData
{
    public int id;
    public int level;
    public System.DateTime buildStartTime = System.DateTime.MinValue;
}



[DatabaseDependency(typeof(VillageInfoDatabase), typeof(OutGameValueDatabase))]
public class VillageDB : Database
{
    [System.Serializable]
    public class SaveData
    {
        public Dictionary<int, VillageBuildSaveData> villageBuildData = new Dictionary<int, VillageBuildSaveData>();
    }

    private SaveData saveData = new SaveData();

    public Subject<int> OnVillageBuildLevelUp = new Subject<int>();


    public VillageDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("VillageDB");

        VillageInfoDatabase villageInfoDatabase = DatabaseCenter.Get<VillageInfoDatabase>();
        int[] ids = villageInfoDatabase.GetIds();

        for(int i = 0; i < ids.Length; i++)
        {
            int id = ids[i];
            if (!saveData.villageBuildData.ContainsKey(id))
            {
                VillageBuildSaveData buildSaveData = new VillageBuildSaveData();
                buildSaveData.id = id;
                buildSaveData.level = 0;
                saveData.villageBuildData.Add(id, buildSaveData);
            }

            int level = saveData.villageBuildData[id].level;
            ApplyOutGameDatabase(id);
        }

        RestoreRedDot();

        Observable.Interval(System.TimeSpan.FromSeconds(1))
            .Subscribe(_ =>
            {
                RestoreRedDot();
            });
    }

    public int GetLevel(int id)
    {
        if (saveData.villageBuildData.ContainsKey(id))
        {
            return saveData.villageBuildData[id].level;
        }
        return 0;
    }

    public VillageBuildSaveData GetVillageBuildSaveData(int id)
    {
        if (saveData.villageBuildData.ContainsKey(id))
        {
            return saveData.villageBuildData[id];
        }
        return null;
    }
    public bool IsEnoughLevelUpCost(int id)
    {
        VillageInfoDatabase villageInfoDatabase = DatabaseCenter.Get<VillageInfoDatabase>();
        if (saveData.villageBuildData.ContainsKey(id))
        {
            VillageBuildSaveData buildData = saveData.villageBuildData[id];
            VillageBuildLevelInfoData levelInfoData = villageInfoDatabase.GetVillageBuildLevelInfoData(id, buildData.level);
            if (levelInfoData != null)
            {
                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                List<ItemArgs> cost = levelInfoData.GetLevelCost();

                foreach (ItemArgs itemArgs in cost)
                {
                    if (itemsDB.GetItem(itemArgs.id).value < itemArgs.value)
                    {
                        return false;
                    }
                }
            }
        }
        return true;
    }

    public void StartBuild(int id)
    {
        if(!IsEnoughLevelUpCost(id))
        {
            return;
        }


        List<ItemArgs> cost  = new List<ItemArgs>();
        VillageInfoDatabase villageInfoDatabase = DatabaseCenter.Get<VillageInfoDatabase>();
        VillageBuildSaveData buildData = saveData.villageBuildData[id];
        VillageBuildLevelInfoData levelInfoData = villageInfoDatabase.GetVillageBuildLevelInfoData(id, buildData.level);
        if (levelInfoData != null)
        {
            cost = levelInfoData.GetLevelCost();
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        foreach (ItemArgs itemArgs in cost)
        {
            itemsDB.AddItem(itemArgs.id, -itemArgs.value);
        }   

        saveData.villageBuildData[id].buildStartTime = BackEndManager.Instance.GetCurrentServerTime();

        Param param = new Param();
        param.Add("building_id", id);
        param.Add("building_level", buildData.level);
        Backend.GameLog.InsertLogV2("village_build_start", param);

        SaveDataManager.Instance.SaveImmediately();
    }

    public System.DateTime GetEndTime(int id)
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();

        var constReduceTime = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.BuildTimeReduceConst);
        var perReduceTime = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.BuildTimeReducePer);
        if (saveData.villageBuildData.ContainsKey(id))
        {
            VillageInfoDatabase villageInfoDatabase = DatabaseCenter.Get<VillageInfoDatabase>();
            VillageBuildSaveData buildData = saveData.villageBuildData[id];
            VillageBuildLevelInfoData levelInfoData = villageInfoDatabase.GetVillageBuildLevelInfoData(id, buildData.level);
            if (levelInfoData != null)
            {
                return buildData.buildStartTime.Add(villageInfoDatabase.GetUpgradeTime(id, buildData.level));
            }
        }
        return System.DateTime.MinValue;
    }

    public System.TimeSpan GetLeftTime(int id)
    {
        System.DateTime endTime = GetEndTime(id);
        System.DateTime now = BackEndManager.Instance.GetCurrentServerTime();
        if (endTime > now)
        {
            return endTime - now;
        }
        return System.TimeSpan.MinValue;
    }

    public bool CompleteBuilding(int id)
    {
        if (saveData.villageBuildData.ContainsKey(id))
        {
            VillageBuildSaveData buildData = saveData.villageBuildData[id];
            if (GetEndTime(id) <= BackEndManager.Instance.GetCurrentServerTime())
            {
                buildData.level++;
                buildData.buildStartTime = System.DateTime.MinValue;
                ApplyOutGameDatabase(id);
                OnVillageBuildLevelUp.OnNext(id);

                Param param = new Param();
                param.Add("building_id", id);
                param.Add("building_level", buildData.level);
                Backend.GameLog.InsertLogV2("village_build_complete", param);

                SaveDataManager.Instance.SaveImmediately();

                return true;
            }
        }

        return false;
    }

    public bool IsEnougthTime(int id)
    {
        System.DateTime endTime = GetEndTime(id);
        System.DateTime now = BackEndManager.Instance.GetCurrentServerTime();
        return endTime <= now;
    }

    public void RestoreRedDot()
    {
        VillageInfoDatabase villageInfoDatabase = DatabaseCenter.Get<VillageInfoDatabase>();
        foreach (var data in saveData.villageBuildData)
        {
            int id = data.Key;
            VillageBuildSaveData buildData = data.Value;
            if (IsEnougthTime(id) && IsBuilding(id))
            {
                RedDotController.ActiveRedDot("Village/" + id);
            }
            else
            {
                RedDotController.DisableRedDot("Village/" + id);
            }
        }
    }

    public bool IsBuilding(int id)
    {
        VillageBuildSaveData saveData = GetVillageBuildSaveData(id);
        if (saveData == null) return false;

        if (saveData.buildStartTime == System.DateTime.MinValue) return false;

        System.DateTime endTime = GetEndTime(id);
        System.DateTime now = BackEndManager.Instance.GetCurrentServerTime();

        // if(now >= endTime)
        // {
        //     villageDB.CompleteBuilding(id);
        //     return false;
        // }
        // return endTime > now;
        return true;
    }

    public Dictionary<OutGameValueDatabase.OutGameValueType, OutGameValueDatabase.OutGameValueData> GetOutGameValueData(int id)
    {
        Dictionary<OutGameValueDatabase.OutGameValueType, OutGameValueDatabase.OutGameValueData> result = new Dictionary<OutGameValueDatabase.OutGameValueType, OutGameValueDatabase.OutGameValueData>();

        VillageInfoDatabase villageInfoDatabase = DatabaseCenter.Get<VillageInfoDatabase>();
        if (saveData.villageBuildData.ContainsKey(id))
        {
            VillageBuildSaveData buildData = saveData.villageBuildData[id];
            int nowLevel = buildData.level;
            for (int level = 1; level <= nowLevel; level++)
            {
                VillageBuildLevelInfoData levelInfoData = villageInfoDatabase.GetVillageBuildLevelInfoData(id, level);
                if (levelInfoData != null)
                {
                    if (result.ContainsKey(levelInfoData.effect))
                    {
                        OutGameValueDatabase.OutGameValueData outGameValueData = result[levelInfoData.effect];
                        outGameValueData.value1 += levelInfoData.effect_value;
                        result[levelInfoData.effect] = outGameValueData;
                    }
                    else
                    {
                        OutGameValueDatabase.OutGameValueData outGameValueData = new OutGameValueDatabase.OutGameValueData();
                        outGameValueData.value1 = levelInfoData.effect_value;
                        result.Add(levelInfoData.effect, outGameValueData);
                    }
                }
            }
        }

        return result;
    }

    public void ApplyOutGameDatabase(int id)
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        if (saveData.villageBuildData.ContainsKey(id))
        {
            VillageBuildSaveData buildData = saveData.villageBuildData[id];
            VillageInfoDatabase villageInfoDatabase = DatabaseCenter.Get<VillageInfoDatabase>();

            Dictionary<OutGameValueDatabase.OutGameValueType, OutGameValueDatabase.OutGameValueData> outGameValueDataDic = new Dictionary<OutGameValueDatabase.OutGameValueType, OutGameValueDatabase.OutGameValueData>();
            
            outGameValueDataDic = GetOutGameValueData(id);
            int hash = villageInfoDatabase.GetVillageBuildInfoData(id).GetHashCode();

            foreach (var data in outGameValueDataDic)
            {
                outGameValueDatabase.AddValue(data.Key, hash, data.Value);
            }
        }
    }

    public bool IsMaxLevel(int id)
    {
        VillageInfoDatabase villageInfoDatabase = DatabaseCenter.Get<VillageInfoDatabase>();
        VillageBuildSaveData buildData = GetVillageBuildSaveData(id);
        if (buildData == null) return false;

        int maxLevel = villageInfoDatabase.GetMaxLevel(id);
        return buildData.level >= maxLevel;
    }

    public void UseTimeReduceItem(int buildingId, ItemArgs useItem)
    {
        if (useItem.id == 44) // 시간 가속권
        {
            if (saveData.villageBuildData.ContainsKey(buildingId))
            {
                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

                if(itemsDB.GetItem(useItem.id).value < useItem.value)
                {
                    Debug.Log("Not enough time reduce item");
                    return;
                }
                itemsDB.AddItem(useItem.id, -useItem.value); // 아이템 사용
                
                VillageBuildSaveData buildData = saveData.villageBuildData[buildingId];
                if (buildData.buildStartTime != System.DateTime.MinValue)
                {
                    buildData.buildStartTime = buildData.buildStartTime.AddSeconds(-60 * (int)useItem.value); // 1분 감소
                    SaveDataManager.Instance.SaveImmediately();
                }
            }
        }
    }

    public int TotalVillageLevel()
    {
        int totalLevel = 0;
        foreach (var data in saveData.villageBuildData)
        {
            totalLevel += data.Value.level;
        }
        return totalLevel;
    }
}
