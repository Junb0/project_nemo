using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeasonPassMissionButton : MonoBehaviour
{
    private int missionId;
    private int missionType;
    private int missionValue;
    private int missionRewardPoint;

    public void SetMissionButton(int id, int type, int value, int rewardPoint)
    {
        missionId = id;
        missionType = type;
        missionValue = value;
        missionRewardPoint = rewardPoint;
    }

    public void OnClear()
    {
        
    }
}
