using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Zenject;
using UnityEngine.UI;

public class LobbyLimitTimeBanner : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI leftTimeText;
    [SerializeField] private ItemIconUI[] itemIconUIs;
    [Inject] private PurchaseFactory purchaseFactory;
    [Inject] private PopupAgent popupAgent;
    [Inject] private ShopItemSystem shopItemSystem;
    private LimitTimePackage limitTimePackage;

    [SerializeField] private Image backGroundImage;
    [SerializeField] private Sprite[] bannerSprites;

    public void SetBannerIndex(int index)
    {
        backGroundImage.sprite = bannerSprites[index % bannerSprites.Length];
    }

    public void SetPackage(LimitTimePackage limitTimePackage)
    {
        this.limitTimePackage = limitTimePackage;

        titleText.text = limitTimePackage.LimitTimePackageData.name;

        if(limitTimePackage.LimitTimePackageData.is_shop_item)
        {
            List<ItemArgs> itemArgs = shopItemSystem.GetShopItemElements(limitTimePackage.LimitTimePackageData.package_id);
            for (int i = 0; i < itemIconUIs.Length; i++)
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
        else
        {
            List<ItemArgs> itemArgs = purchaseFactory.GetRewardItems(limitTimePackage.LimitTimePackageData.package_id);
            for (int i = 0; i < itemIconUIs.Length; i++)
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
    }

    public void Update()
    {
        System.TimeSpan leftTime = limitTimePackage.GetRemainingTime();
        if (leftTime.TotalSeconds <= 0)
        {
            leftTimeText.text = "00:00:00";
        }
        else
        {
            leftTimeText.text = string.Format("{0:D2}:{1:D2}:{2:D2}", (int)leftTime.TotalHours, leftTime.Minutes, leftTime.Seconds);
        }
    }

    public void OnClick()
    {
        LimitTimePackagePopup limitTimePackagePopup = popupAgent.PushPopup("Popup/LimitTimePackage").GetComponent<LimitTimePackagePopup>();
        if (limitTimePackagePopup != null)
        {
            limitTimePackagePopup.SetId(limitTimePackage.LimitTimePackageData.id);
        }
        
    }
}
