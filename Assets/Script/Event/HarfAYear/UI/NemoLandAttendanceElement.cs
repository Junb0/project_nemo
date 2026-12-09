using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class NemoLandAttendanceElement : MonoBehaviour
{
    [SerializeField] private ItemIconUI[] itemIconUI;
    [SerializeField] private Image iconImage;
    [SerializeField] private Button claimButton;
    [SerializeField] private GameObject claimedMark;
    [SerializeField] private TextMeshProUGUI dayText;

    private NemoLandAttendanceSystem.NemoLandReward rewardData;
    public NemoLandAttendanceSystem.NemoLandReward RewardData
    {
        get { return rewardData; }
    }

    public Subject<Unit> OnClickClaimButton = new Subject<Unit>();

    public void Start()
    {
        claimButton.onClick.AddListener(OnClick);
    }

    public void SetReward(NemoLandAttendanceSystem.NemoLandReward reward)
    {
        rewardData = reward;
        itemIconUI[0].SetItem(reward.reward_id, reward.reward_amount);
        if(reward.reward_2_id != 0)
        {
            itemIconUI[1].SetItem(reward.reward_2_id, reward.reward_2_amount);
            itemIconUI[1].gameObject.SetActive(true);
        }
        else
        {
            itemIconUI[1].gameObject.SetActive(false);
        }
        dayText.text = reward.day.ToString() + "일차";
    }

    public void SetClaimable(bool claimable)
    {
        claimButton.interactable = claimable;
    }

    public void SetClaimed(bool claimed)
    {
        claimedMark.SetActive(claimed);
    }

    public void OnClick()
    {
        OnClickClaimButton.OnNext(Unit.Default);
    }
}
