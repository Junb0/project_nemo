using TMPro;
using UnityEngine;
using Zenject;
using System.Collections.Generic;
using UnityEngine.UI;

public class ShopItemPurchasePopup : MonoBehaviour
{
    [Inject] private ShopItemSystem shopItemSystem;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private ItemIconUI[] costIconUIs;
    [SerializeField] private ItemIconUI[] topRewardItemIconUIs;
    [SerializeField] private ItemIconUI[] rewardItemIconUIs;
    [SerializeField] private TextMeshProUGUI countText;

    [SerializeField] private Button addCountButton;
    [SerializeField] private Button reduceCountButton;
    [SerializeField] private Button add10CountButton;
    [SerializeField] private Button reduce10CountButton;

    [SerializeField] private Button purchaseButton;
    [SerializeField] private Button closeButton;

    [SerializeField] private ItemCountText[] totalCostItemCountTexts;
    private int purchaseCount = 1;
    private string shopItemId;

    public void Start()
    {
        addCountButton.onClick.AddListener(SetAddCount);
        reduceCountButton.onClick.AddListener(SetReduceCount);

        purchaseButton.onClick.AddListener(OnClickPurchase);
        closeButton.onClick.AddListener(OnClickClose);

        add10CountButton.onClick.AddListener(() => SetAddCount(10));
        reduce10CountButton.onClick.AddListener(() => SetReduceCount(10));
    }

    public void OpenPopup(string id)
    {
        shopItemId = id;
        ShopItemData shopItemData = shopItemSystem.GetShopItemData(id);
        titleText.text = shopItemData.package_name;

        int getLeftCount = shopItemSystem.GetLeftCount(shopItemId);
        purchaseCount = Mathf.Min(1, getLeftCount);
        SetCount(purchaseCount);

        List<ItemArgs> costItems = shopItemSystem.GetCost(shopItemId, purchaseCount);

        for (int i = 0; i < totalCostItemCountTexts.Length; i++)
        {
            if (i < costItems.Count)
            {
                totalCostItemCountTexts[i].gameObject.SetActive(true);
                totalCostItemCountTexts[i].SetItem(costItems[i].id);
            }
            else
            {
                totalCostItemCountTexts[i].gameObject.SetActive(false);
            }
        }

        SetDescription();
    }

    public void SetDescription()
    {
        List<ItemArgs> costItems = shopItemSystem.GetCost(shopItemId, purchaseCount);
        List<ItemArgs> rewardItems = shopItemSystem.GetShopItemElements(shopItemId, purchaseCount);

        ItemInfoDatabase itemInfoDatabase = DatabaseCenter.Get<ItemInfoDatabase>();
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();  
        string description = "";

        string costs = "";
        string rewards = "";

        for(int i = 0; i < costItems.Count; i++)
        {
            var itemData = itemInfoDatabase.GetItemData(costItems[i].id);
            costs += $"{itemData.name}";

            if(i < costItems.Count - 1)
            {
                costs += ", ";
            }
        }

        for(int i = 0; i < rewardItems.Count; i++)
        {
            if(rewardItems[i].id >= 5000 && rewardItems[i].id < 6000)
            {
                var equipmentData = equipmentInfoDatabase.GetEquipmentInfo(rewardItems[i].id);
                rewards += $"{equipmentData.name}";
            }
            else
            {
                var itemData = itemInfoDatabase.GetItemData(rewardItems[i].id);
                rewards += $"{itemData.name}";
            }

            if(i < rewardItems.Count - 1)
            {
                rewards += ", ";
            }
        }

        description = costs + " 사용하여 " + rewards + " 획득합니다.";
        descriptionText.text = description;
    }

    public void SetCount(int count)
    {
        purchaseCount = count;
        int getLeftCount = shopItemSystem.GetLeftCount(shopItemId);

        bool IsAlwaysAvailable = shopItemSystem.IsAlwaysAvailable(shopItemId);

        if(!IsAlwaysAvailable)
        {
            countText.text = $"{purchaseCount} / {getLeftCount}";
        }
        else
        {
            countText.text = $"{purchaseCount}";
        }
        SetPurchase(purchaseCount);

        if(!IsAlwaysAvailable && getLeftCount == 0)
        {
            purchaseButton.interactable = false;
        }
        if(IsAlwaysAvailable)
        {
            purchaseButton.interactable = purchaseCount > 0;
        }
        else
        {
            purchaseButton.interactable = (purchaseCount <= getLeftCount && purchaseCount > 0);
        }
    }

