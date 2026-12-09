using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TreasureInfo
{
    [CSVColumn] public int id;
    [CSVColumn] public string name;
    [CSVColumn] public string desc;
    [CSVColumn] public string effect;
    [CSVColumn] public float value_default;
    [CSVColumn] public float value_per_level;
    [CSVColumn] public OutGameValueDatabase.OutGameValueType key_world;
    [CSVColumn] public string double_level;

    public int[] GetDoubleLevelArray()
    {
        if (string.IsNullOrEmpty(double_level))
            return new int[0];

        string[] parts = double_level.Split('/');
        int[] result = new int[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            if (int.TryParse(parts[i], out int value))
            {
                result[i] = value;
            }
            else
            {
                Debug.LogError("TreasureLevelInfo: Invalid integer in double_level: " + parts[i]);
                result[i] = 0;
            }
        }
        return result;
    }
}

[System.Serializable]
public class TreasureLevelInfo
{
    [CSVColumn] public int level;
    [CSVColumn] public int level_up_req;
}

public class TreasureInfoDatabase : Database
{
    private Dictionary<int, TreasureLevelInfo> treasureLevelInfoDictionary = new Dictionary<int, TreasureLevelInfo>();
    private Dictionary<int, TreasureInfo> treasureInfoDictionary = new Dictionary<int, TreasureInfo>();

    public static int MAX_LEVEL = 11;
    public TreasureInfoDatabase()
    {
        var table = TableManager.Get<TreasureInfo>("Table/treasure");

        foreach (var info in table)
        {
            treasureInfoDictionary.Add(info.id, info);
        }

        var levelTable = TableManager.Get<TreasureLevelInfo>("Table/treasure_levelup");
        foreach (var levelInfo in levelTable)
        {
            treasureLevelInfoDictionary.Add(levelInfo.level, levelInfo);
        }
    }

    public List<TreasureInfo> GetAllTreasureInfo()
    {
        return new List<TreasureInfo>(treasureInfoDictionary.Values);
    }

    public TreasureInfo GetTreasureInfo(int id)
    {
        if (treasureInfoDictionary.ContainsKey(id))
        {
            return treasureInfoDictionary[id];
        }
        else
        {
            Debug.LogError("TreasureInfoDatabase: No treasure info found for id " + id);
            return null;
        }
    }

    public int GetLevelUpReq(int id)
    {
        if (treasureLevelInfoDictionary.ContainsKey(id))
        {
            return treasureLevelInfoDictionary[id].level_up_req;
        }
        else
        {
            Debug.LogError("TreasureInfoDatabase: No treasure level info found for id " + id);
            return int.MaxValue;
        }
    }
}
