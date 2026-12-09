using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UnityEngine;

public class GardenInfoDatabase : Database
{
    public class PlantInfo
    {
        //id,level,leap_per_sec,upgrade_cost,addPower,addPowerValue,value2,max_water

        [CSVColumn] public int id;
        [CSVColumn] public int level;
        [CSVColumn] public int leap_per_sec;
        [CSVColumn] public long upgrade_cost;
        [CSVColumn] public string addPower;
        [CSVColumn] public float addPowerValue;
        [CSVColumn] public float value2;
        [CSVColumn] public string max_water;
        public string plantName;

        public int GetMaxWaterSecond()
        {
            string[] split = max_water.Split(':');
            if (split.Length == 2)
            {
                int hour = int.Parse(split[0]);
                int minute = int.Parse(split[1]);
                return hour * 3600 + minute * 60;
            }
            return 1;
        }
    }

    private Dictionary<int, Dictionary<int, PlantInfo>> plantInfoData = new Dictionary<int, Dictionary<int, PlantInfo>>();



    public int[] GetKeys()
    {
        return plantInfoData.Keys.ToArray();
    }

    public GardenInfoDatabase()
    {
        var table = TableManager.Get<PlantInfo>("Table/new_nemoplant");

        foreach (var row in table)
        {
            if(!plantInfoData.ContainsKey(row.id))
            {
                plantInfoData.Add(row.id, new Dictionary<int, PlantInfo>());
            }

            if (!plantInfoData[row.id].ContainsKey(row.level))
            {
                plantInfoData[row.id].Add(row.level, row);
            }

//             0,5,900,네모장미,5
// 1,5,1200,정령의 이끼,9
// 2,5,2700,은하수 맹그로브,15
// 3,5,5400,반물질 야자수,25
// 4,5,7200,사이보그 튤립,45
// 5,5,14400,악마성 관엽식물,80

            row.plantName = row.id switch
            {
                0 => "네모장미",
                1 => "정령의 이끼",
                2 => "은하수 맹그로브",
                3 => "반물질 야자수",
                4 => "사이보그 튤립",
                5 => "악마성 관엽식물",
                _ => "Unknown Plant"
            };
        }
    }

    public string GetName(int id)
    {
        if (plantInfoData.ContainsKey(id) && plantInfoData[id].Count > 0)
        {
            return plantInfoData[id].Values.First().plantName;
        }
        return "Unknown Plant";
    }

    public PlantInfo[] GetPlantInfo(int id)
    {
        if (plantInfoData.ContainsKey(id))
        {
            return plantInfoData[id].Values.ToArray();
        }
        return null;
    }

    public PlantInfo GetPlantInfo(int id, int level)
    {
        if (plantInfoData.ContainsKey(id) && plantInfoData[id].ContainsKey(level))
        {
            return plantInfoData[id][level];
        }
        return null;
    }

    public PlantInfo[] GetAddPowerInfo(int id)
    {
        List<PlantInfo> addPowerInfos = new List<PlantInfo>();

        var dics = plantInfoData[id];

        foreach (var pair in dics)
        {
            if (!string.IsNullOrEmpty(pair.Value.addPower))
            {
                addPowerInfos.Add(pair.Value);
            }
        }

        return addPowerInfos.ToArray();
    }



    //base_power * (1.2^level) + base_power * (5^plant_id)
    public BigInteger GetUpgradeCost(int id, int level)
    {
        if (plantInfoData.ContainsKey(id) && plantInfoData[id].ContainsKey(level))
        {
            return plantInfoData[id][level].upgrade_cost;
        }
        return 0;
    }
}
