using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class OneYearCakeAttendanceElement : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dayText;
    [SerializeField] private Button claimButton;
    [SerializeField] private GameObject claimedOverlay;
    [SerializeField] private ItemIconUI itemIconUI;

    private int day;
    private ItemArgs reward;

    public void Init(int day, ItemArgs reward, bool isClaimed, System.Action<int> onClaim)
    {
        this.day = day;
        this.reward = reward;

        dayText.text = $"Day {day}";
        itemIconUI.SetItem(reward);

        claimButton.interactable = !isClaimed;
        claimedOverlay.SetActive(isClaimed);

        claimButton.onClick.RemoveAllListeners();
        claimButton.onClick.AddListener(() => onClaim?.Invoke(day));
    }

    public void SetCanClaim(bool canClaim)
    {
        claimButton.interactable = canClaim;
    }
}