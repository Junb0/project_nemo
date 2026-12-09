using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using LitJson;
using System.Linq;
using UniRx;

[DatabaseDependency(typeof(SeasonPassMissionInfoDatabase))]
public class SeasonPassMissionDB : WritableDatabase
{
    [System.Serializable]
    public class SeasonPassMissionData
    {
        public int id;
        public int count = 0;
        public bool isReward = false;
    }

    [System.Serializable]
    public class SaveData
    {
        public Dictionary<int, Dictionary<int, SeasonPassMissionData>> seasonPassMissionDataDic = new Dictionary<int, Dictionary<int, SeasonPassMissionData>>();
    }

    public SaveData saveData;

    public Subject<SeasonPassMissionInfoDatabase.MissionType> OnAddMissionCountSubject = new Subject<SeasonPassMissionInfoDatabase.MissionType>();


    public SeasonPassMissionDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("SeasonPassMissionDB");
    }

    public SeasonPassMissionData GetMissionData(int passID, int missionId)
    {
        if(saveData.seasonPassMissionDataDic[passID].ContainsKey(missionId) == false)
        {
            return null;
        }

        return saveData.seasonPassMissionDataDic[passID][missionId];
    }

    public bool IsRewarded(int passID, int missionId)
    {
        if(saveData.seasonPassMissionDataDic[passID].ContainsKey(missionId) == false)
        {
            return true;
        }
        return saveData.seasonPassMissionDataDic[passID][missionId].isReward;
    }

    public void SetReward(int passID, int missionId)
    {
        saveData.seasonPassMissionDataDic[passID][missionId].isReward = true;
    }

    public void AddMissionCount(int passID, SeasonPassMissionInfoDatabase.MissionType missionType, int count)
    {
        SeasonPassMissionInfoDatabase seasonPassMissionInfoDatabase = DatabaseCenter.Get<SeasonPassMissionInfoDatabase>();
        Dictionary<int, SeasonPassMissionData> data = saveData.seasonPassMissionDataDic[passID];
        int[] keys = data.Keys.ToArray();

        

        SeasonPassMissionData[] targetTypeData = data.Select(x => x.Value)
        .Where(x => 
        {
            SeasonPassMissionInfoDatabase.SeasonPassMissionInfoData infoData = seasonPassMissionInfoDatabase.GetSeasonPassMissionInfo(passID, x.id);
            return infoData.missionType == missionType;
        })
        .ToArray();
        
        Param newParam = new Param();
        
        for(int i = 0; i < targetTypeData.Length; ++i)
        {
            targetTypeData[i].count += count;
        }

        OnAddMissionCountSubject.OnNext(missionType);
    }


    public override void Load()
    {
    }

    public override void Save()
    {
        
    }
}
