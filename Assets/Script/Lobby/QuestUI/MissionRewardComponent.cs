using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class MissionRewardComponent : MonoBehaviour
{
    [SerializeField] private Image chestIcon;
    [SerializeField] private GameObject claimableChest;
    [SerializeField] private Sprite closedChest;
    [SerializeField] private Sprite openChest;
    [SerializeField] private TextMeshProUGUI rewardText;

    [SerializeField] private Button button;

    [SerializeField] private ItemIconUI itemIconUI;
    [SerializeField] private GameObject rewardPreview;

    private ResetPeriod _resetPeriod;
    private PeriodicQuestReward _reward;
    
    public void Initialize(PeriodicQuestReward reward, UnityAction<PeriodicQuestReward> clickAction)
    {
        _reward = reward;
        rewardText.text = reward.requiredPoint.ToString();
        
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            clickAction(reward);
            OpenReward();
        });

        itemIconUI.SetItem(reward.Reward);

        UpdateUI();
    }

    private void UpdateUI()
    {
        claimableChest.SetActive(_reward.RewardState == PeriodicQuestReward.State.Claimable);
        chestIcon.gameObject.SetActive(_reward.RewardState != PeriodicQuestReward.State.Claimable);

        chestIcon.sprite = _reward.RewardState == PeriodicQuestReward.State.Claimed ? openChest : closedChest;
    }

    public void OpenReward()
    {
        if (_reward.RewardState != PeriodicQuestReward.State.Claimable)
        {
            // Open reward preview
            rewardPreview.SetActive(true);
            itemIconUI.SetItem(_reward.Reward);
        }
    }

    public void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            if (rewardPreview.activeSelf)
            {
                rewardPreview.SetActive(false);
            }
        }   
    }
}