    public void SetAddCount()
    {
        bool IsAlwaysAvailable = shopItemSystem.IsAlwaysAvailable(shopItemId);

        if(IsAlwaysAvailable)
        {
            SetCount(purchaseCount + 1);
        }

        int getLeftCount = shopItemSystem.GetLeftCount(shopItemId);
        if(purchaseCount >= getLeftCount)
            return;

        SetCount(purchaseCount + 1);
    }

    public void SetReduceCount()
    {
        if(purchaseCount <= 1)
            return;

        SetCount(purchaseCount - 1);
    }

    public void SetAddCount(int count)
    {
        bool IsAlwaysAvailable = shopItemSystem.IsAlwaysAvailable(shopItemId);

        int addCount = purchaseCount + count;

        int maxCount = 0;

        if(IsAlwaysAvailable)
        {
            maxCount = 100;
        }
        else
        {
            maxCount = shopItemSystem.GetLeftCount(shopItemId);
        }
        if(addCount > maxCount)
        {
            addCount = maxCount;
        }
        SetCount(addCount);
    }
    
    public void SetReduceCount(int count)
    {
        int reduceCount = purchaseCount - count;

        if(reduceCount < 1)
        {
            reduceCount = 1;
        }
        SetCount(reduceCount);
    }

    public void SetPurchase(int count)
    {
        ShopItemData shopItemData = shopItemSystem.GetShopItemData(shopItemId);

        List<ItemArgs> rewardItems = shopItemSystem.GetShopItemElements(shopItemId, count);
        List<ItemArgs> costItems = shopItemSystem.GetCost(shopItemId, count);
        
        for (int i = 0; i < rewardItemIconUIs.Length; i++)
        {
            if (i < rewardItems.Count)
            {
                rewardItemIconUIs[i].gameObject.SetActive(true);
                rewardItemIconUIs[i].SetItem(rewardItems[i]);
            }
            else
            {
                rewardItemIconUIs[i].gameObject.SetActive(false);
            }
        }

        for(int i = 0; i < topRewardItemIconUIs.Length; i++)
        {
            if (i < rewardItems.Count)
            {
                topRewardItemIconUIs[i].gameObject.SetActive(true);
                topRewardItemIconUIs[i].SetItem(rewardItems[i]);
            }
            else
            {
                topRewardItemIconUIs[i].gameObject.SetActive(false);
            }
        }

        for (int i = 0; i < costIconUIs.Length; i++)
        {
            if (i < costItems.Count)
            {
                costIconUIs[i].gameObject.SetActive(true);
                costIconUIs[i].SetItem(costItems[i]);
            }
            else
            {
                costIconUIs[i].gameObject.SetActive(false);
            }
        }
    }

    public void OnClickPurchase()
    {
        bool isEnoughCost = shopItemSystem.IsEnoughCost(shopItemId, purchaseCount);

        if(!isEnoughCost)
        {
            List<ItemArgs> deficitItems = shopItemSystem.GetDeficientCost(shopItemId, purchaseCount);
            int rubyDeficit = 0;

            for(int i = 0; i < deficitItems.Count; i++)
            {
                if(deficitItems[i].id == 28)
                {
                    rubyDeficit = (int)deficitItems[i].value;
                    break;
                }
            }
            if(rubyDeficit == 0)
            {
                popupAgent.ShowYesOrNo("아이템이 부족합니다.", null, null).SetNoButtonActive(false);
                return;
            }
            else
            {
                popupAgent.PushPopup("Popup/RubyPastPurchasePopup").GetComponent<RubyPastPurchasePopup>().OpenPopup(rubyDeficit);
                return;
            }
        }

        List<ItemArgs> rewardedItems = shopItemSystem.PurchaseItem(shopItemId, purchaseCount);
        BackEndSaveWaiter.Instance.WaitCall(() =>
        {
            popupAgent.ClosePopup();
            if (rewardedItems != null)
            {
                ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                itemRewardPopup.SetReward(rewardedItems);
            }
            else
            {

            }
        });

    }

    public void OnClickClose()
    {
        popupAgent.ClosePopup();
    }
}
