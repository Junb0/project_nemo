using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class SeasonPassMissionInfoDatabase : Database
{
    public enum MissionType
    {
        StageClear,
        Join,
        NormalGacha,
        DungeonEnter,
        DungeonClear
    }

    public class SeasonPassMissionInfoData
    {
        public int id;
        public MissionType missionType;
        public string name;
        public int seasonPassId;
        public int count;
        public int reward;
        public bool isPayMission;
    }

    public Dictionary<int, Dictionary<int, SeasonPassMissionInfoData>> seasonPassMissionInfoDataDic
        = new Dictionary<int, Dictionary<int, SeasonPassMissionInfoData>>();

    public SeasonPassMissionInfoDatabase()
    {
        LoadPassMission(1);
    }

    public SeasonPassMissionInfoData GetSeasonPassMissionInfo(int passID, int missionID)
    {
        return seasonPassMissionInfoDataDic[passID][missionID];
    }

    public void LoadPassMission(int passID)
    {
        var table = ReadResource("Table/season_mission_" + passID);

        seasonPassMissionInfoDataDic.Add(passID, new Dictionary<int, SeasonPassMissionInfoData>());

        foreach(var row in table)
        {
            SeasonPassMissionInfoData seasonPassMissionInfoData = new SeasonPassMissionInfoData();
            seasonPassMissionInfoData.id = GetInt(row, "id");
            seasonPassMissionInfoData.missionType = (MissionType)Enum.Parse(typeof(MissionType), GetString(row, "mission_type"));
            seasonPassMissionInfoData.name = GetString(row, "name");
            seasonPassMissionInfoData.seasonPassId = 1;
            seasonPassMissionInfoData.count = GetInt(row, "max_count");
            seasonPassMissionInfoData.reward = GetInt(row, "reward");
            seasonPassMissionInfoData.isPayMission = GetString(row, "is_pay_mission") == "TRUE" ? true : false;

            seasonPassMissionInfoDataDic[passID].Add(seasonPassMissionInfoData.id, seasonPassMissionInfoData);
        }
    }
}
