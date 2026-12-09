using UnityEngine;
using Zenject;
using System.Collections.Generic;
using System.Linq;
using UniRx;

public class NemoLandAttendancePopup : MonoBehaviour
{
    [SerializeField] private NemoLandAttendanceElement[] attendanceElements;

    [Inject] private NemoLandSystem nemoLandSystem;
    [Inject] private PopupAgent popupAgent;

    public void Start()
    {
        var reward = nemoLandSystem.AttendanceSystem.Rewards;
        
        var values = reward.Values.ToArray();
        for(int i = 0; i < attendanceElements.Length; ++i)
        {
            attendanceElements[i].SetReward(values[i]);
        }

        attendanceElements.Select((x) => x.OnClickClaimButton.Subscribe(_ => OnClickClaimButton())).ToArray();

        UpdateUI();
    }

    public void OnClickClaimButton()
    {
        var claimedItems = nemoLandSystem.AttendanceSystem.ClaimReward();

        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(claimedItems);

        UpdateUI();
    }

    private void UpdateUI()
    {
        for(int i = 0; i < attendanceElements.Length; ++i)
        {
            attendanceElements[i].SetClaimed(nemoLandSystem.AttendanceSystem.IsClaimed(attendanceElements[i].RewardData.day));
            attendanceElements[i].SetClaimable(nemoLandSystem.AttendanceSystem.IsClaimable(attendanceElements[i].RewardData.day));
        }
    }
}
