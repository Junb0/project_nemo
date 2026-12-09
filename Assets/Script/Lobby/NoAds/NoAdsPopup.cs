
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Purchasing;
using Zenject;
public class NoAdsPopup : MonoBehaviour
{
    // Start is c
    [Inject] private PurchaseFactory purchaseFactory;
    [Inject] private IAPManager iAPManager;
    [Inject] private NoAdsSystem noAdsSystem;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private GameObject exturnalPurchaseBubble;
    [SerializeField] private string productID;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI leftTimeText;
    [SerializeField] private ItemIconUI[] itemIconUIs;

    public void Start()
    {
        Product product = iAPManager.GetProduct(productID);

        costText.text = "₩" + product.metadata.localizedPrice.ToString();
        List<ItemArgs> itemArgs = purchaseFactory.GetRewardItems(productID);
        if (itemArgs == null)
        {
            Debug.Log("No reward items found for product ID: " + productID);
            return;
        }
        for (int i = 0; i < itemIconUIs.Length; ++i)
        {
            if (i < itemArgs.Count)
            {
                itemIconUIs[i].gameObject.SetActive(true);
                itemIconUIs[i].SetItem(itemArgs[i]);
            }
            else
            {
                itemIconUIs[i].gameObject.SetActive(false);
            }
        }
    }

    public void Update()
    {
        // if (noAdsSystem.IsNoAds())
        // {
        //     System.DateTime endTime = noAdsSystem.GetNoAdsEndTime();
        //     System.TimeSpan timeLeft = endTime - BackEndManager.Instance.GetCurrentServerTime();
        //     if (timeLeft.TotalSeconds > 0)
        //     {
        //         leftTimeText.text = "D-" + ((int)timeLeft.TotalDays).ToString();
        //     }
        //     else
        //     {
        //         leftTimeText.text = "D-0";
        //     }
        //     exturnalPurchaseBubble.SetActive(true);
        // }
        // else
        // {
        //     leftTimeText.text = "비활성화";
        //     exturnalPurchaseBubble.SetActive(false);
        // }   
    }

    public void OnClick()
    {
        iAPManager.BuyProduct(productID, (args) =>
        {
            // OnClaim();
        },
        () =>
        {
        });
    }

    public void OnClaim()
    {
        List<ItemArgs> itemArgs = purchaseFactory.GetRewardItems(productID);
        if (itemArgs == null)
        {
            Debug.Log("No reward items found for product ID: " + productID);
            return;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(itemArgs);

        // noAdsSystem.PurchaseNoAds();

        SaveDataManager.Instance.Save();

        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(itemArgs);

    }
}
