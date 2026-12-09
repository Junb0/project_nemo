using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class LabTreeInfoDatabase : Database
{
    public class LabTreeInfo
    {
        public int labTreeId;
        public int labTreeMaxLevel;
        public string name;
        public LabTreeLevelData[] labTreeLevelDatas;
        public OutGameValueDatabase.OutGameValueType outGameValueType;
        public Dictionary<int, int> labTreePrerequisites;
    
        public LabTreeLevelData GetLabTreeLevelData(int level)
        {
            for(int i = 0; i < labTreeLevelDatas.Length; ++i)
            {
                if(labTreeLevelDatas[i].labTreeLevel == level)
                {
                    return labTreeLevelDatas[i];
                }
            }

            return new LabTreeLevelData();
        }
    }

    public class LabTreeLevelData
    {
        public int labTreeLevel;
        public int labTreeCost;
        public float labTreeStatValue;
    }

    private Dictionary<int, LabTreeInfo> labTreeInfos = new Dictionary<int, LabTreeInfo>();

    public LabTreeInfoDatabase()
    {
        LoadLabTreeInfo();
    }

    public int GetMaxTotalLevel()
    {
        int maxTotalLevel = 0;
        foreach(var labTreeInfo in labTreeInfos.Values)
        {
            maxTotalLevel += labTreeInfo.labTreeMaxLevel;
        }
        return maxTotalLevel;
    }

    public static string GetNodeIconKey(OutGameValueDatabase.OutGameValueType labNodeType)
    {
        return "Image/LabTree/" + labNodeType.ToString();
    }

    public int GetLabTreeCost(int labTreeId, int level)
    {
        return labTreeInfos[labTreeId].GetLabTreeLevelData(level).labTreeCost;
    }

    public LabTreeInfo GetLabTreeInfo(int labTreeId)
    {
        if(labTreeInfos.ContainsKey(labTreeId))
        {
            return labTreeInfos[labTreeId];
        }
        return new LabTreeInfo();
    }

    public int GetLabTreeMaxLevel(int labTreeId)
    {
        return labTreeInfos[labTreeId].labTreeMaxLevel;
    }

    public Dictionary<int, int> GetLabTreePrerequisites(int labTreeId)
    {
        return labTreeInfos[labTreeId].labTreePrerequisites;
    }

    public int[] GetLapTreeIds()
    {
        return labTreeInfos.Keys.ToArray();
    }

    public void LoadLabTreeInfo()
    {
        // 스팀판은 12노드 표(docs/steam/PLAN.md 2-9)
        var table = ReadResource(SteamMode.Enabled ? SteamLab.TABLE : "Table/lab_tree_info");

        for (int i = 0; i < table.Count; ++i)
        {
            LabTreeInfo labTreeInfo = new LabTreeInfo();
            labTreeInfo.labTreeId = GetInt(table[i], "id");
            labTreeInfo.labTreeMaxLevel = GetInt(table[i], "max_level");
            labTreeInfo.name = GetString(table[i], "name");

            string value = GetString(table[i], "value");
            string[] valueDivide = value.Split("|");
            string cost = GetString(table[i], "level_up_cost");
            string[] costDivide = cost.Split(",");

            labTreeInfo.labTreeLevelDatas = new LabTreeLevelData[valueDivide.Length];
            for (int j = 0; j < valueDivide.Length; ++j)
            {
                labTreeInfo.labTreeLevelDatas[j] = new LabTreeLevelData();
                labTreeInfo.labTreeLevelDatas[j].labTreeLevel = j + 1;
                float.TryParse(valueDivide[j], out labTreeInfo.labTreeLevelDatas[j].labTreeStatValue);
                if(costDivide.Length > j)
                {
                    int.TryParse(costDivide[j], out labTreeInfo.labTreeLevelDatas[j].labTreeCost);
                }
                else
                {
                    int.TryParse(costDivide[0], out labTreeInfo.labTreeLevelDatas[j].labTreeCost);
                }
            }

            labTreeInfo.labTreePrerequisites = new Dictionary<int, int>();
            labTreeInfo.outGameValueType
                 = (OutGameValueDatabase.OutGameValueType)System.Enum.Parse(typeof(OutGameValueDatabase.OutGameValueType), GetString(table[i], "type"));

            string labTreePrerequisites = GetString(table[i], "prerequisites");
            if(!string.IsNullOrEmpty(labTreePrerequisites))
            {
                string[] prerequisitesDivide = GetString(table[i], "prerequisites").Split(',');
                for (int j = 0; j < prerequisitesDivide.Length; ++j)
                {
                    string[] labTreePrerequisite = prerequisitesDivide[j].Split(':');
                    labTreeInfo.labTreePrerequisites.Add(int.Parse(labTreePrerequisite[0]), int.Parse(labTreePrerequisite[1]));
                }
            }

            labTreeInfos.Add(labTreeInfo.labTreeId, labTreeInfo);
        }
    }
}
