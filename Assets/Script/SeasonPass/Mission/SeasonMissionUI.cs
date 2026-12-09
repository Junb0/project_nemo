using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SeasonMissionUI : MonoBehaviour
{
    [SerializeField] private SeasonMissionRow[] missionRows;
    [SerializeField] private SeasonPassMissionInfoDatabase.MissionType testType;

    private int passID = 0;
    public void OnTest()
    {
        SeasonPassMissionDB seasonPassMissionDB = DatabaseCenter.Get<SeasonPassMissionDB>();
        seasonPassMissionDB.AddMissionCount(passID, testType, 1);
    }

    public void SetPass(int passID)
    {
        this.passID = passID;
        SeasonPassMissionInfoDatabase seasonPassMissionInfoDatabase = DatabaseCenter.Get<SeasonPassMissionInfoDatabase>();
        Dictionary<int, SeasonPassMissionInfoDatabase.SeasonPassMissionInfoData> data = seasonPassMissionInfoDatabase.seasonPassMissionInfoDataDic[passID];
    
        SeasonPassMissionDB seasonPassMissionDB = DatabaseCenter.Get<SeasonPassMissionDB>();

        int[] keys = data.Keys.ToArray();

        for(int i = 0; i < keys.Length; ++i)
        {
            missionRows[i].gameObject.SetActive(true);
            missionRows[i].SetMissionData(passID, keys[i]);

            if(seasonPassMissionDB.IsRewarded(passID, keys[i]))
            {
                missionRows[i].transform.SetAsLastSibling();
            }
        }

        for(int i = keys.Length; i < missionRows.Length; ++i)
        {
            missionRows[i].gameObject.SetActive(false);
        }
    }
}
