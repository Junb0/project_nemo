using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class NemoCollectInfo
{
    //id,title,target_nemo
    [CSVColumn] public int id;
    [CSVColumn] public string title;
    [CSVColumn] public string target_nemo;

    public int[] GetTargetNemoIDs()
    {
        string[] strIDs = target_nemo.Split('/');
        int[] intIDs = new int[strIDs.Length];
        for (int i = 0; i < strIDs.Length; i++)
        {
            intIDs[i] = int.Parse(strIDs[i]);
        }
        return intIDs;
    }
}

[System.Serializable]
public class NemoCollectAbilityInfo
{
    //id,star,out_game_type,out_game_type
    [CSVColumn] public int id;
    [CSVColumn] public int star;
    [CSVColumn] public OutGameValueDatabase.OutGameValueType out_game_type;
    [CSVColumn] public float out_game_value;


}

public class NemoCollectInfoDatabase : Database
{
    private Dictionary<int, NemoCollectInfo> nemoCollectInfoDict;
    private Dictionary<int, Dictionary<int, NemoCollectAbilityInfo>> nemoCollectAbilityInfoDict;

    public NemoCollectInfoDatabase()
    {
        nemoCollectInfoDict = new Dictionary<int, NemoCollectInfo>();
        nemoCollectAbilityInfoDict = new Dictionary<int, Dictionary<int, NemoCollectAbilityInfo>>();

        List<NemoCollectInfo> nemoCollectInfoList = TableManager.Get<NemoCollectInfo>("Table/NemoCollectInfo");
        foreach (NemoCollectInfo info in nemoCollectInfoList)
        {
            nemoCollectInfoDict.Add(info.id, info);
        }

        List<NemoCollectAbilityInfo> nemoCollectAbilityInfoList = TableManager.Get<NemoCollectAbilityInfo>("Table/NemoCollectAbilityInfo");
        foreach (NemoCollectAbilityInfo abilityInfo in nemoCollectAbilityInfoList)
        {
            if (!nemoCollectAbilityInfoDict.ContainsKey(abilityInfo.id))
            {
                nemoCollectAbilityInfoDict.Add(abilityInfo.id, new Dictionary<int, NemoCollectAbilityInfo>());
            }
            nemoCollectAbilityInfoDict[abilityInfo.id].Add(abilityInfo.star, abilityInfo);
        }
    }
    
    public int[] AllNemoCollectIDs()
    {
        return nemoCollectInfoDict.Keys.ToArray();
    }
    public NemoCollectInfo GetNemoCollectInfo(int id)
    {
        if (nemoCollectInfoDict.ContainsKey(id))
        {
            return nemoCollectInfoDict[id];
        }
        return null;
    }

    public NemoCollectAbilityInfo[] GetAllCollectAbilityInfo(int id)
    {
        return nemoCollectAbilityInfoDict[id].Values.ToArray();
    }

    public NemoCollectAbilityInfo GetNemoCollectAbilityInfo(int id, int star)
    {
        if (nemoCollectAbilityInfoDict.ContainsKey(id))
        {
            if (nemoCollectAbilityInfoDict[id].ContainsKey(star))
            {
                return nemoCollectAbilityInfoDict[id][star];
            }
        }
        return null;
    }
}
