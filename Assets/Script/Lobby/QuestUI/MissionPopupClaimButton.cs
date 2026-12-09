using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class MissionPopupClaimButton : MonoBehaviour
{
    [SerializeField] private Button allClaimButton;

    [SerializeField] private MissionsPopup missionsPopup;

    public void Start()
    {
        allClaimButton.onClick.AddListener(() =>
        {
            if (IsCanClaim())
            {
                AllClaim();
            }
        });

        allClaimButton.interactable = IsCanClaim();
        missionsPopup.OnChangeMissionType.Subscribe(_ =>
        {
            allClaimButton.interactable = IsCanClaim();
        }).AddTo(this);
    }

    public void AllClaim()
    {
        ResetPeriod resetPeriod = ParseNowResetPeriod();
        if (missionsPopup.MissionComponents.TryGetValue(missionsPopup.CurrentMissionType, out var missionComponents))
        {
            foreach (var missionComponent in missionComponents)
            {
                if (missionComponent.Mission.IsRewardsClaimable)
                {
                    missionComponent.ClaimNotPopup();
                }
            }
        }
        
        allClaimButton.interactable = IsCanClaim();
    }

    public bool IsCanClaim()
    {

        ResetPeriod resetPeriod = ParseNowResetPeriod();
        if (missionsPopup.MissionComponents.TryGetValue(missionsPopup.CurrentMissionType, out var missionComponents))
        {
            foreach (var missionComponent in missionComponents)
            {
                if (missionComponent.Mission.IsRewardsClaimable)
                {
                    return true;
                }
            }
        }

        return false;


        // var currentMissionType = missionsPopup.CurrentMissionType;
        // if (currentMissionType == MissionsPopup.MissionType.Achievements)
        // {
        //     return false;
        // }

        // ResetPeriod resetPeriod = ParseNowResetPeriod();
        // if (missionsPopup.PeriodicQuests.TryGetValue(resetPeriod, out var periodicQuest))
        // {
        //     foreach (var mission in periodicQuest.PeriodicMissions)
        //     {
        //         if (mission.Mission.IsRewardsClaimable)
        //         {
        //             return true;
        //         }
        //     }
        // }

        // return false;
    }

    public ResetPeriod ParseNowResetPeriod()
    {
        var currentMissionType = missionsPopup.CurrentMissionType;
        return currentMissionType switch
        {
            MissionsPopup.MissionType.Daily => ResetPeriod.Daily,
            MissionsPopup.MissionType.Weekly => ResetPeriod.Weekly,
            MissionsPopup.MissionType.Monthly => ResetPeriod.Monthly,
            _ => ResetPeriod.Daily
        };
    }
}
