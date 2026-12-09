using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class OneYearCakeAttendanceUI : MonoBehaviour
{
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private OneYearCakeAttendanceElement[] attendanceElements;
    private OneYearCakeAttendanceSystem oneYearCakeAttendanceSystem;


    public void Init(OneYearCakeAttendanceSystem attendanceSystem)
    {
        this.oneYearCakeAttendanceSystem = attendanceSystem;

        Refresh();
    }

    public void Refresh()
    {

        for (int i = 0; i < attendanceElements.Length; i++)
        {
            int day = i + 1;
            ItemArgs reward = oneYearCakeAttendanceSystem.GetRewardForDay(day);
            bool isClaimed = oneYearCakeAttendanceSystem.IsRewardClaimed(day);

            attendanceElements[i].Init(day, reward, isClaimed, OnClaimButtonClicked);

            attendanceElements[i].SetCanClaim(oneYearCakeAttendanceSystem.CanClaimReward(day));
        }
    }

    public void OnClaimButtonClicked(int day)
    {
        ItemArgs reward = oneYearCakeAttendanceSystem.ClaimReward(day);
        if (reward != null)
        {
            // Show reward popup
            // popupAgent.ShowRewardPopup(reward);
            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(new List<ItemArgs> { reward });
            Refresh(); // Refresh UI after claiming
        }
        else
        {
            Debug.LogWarning($"Reward for day {day} cannot be claimed.");
        }
    }
}