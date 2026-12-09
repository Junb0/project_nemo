using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using Zenject;
using BackEnd;

public class AnotherStoryBuringMissionElement : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private List<ItemIconUI> rewardIcons;
    [SerializeField] private Image claimedImage;
    [SerializeField] private Button claimButton;

    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite normalBackground;
    [SerializeField] private Sprite hardBackground;

    [Inject] private PopupAgent popupAgent;
    private Mission targetMission;

    public void Start()
    {
        claimButton.onClick.AddListener(OnClaim);
    }

    public void SetHard(bool isHard)
    {
        backgroundImage.sprite = isHard ? hardBackground : normalBackground;
    }

    public void SetMission(Mission mission)
    {
        this.targetMission = mission;
        titleText.text = mission.GetDescription();
        progressText.text = $"{mission.Progress}/{mission.Objective}";

        for (int i = 0; i < rewardIcons.Count; i++)
        {
            if (i < mission.Rewards.Count)
            {
                rewardIcons[i].SetItem(mission.Rewards[i]);
                rewardIcons[i].gameObject.SetActive(true);
            }
            else
            {
                rewardIcons[i].gameObject.SetActive(false);
            }
        }

        claimButton.interactable = mission.IsRewardsClaimable;
        claimedImage.gameObject.SetActive(mission.IsRewardsClaimed);
    }

    public void OnClaim()
    {
        if(targetMission.IsRewardsClaimable)
        {
            List<ItemArgs> rewards = targetMission.Claim();

            Param rewardParam = new Param();
            rewardParam.Add("mission_id", targetMission.Id);
            for (int i = 0; i < rewards.Count; i++)
            {
                rewardParam.Add("reward_id_" + i, rewards[i].id);
                rewardParam.Add("reward_amount_" + i, rewards[i].value.ToString());
            }

            BackEnd.Backend.GameLog.InsertLogV2("ASBurnLog", rewardParam);


            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(rewards);
            claimedImage.gameObject.SetActive(true);
            claimButton.interactable = false;
        
            SaveDataManager.Instance.SaveImmediately();
        }
    }
}
