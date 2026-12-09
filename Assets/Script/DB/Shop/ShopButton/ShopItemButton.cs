using TMPro;
using UnityEngine;
using Zenject;
using System.Collections.Generic;
using UnityEngine.UI;
using UniRx;

public class ShopItemButton : MonoBehaviour
{
    [Inject] private ShopItemSystem shopItemSystem;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private Button purchaseButton;

    [SerializeField] private ItemIconUI[] itemIconUIs;
    public ItemIconUI[] GetItemIconUIs() { return itemIconUIs; }
    [SerializeField] private ItemIconUI soloItemIconUI;
    [SerializeField] private ItemIconUI costIconUI;

    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI leftText;
    [SerializeField] private TextMeshProUGUI efficacyText;

    [SerializeField] private GameObject soloItemIconObject;
    [SerializeField] private GameObject multipleItemIconObject;

    [SerializeField] private GameObject[] soldOutObjects;

    [SerializeField] private string shopItemId;

    public void Start()
    {
        List<ItemArgs> rewardItems = shopItemSystem.GetShopItemElements(shopItemId);

        ShopItemData shopItemData = shopItemSystem.GetShopItemData(shopItemId);

        bool isSoloItem = rewardItems.Count == 1;

        soloItemIconObject.SetActive(isSoloItem);
        multipleItemIconObject.SetActive(!isSoloItem);

        if (isSoloItem)
        {
            soloItemIconUI.SetItem(rewardItems[0]);
        }
        else
        {
            for (int i = 0; i < itemIconUIs.Length; i++)
            {
                if (i < rewardItems.Count)
                {
                    itemIconUIs[i].gameObject.SetActive(true);
                    itemIconUIs[i].SetItem(rewardItems[i]);
                }
                else
                {
                    itemIconUIs[i].gameObject.SetActive(false);
                }
            }
        }

        if(titleText != null && shopItemData != null)
            titleText.text = shopItemData.package_name;

        SetCostUI();
        SetLeftText();

        purchaseButton.onClick.AddListener(OnClickButton);

        shopItemSystem.OnPurchaseShopItem.Subscribe(id =>
        {
            if (id == shopItemId)
            {
                SetLeftText();
            }
        }).AddTo(this);
        if(efficacyText != null)
        {
            if(shopItemData.efficiency == 0)
            {
                efficacyText.gameObject.SetActive(false);
            }
            else
            {
                efficacyText.gameObject.SetActive(true);
                efficacyText.text = shopItemData.efficiency + "% 효율!";
            }
        }
    }

    public void SetShopItemId(string shopItemId)
    {
        this.shopItemId = shopItemId;
        List<ItemArgs> rewardItems = shopItemSystem.GetShopItemElements(shopItemId);

        ShopItemData shopItemData = shopItemSystem.GetShopItemData(shopItemId);

        bool isSoloItem = rewardItems.Count == 1;

        soloItemIconObject.SetActive(isSoloItem);
        multipleItemIconObject.SetActive(!isSoloItem);

        titleText.text = shopItemData.package_name;
        if (isSoloItem)
        {
            soloItemIconUI.SetItem(rewardItems[0]);
        }
        else
        {
            for (int i = 0; i < itemIconUIs.Length; i++)
            {
                if (i < rewardItems.Count)
                {
                    itemIconUIs[i].gameObject.SetActive(true);
                    itemIconUIs[i].SetItem(rewardItems[i]);
                }
                else
                {
                    itemIconUIs[i].gameObject.SetActive(false);
                }
            }
        }
        if(efficacyText != null)
        {
            if(shopItemData.efficiency == 0)
            {
                efficacyText.gameObject.SetActive(false);
            }
            else
            {
                efficacyText.gameObject.SetActive(true);
                efficacyText.text = shopItemData.efficiency + "% 효율!";
            }
        }
        SetCostUI();
        SetLeftText();

    }

    public void UpdateSoldOutUI()
    {
        int leftCount = shopItemSystem.GetLeftCount(shopItemId);
        bool isSoldOut = leftCount <= 0 && !shopItemSystem.IsAlwaysAvailable(shopItemId);

        foreach (var obj in soldOutObjects)
        {
            obj.SetActive(isSoldOut);
        }
    }

    public void SetCostUI()
    {
        List<ItemArgs> costItems = shopItemSystem.GetCost(shopItemId);
        if (costItems.Count > 0)
        {
            costIconUI.SetItem(costItems[0]);
            costText.text = costItems[0].value.ToString("N0");
        }
    }

    public void SetLeftText()
    {
        int leftCount = shopItemSystem.GetLeftCount(shopItemId);

        // gameObject.SetActive(leftCount > 0 || shopItemSystem.IsAlwaysAvailable(shopItemId));
        UpdateSoldOutUI();

        int currentCount = shopItemSystem.GetCurrentClaimCount(shopItemId);
        ShopItemData shopItemData = shopItemSystem.GetShopItemData(shopItemId);
        leftText.gameObject.SetActive(shopItemData.buyLimit > 0);

        string restoreTime = "";

        switch(shopItemData.buyLimitReset)
        {
            case BuyLimitResetType.Daily:
                restoreTime = "일일";
                break;
            case BuyLimitResetType.Weekly:
                restoreTime = "주간";
                break;
            case BuyLimitResetType.Monthly:
                restoreTime = "월간";
                break;
            case BuyLimitResetType.None:
                restoreTime = "최초";
                break;
        }

        if(restoreTime == "")
        {
            leftText.text = $"{leftCount}/{shopItemData.buyLimit}";
        }
        else
        {
            leftText.text = $"{restoreTime}\n({leftCount}/{shopItemData.buyLimit})";
        }
    }

    public void OnClickButton()
    {
        GameObject purchase = popupAgent.PushPopup("Popup/ShopItemPurchase");
        ShopItemPurchasePopup shopItemPurchasePopup = purchase.GetComponent<ShopItemPurchasePopup>();
        shopItemPurchasePopup.OpenPopup(shopItemId);
    }
}
