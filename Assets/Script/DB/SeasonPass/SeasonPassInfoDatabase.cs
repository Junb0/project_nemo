using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeasonPassInfoDatabase : Database
{
    public struct SeasonPassElemental
    {
        public int index;
        public int rewardIndex;
        public int rewardCount;
        public int payRewardIndex;
        public int payRewardCount;
        public int point;
    }
    
    public struct SeasonPassInfo
    {
        public int id;
        public string name;
        public int maxPoint;
    }

    public static int PASS_ID_TEST = 1;

    private Dictionary<int, SeasonPassElemental[]> seasonPassRewardData = new Dictionary<int, SeasonPassElemental[]>();
    private Dictionary<int, SeasonPassInfo> seasonPassInfoData = new Dictionary<int, SeasonPassInfo>();

    public SeasonPassInfoDatabase()
    {
        LoadPassReward();
        LoadPassInfo();
    }

    public SeasonPassElemental[] GetSeasonPassRewardElementals(int passId)
    {
        if(!seasonPassRewardData.ContainsKey(passId))
        {
            return new SeasonPassElemental[0];
        }
        return seasonPassRewardData[passId];
    }

    public SeasonPassInfo GetSeasonPassInfo(int passID)
    {
        if(!seasonPassInfoData.ContainsKey(passID))
        {
            return new SeasonPassInfo();
        }

        return seasonPassInfoData[passID];
    }

    public void LoadPassInfo()
    {
        var table = ReadResource("Table/season_pass_info");
        SeasonPassInfo[] seasonPassInfos = new SeasonPassInfo[table.Count];
        
        for(int i = 0; i < table.Count; ++i)
        {
            int id = GetInt(table[i], "id");   
            string name = GetString(table[i], "name");
            int maxPoint = GetInt(table[i], "max_point");

            seasonPassInfos[i] = new SeasonPassInfo()
            {
                id = id,
                name = name,
                maxPoint = maxPoint
            };
        }

        for(int i = 0; i < seasonPassInfos.Length; ++i)
        {
            seasonPassInfoData.Add(seasonPassInfos[i].id, seasonPassInfos[i]);
        }
    }

    public void LoadPassReward()
    {
        var table = ReadResource("Table/pass_info_" + PASS_ID_TEST.ToString());
        SeasonPassElemental[] seasonPassElementals = new SeasonPassElemental[table.Count];
        
        for(int i = 0; i < table.Count; ++i)
        {
            int index = GetInt(table[i], "index");   
            int rewardIndex = GetInt(table[i], "reward_index");
            int rewardCount = GetInt(table[i], "reward_count");
            int payRewardIndex = GetInt(table[i], "pay_reward_index");
            int payRewardCount = GetInt(table[i], "pay_reward_count");
            int point = GetInt(table[i], "point");

            seasonPassElementals[i] = new SeasonPassElemental()
            {
                index = index,
                rewardIndex = rewardIndex,
                rewardCount = rewardCount,
                payRewardIndex = payRewardIndex,
                payRewardCount = payRewardCount,
                point = point
            };
        }

        seasonPassRewardData.Add(PASS_ID_TEST, seasonPassElementals);
    }
}
