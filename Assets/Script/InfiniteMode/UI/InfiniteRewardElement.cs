using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InfiniteRewardElement : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private ItemIconUI itemIconUI;
    [SerializeField] private Button claimButton;
    [SerializeField] private GameObject claimedMark;
    [SerializeField] private GameObject lockedMark;

    public void Initialize(InfinitieModeSystem.RewardData rewardData, bool isClaimed, bool isAvailable, Action onClaim)
    {
        waveText.text = string.Format("{0} 웨이브", rewardData.wave);
        itemIconUI.SetItem(rewardData.item_id, rewardData.item_count);

        claimedMark.SetActive(isClaimed);
        lockedMark.SetActive(!isClaimed && !isAvailable);
        claimButton.gameObject.SetActive(!isClaimed && isAvailable);

        claimButton.onClick.RemoveAllListeners();
        claimButton.onClick.AddListener(() => onClaim?.Invoke());
    }
}
