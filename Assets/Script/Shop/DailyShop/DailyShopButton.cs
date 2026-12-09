using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;
using Zenject;

public class DailyShopButton : MonoBehaviour
{
    private int index;
    private DailyShopInfoDatabase dailyShopInfoDatabase;
    private DailyShopElementInfo dailyShopElementInfo;
    [SerializeField] private ItemIconUI itemIconUI;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private CostText costText;

    [SerializeField] private GameObject purchasedObject;

    [SerializeField] private GameObject tagObject;
    [SerializeField] private TextMeshProUGUI tagText;

    public Subject<int> OnClickSubject = new Subject<int>();

    public void Awake()
    {
        dailyShopInfoDatabase = DatabaseCenter.Get<DailyShopInfoDatabase>();
    }

    public void SetIndex(int index)
    {
        this.index = index;
    }

    public void SetInfoData(DailyShopElementInfo dailyShopElementInfo)
    {
        this.dailyShopElementInfo = dailyShopElementInfo;

        SetInfoBase(dailyShopElementInfo);
        tagObject.SetActive(!string.IsNullOrEmpty(dailyShopElementInfo.tagText));
        tagText.text = dailyShopElementInfo.tagText;
    }

    public void SetInfoBase(ShopElementInfo shopElementInfo)
    {
        ItemInfoDatabase itemInfoDatabase = DatabaseCenter.Get<ItemInfoDatabase>();
        ItemInfoDatabase.ItemData itemData = itemInfoDatabase.GetItemData(shopElementInfo.itemType);
        costText.SetCost(shopElementInfo.priceType, shopElementInfo.priceCount);
        titleText.text = shopElementInfo.name;
        itemIconUI.SetItem(shopElementInfo.itemType, shopElementInfo.itemCount);
        // costText.text = dailyShopElementInfo.priceCount.ToString();
    }

    public void OnClick()
    {
        OnClickSubject.OnNext(index);
    }

    public void SetIsPurchased(bool isPurchased)
    {
        if(isPurchased)
        {
            // costText.text = "구매완료";
        }

        purchasedObject.SetActive(isPurchased);
    }
}
