using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NemoTypeInfoDatabase : Database
{
    public enum NemoType
    {
        Melee,
        Range,
        Dealer,
        Tank,
        Support
    }

    /*
    1    왕국
    2    정령
    3    과학
    4    악마
    5    천계
    6    차원
    7    마법
    8    야생
    9    용병
    10    우주
    */

    public enum NemoRaceType
    {
        None = 0,
        Kingdom = 1,
        Spirit = 2,
        Science = 3,
        Demon = 4,
        Heaven = 5,
        Dimension = 6,
        Magic = 7,
        Wild = 8,
        Mercenary = 9,
        Space = 10
    }
    public string[] NemoRaceTypeString =
    {
        "없음",
        "왕국",
        "정령",
        "과학",
        "악마",
        "천계",
        "차원",
        "마법",
        "야생",
        "용병",
        "우주"
    };
    public string[] NemoTypeString =
    {
        "근거리",
        "원거리",
        "딜러",
        "탱커",
        "서포터"
    };

    public class NemoTypeInfo
    {
        [CSVColumn] public int id;
        [CSVColumn] public NemoType attackType;
        [CSVColumn] public NemoType roleType;
        [CSVColumn] public int race;

        public NemoRaceType RaceType => (NemoRaceType)race;
    }

    private Dictionary<int, NemoTypeInfo> nemoTypeInfoDict = new Dictionary<int, NemoTypeInfo>();

    public NemoTypeInfoDatabase()
    {
        var data = TableManager.Get<NemoTypeInfo>("Table/NemoTypeInfo");
        foreach (var item in data)
        {
            nemoTypeInfoDict.Add(item.id, item);
        }
    }

    public NemoTypeInfo GetNemoTypeInfo(int id)
    {
        //Debug.Log(id + "Nemo ID should not be 0.");
        if (nemoTypeInfoDict.TryGetValue(id, out var info))
        {
            return info;
        }
        //Debug.LogError($"NemoTypeInfo with ID {id} not found.");
        return null;
    }

    public NemoRaceType GetNemoRaceType(int id)
    {
        if (nemoTypeInfoDict.TryGetValue(id, out var info))
        {
            return info.RaceType;
        }
        Debug.LogError($"NemoTypeInfo with ID {id} not found.");
        return NemoRaceType.None;
    }

    public string GetRaceTypeString(int id)
    {
        return NemoRaceTypeString[id];
    }
    public string GetTypeString(int id)
    {
        return NemoTypeString[id];
    }
}
