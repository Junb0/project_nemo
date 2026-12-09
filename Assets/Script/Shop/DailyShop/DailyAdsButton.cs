using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using Zenject;

public class DailyAdsButton : DailyShopButton
{
    [Inject] private DailyAdsGoods[] dailyAdsGoods;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private string key = "GoldAdsGoods";
    [SerializeField] private TextMeshProUGUI adsCountText;
    private DailyAdsGoods target;
    public void Start()
    {
        target = System.Array.Find(dailyAdsGoods, x => x.Key == key);
        base.SetInfoBase(target.ShopElementInfo);

        SetUI();
    }

    public void SetUI()
    {
        Debug.Log("SetUI: " + target.GetCount);
        if(target.GetCount == 0)
        {
            adsCountText.text = "무료";
        }
        else
        {
            adsCountText.text = string.Format("광고 {0}/{1}", target.GetCount - 1, target.MaxAdsCount);
        }
        
        SetIsPurchased(target.GetCount >= 1 + target.MaxAdsCount);
    }

    public void OnClickPurchase()
    {
        if(target.GetCount >= 1 + target.MaxAdsCount)
        {
            return;
        }
        List<ItemArgs> itemArgs = new List<ItemArgs>();

        if(target.GetCount > 0)
        {
            AdjustManager.Instance.ShowAds(() => { 
                itemArgs.Add(target.DoPurchase()); 
                SetUI();

                ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                itemRewardPopup.SetReward(itemArgs);
                

                }, "daily_ads_purchase");
        }
        else
        {
            itemArgs.Add(target.DoPurchase());
            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(itemArgs);
        }
        SetUI();
    }
}
