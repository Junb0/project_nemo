using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class NemoLandTourCycleRewardElement : MonoBehaviour
{
    [SerializeField] private ItemIconUI itemIcon;
    [SerializeField] private GameObject claimeableObject;
    [SerializeField] private TextMeshProUGUI cycleCountText;
    [SerializeField] private Button claimButton;
    [SerializeField] private GameObject claimedObject;

    public Subject<Unit> OnClickClaimButton = new Subject<Unit>();

    public void Start()
    {
        claimButton.onClick.AddListener(() =>
        {
            OnClickClaimButton.OnNext(Unit.Default);
        });
    }

    public void SetInfo(NemoLandTourSystem.CycleReward reward)
    {
        itemIcon.SetItem(reward.reward_id, reward.reward_amount);
        cycleCountText.text = $"{reward.cycle_count} 회";
    }

    public void SetClaimed()
    {
        claimeableObject.SetActive(false);
        claimButton.interactable = false;
        claimedObject.SetActive(true);
    }

    public void SetClaimable()
    {
        claimeableObject.SetActive(true);
        claimButton.interactable = true;
        claimedObject.SetActive(false);
    }

    public void SetNormal()
    {
        claimeableObject.SetActive(false);
        claimButton.interactable = false;
        claimedObject.SetActive(false);
    }
}
