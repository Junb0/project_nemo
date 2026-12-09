using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using Zenject;
using UniRx;
using UnityEngine.UI;
public class LimitTimePackagePopup : MonoBehaviour
{
    private int id;
    [SerializeField] private TextMeshProUGUI leftTimeText;
    [SerializeField] private PuchaseButton purchaseButton;
    [SerializeField] private Button purchaseButtonUI;
    [SerializeField] private ShopItemButton shopItemButton;
    [SerializeField] private Animator nemoAnimator;
    [Inject] private PopupAgent popupAgent;
    [Inject] private LimitTimePackageSystem limitTimePackageSystem;
    [Inject] private PurchaseFactory purchaseFactory;
    [Inject] private DiContainer diContainer;
    [Inject] private ShopItemSystem shopItemSystem;

    private bool isInit = false;
    private int callCount = 0;

    private LimitTimePackage limitTimePackage;
    public void Start()
    {
        purchaseButton.OnPurchaseSubject.Subscribe(_ =>
        {
            popupAgent.ClosePopup();
            limitTimePackageSystem.DisablePackage(id);
        }).AddTo(this);
        shopItemSystem.OnPurchaseShopItem.Subscribe(packageId =>
        {
            popupAgent.ClosePopup();
        }).AddTo(this);


        ItemIconPopupButton[] itemIconUIs = GetComponentsInChildren<ItemIconPopupButton>();
        foreach (var itemIconUI in itemIconUIs)
        {
            diContainer.Inject(itemIconUI);
        }

        SetId(id);

        isInit = true;

        Observable.Timer(System.TimeSpan.FromSeconds(3)).Repeat().Subscribe(_ =>
        {
            nemoAnimator.SetTrigger("spin");
        }).AddTo(this);
    }

    public void Update()
    {
        if(limitTimePackage != null)
        {
            System.TimeSpan leftTime = limitTimePackage.GetRemainingTime();
            if (leftTime.TotalSeconds <= 0)
            {
                popupAgent.ClosePopup();
                limitTimePackage = null;
            }
            else
            {
                leftTimeText.text = string.Format("구매 가능 시간 {0:D2}:{1:D2}:{2:D2}", 
                    leftTime.Hours, leftTime.Minutes, leftTime.Seconds);
            }
        }
    }

    public void SetId(int id)
    {
        this.id = id;
        if (!isInit)
        {
            CallDelay(id);
            return;
        }

        limitTimePackage = limitTimePackageSystem.GetLimitTimePackage(id);

        if(limitTimePackage.LimitTimePackageData.is_shop_item)
        {
            shopItemButton.gameObject.SetActive(true);
            purchaseButton.gameObject.SetActive(false);
            shopItemButton.SetShopItemId(limitTimePackage.LimitTimePackageData.package_id);
            purchaseButtonUI.interactable = false;
        }
        else
        {
            purchaseButton.gameObject.SetActive(true);
            shopItemButton.gameObject.SetActive(false);
            purchaseButton.SetProduct(limitTimePackage.LimitTimePackageData.package_id);
            purchaseButtonUI.interactable = true;
        }
    }

    private void CallDelay(int id)
    {
        if(callCount > 10)
        {
            return;
        }

        callCount++;
        Observable.Timer(System.TimeSpan.FromSeconds(0.1f)).Subscribe(_ =>
        {
            SetId(id);
        }).AddTo(this);
    }
}
