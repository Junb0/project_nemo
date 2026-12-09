using TMPro;
using UnityEngine;
using Zenject;
using System.Collections.Generic;

public class JustFreeItemPackageUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private ItemIconUI[] itemIconUIs;

    [Inject] private JustFreeItemSystem justFreeItemSystem;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private string justFreeItemId;

    public void Start()
    {
        nameText.text = justFreeItemSystem.GetPackageName(justFreeItemId);

        var items = justFreeItemSystem.GetJustFreeItemElements(justFreeItemId);
        for (int i = 0; i < itemIconUIs.Length; i++)
        {
            if (i < items.Count)
            {
                itemIconUIs[i].SetItem(items[i]);
                itemIconUIs[i].gameObject.SetActive(true);
            }
            else
            {
                itemIconUIs[i].gameObject.SetActive(false);
            }
        }
        SetActiveState();
        SetName();
    }

    public void SetName()
    {
        int currentCount = justFreeItemSystem.GetCurrentClaimCount(justFreeItemId);
        int maxCount = justFreeItemSystem.GetMaxClaimCount(justFreeItemId);
        nameText.text = justFreeItemSystem.GetPackageName(justFreeItemId) + $" ({currentCount}/{maxCount})";
    }

    public void OnClickClaimButton()
    {
        if (justFreeItemSystem.IsCanGetJustFreeItem(justFreeItemId))
        {
            List<ItemArgs> claimedItems = justFreeItemSystem.ClaimJustFreeItem(justFreeItemId);
            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(claimedItems);
            SetActiveState();
            SetName();
        }
        else
        {
        }
    }

    public void SetActiveState()
    {
        bool canClaim = justFreeItemSystem.IsCanGetJustFreeItem(justFreeItemId);
        gameObject.SetActive(canClaim);
    }
}
