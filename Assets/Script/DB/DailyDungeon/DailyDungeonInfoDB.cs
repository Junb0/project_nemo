using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DailyDungeonInfoDB : Database
{
    public struct DailyInfo
    {
        public int level;
        public int baseHp;
        public int rewardType;
        public int rewardAmount;
    }

    private Dictionary<DailyDungeonDB.DailyDungeonType, int> lastStage = new Dictionary<DailyDungeonDB.DailyDungeonType, int>();

    private Dictionary<string, DailyInfo> DailyInfoDic = new Dictionary<string, DailyInfo>();
    public Dictionary<string, DailyInfo> GetDailyInfoDic()
    {
        return DailyInfoDic;
    }
    public DailyInfo GetDailyInfo(string id)
    {
        if (DailyInfoDic.ContainsKey(id))
        {
            return DailyInfoDic[id];
        }
        return new DailyInfo();
    }
    public DailyDungeonInfoDB()
    {
        LoadInfoData();
    }

    public void LoadInfoData()
    {
        var table1 = ReadResource("Table/Daily_info1");
        var table2 = ReadResource("Table/Daily_info2");
        var table3 = ReadResource("Table/Daily_info3");
        lastStage.Add(DailyDungeonDB.DailyDungeonType.Slime, table1.Count);
        lastStage.Add(DailyDungeonDB.DailyDungeonType.Fight, table2.Count);
        lastStage.Add(DailyDungeonDB.DailyDungeonType.Devil, table3.Count);

        for(int i = 0; i < table1.Count; ++i)
        {
            string id = "Slime_"+GetString(table1[i], "level");
            int level = GetInt(table1[i], "level");
            int baseHp = GetInt(table1[i], "baseHP");
            int rewardType = GetInt(table1[i], "reward_type");
            int rewardAmount = GetInt(table1[i], "reward_amount");

            DailyInfoDic.Add(id, new DailyInfo()
            {
                level = level,
                baseHp = baseHp,
                rewardType = rewardType,
                rewardAmount = rewardAmount
            });
        }
        for (int i = 0; i < table2.Count; ++i)
        {
            string id = "Fight_" + GetString(table2[i], "level");
            int level = GetInt(table2[i], "level");
            int baseHp = GetInt(table2[i], "baseHP");
            int rewardType = GetInt(table2[i], "reward_type");
            int rewardAmount = GetInt(table2[i], "reward_amount");

            DailyInfoDic.Add(id, new DailyInfo()
            {
                level = level,
                baseHp = baseHp,
                rewardType = rewardType,
                rewardAmount = rewardAmount
            });
        }
        for(int i = 0; i < table3.Count; ++i)
        {
            string id = "Devil_" + GetString(table3[i], "level");
            int level = GetInt(table3[i], "level");
            int baseHp = GetInt(table3[i], "baseHP");
            int rewardType = GetInt(table3[i], "reward_type");
            int rewardAmount = GetInt(table3[i], "reward_amount");

            DailyInfoDic.Add(id, new DailyInfo()
            {
                level = level,
                baseHp = baseHp,
                rewardType = rewardType,
                rewardAmount = rewardAmount
            });
        }
    }
    public int GetDungeonLastStage(DailyDungeonDB.DailyDungeonType type)
    {
        if (lastStage.ContainsKey(type))
        {
            return lastStage[type];
        }
        return 0;
    }

}
