using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class VillageBuildInfoData
{
    [CSVColumn] public int id;
    [CSVColumn] public string name;
    [CSVColumn] public string desc;
}

[System.Serializable]
public class VillageBuildLevelInfoData
{
    [CSVColumn] public int id;
    [CSVColumn] public int level;
    [CSVColumn] public OutGameValueDatabase.OutGameValueType effect;
    [CSVColumn] public float effect_value;
    [CSVColumn] public string levelup_cost_string;
    [CSVColumn] public int build_second;

    public List<ItemArgs> GetLevelCost()
    {
        List<ItemArgs> levelCost = new List<ItemArgs>();
        string[] costStringArray = levelup_cost_string.Split('/');
        for (int i = 0; i < costStringArray.Length; i++)
        {
            string[] itemArgsStringArray = costStringArray[i].Split(',');
            if (itemArgsStringArray.Length == 2)
            {
                int itemId = int.Parse(itemArgsStringArray[0]);
                int itemCount = int.Parse(itemArgsStringArray[1]);
                levelCost.Add(new ItemArgs(itemId, itemCount));
            }
        }
        return levelCost;
    }

}

public class VillageInfoDatabase : Database
{
    private Dictionary<int, Dictionary<int, VillageBuildLevelInfoData>> villageBuildLevelInfoData = new Dictionary<int, Dictionary<int, VillageBuildLevelInfoData>>();
    private Dictionary<int, VillageBuildInfoData> villageBuildInfoData = new Dictionary<int, VillageBuildInfoData>();

    public VillageInfoDatabase()
    {
        List<VillageBuildInfoData> infoList = TableManager.Get<VillageBuildInfoData>("Table/village_info");
        foreach (VillageBuildInfoData infoData in infoList)
        {
            villageBuildInfoData.Add(infoData.id, infoData);
        }

        int[] ksys = villageBuildInfoData.Keys.ToArray();

        for(int i = 0; i < ksys.Length; i++)
        {
            int id = ksys[i];
            List<VillageBuildLevelInfoData> levelInfoList = TableManager.Get<VillageBuildLevelInfoData>($"Table/village_building_{id}");
            Dictionary<int, VillageBuildLevelInfoData> levelInfoDict = new Dictionary<int, VillageBuildLevelInfoData>();
            foreach (VillageBuildLevelInfoData levelInfoData in levelInfoList)
            {
                levelInfoDict.Add(levelInfoData.level, levelInfoData);
            }
            villageBuildLevelInfoData.Add(id, levelInfoDict);
        }
    }

    public int[] GetIds()
    {
        return villageBuildInfoData.Keys.ToArray();
    }

    public VillageBuildLevelInfoData GetVillageBuildLevelInfoData(int id, int level)
    {
        if (villageBuildLevelInfoData.ContainsKey(id))
        {
            if(villageBuildLevelInfoData[id].ContainsKey(level))
                return villageBuildLevelInfoData[id][level];
        }
        return null;
    }

    public VillageBuildInfoData GetVillageBuildInfoData(int id)
    {
        if (villageBuildInfoData.ContainsKey(id))
        {
            return villageBuildInfoData[id];
        }
        return null;
    }

    public List<VillageBuildLevelInfoData> GetVillageBuildLevelInfoDataList(int id)
    {
        if (villageBuildLevelInfoData.ContainsKey(id))
        {
            return villageBuildLevelInfoData[id].Values.ToList();
        }
        return new List<VillageBuildLevelInfoData>();
    }

    public System.TimeSpan GetUpgradeTime(int id, int level)
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        var constReduceTime = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.BuildTimeReduceConst);
        var perReduceTime = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.BuildTimeReducePer);
        VillageBuildLevelInfoData levelInfoData = GetVillageBuildLevelInfoData(id, level);
        if (levelInfoData != null)
        {
            int reduceTime = (int)(levelInfoData.build_second * perReduceTime.value1 / 100f) + (int)constReduceTime.value1;
            int upgradeTime = levelInfoData.build_second - reduceTime;

            if(upgradeTime < 0)
            {
                upgradeTime = 0;
            }
            return System.TimeSpan.FromSeconds(upgradeTime);
        }
        return System.TimeSpan.FromHours(9999);
    }

    public int GetMaxLevel(int id)
    {
        if (villageBuildLevelInfoData.ContainsKey(id))
        {
            return villageBuildLevelInfoData[id].Keys.Max();
        }
        return 999999;
    }
}
