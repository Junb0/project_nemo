using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using LitJson;
using System.Linq;
using UniRx;
using System;

public enum PvpTier
{
    Bronze = 1,
    Silver = 2,
    Gold = 3,
    Platinum = 4,
    Diamond = 5,
    Master = 6,
    Champion = 7,
}
public class PvpTierData
{
    public int id;
    public string name;
    public int requiredPersent;
    public int requiredScore;
    public (int, int)[] rewardId;
    public PvpTier tierIndex;
    public int victory_bonus;
    public int defeat_penalty;
    public int victory_coin;
    public int defeat_coin;

    public PvpTierData(int id, string name, int requiredPersent, int requiredScore, (int, int)[] rewardId, PvpTier tierIndex, int victory_bonus, int defeat_penalty, int victory_coin, int defeat_coin)
    {
        this.id = id;
        this.name = name;
        this.requiredPersent = requiredPersent;
        this.requiredScore = requiredScore;
        this.rewardId = rewardId;
        this.tierIndex = tierIndex;
        this.victory_bonus = victory_bonus;
        this.defeat_penalty = defeat_penalty;
        this.victory_coin = victory_coin;
        this.defeat_coin = defeat_coin;
    }
}
public class PvpTierDatabase : Database
{
    //Table/pvp_reward
    public Dictionary<int, PvpTierData> pvpTierDataDic = new Dictionary<int, PvpTierData>();

    public PvpTierDatabase()
    {
        LoadStatData("Table/pvp_reward");
    }
    public void LoadStatData(string tableName)
    {
        DateTime date = BackEndManager.Instance.GetCurrentServerTime();
        var table = ReadResource(tableName);

        for (int i = 0; i < table.Count; ++i)
        {
            int id = GetInt(table[i], "id");
            // int level = GetInt(table[i], "level");
            string name = GetString(table[i], "name");
            int requiredPersent = GetInt(table[i], "persent");
            int requiredScore = GetInt(table[i], "cutscore");
            string rewardId = GetString(table[i], "reward");
            PvpTier tierIndex = (PvpTier)GetInt(table[i], "tier");
            int victory_bonus = GetInt(table[i], "victory_bonus");
            int defeat_penalty = GetInt(table[i], "defeat_penalty");
            int victory_coin = GetInt(table[i], "victory_coin");
            int defeat_coin = GetInt(table[i], "defeat_coin");
            (int, int)[] rewardIds = rewardId.Split('/')
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Split('-'))
                .Select(s => (int.Parse(s[0]), int.Parse(s[1])))
                .ToArray();
            
            string rewardOnly = GetString(table[i], "reward_only_"+date.Month);
            (int, int)[] rewardOnlyIds = rewardOnly.Split('/')
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Split('-'))
                .Select(s => (int.Parse(s[0]), int.Parse(s[1])))
                .ToArray();

            rewardIds = rewardIds.Concat(rewardOnlyIds).ToArray();

            PvpTierData pvpTierData = new PvpTierData(id, name, requiredPersent, requiredScore, rewardIds, tierIndex, victory_bonus, defeat_penalty, victory_coin, defeat_coin);
            pvpTierDataDic.Add(id, pvpTierData);
        }
    }
    /*public PvpTierData GetTierDataByRating(int rating)
    {
        PvpTierData tierData = pvpTierDataDic[0];
        foreach (var data in pvpTierDataDic.Values)
        {
            if (data.requiredScore <= rating)
            {
                tierData = data;
            }
        }
        return tierData;
    }*/

    public static string GetPvpTeirText(PvpTier pvpTier)
    {
        switch (pvpTier)
        {
            case PvpTier.Bronze:
                return "브론즈";
            case PvpTier.Silver:
                return "실버";
            case PvpTier.Gold:
                return "골드";
            case PvpTier.Platinum:
                return "플래티넘";
            case PvpTier.Diamond:
                return "다이아몬드";
            case PvpTier.Master:
                return "마스터";
            case PvpTier.Champion:
                return "챔피언";
            default:
                return "브론즈";
        }
    }
    
    public string GetPvpTeirTextToId(int tierId)
    {
        if (pvpTierDataDic.TryGetValue(tierId, out PvpTierData tierData))
        {
            return GetPvpTeirText(tierData.tierIndex);
        }
        return "브론즈";
    }
}