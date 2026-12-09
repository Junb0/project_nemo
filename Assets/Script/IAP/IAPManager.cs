using System;
using UnityEngine;
using UnityEngine.Events;
using Zenject;
using UniRx;

// 스팀판: Unity IAP(com.unity.purchasing)를 뺐다. 상점 재설계는 2단계(PLAN.md).
// 공개 API는 그대로 두고, 가격은 0으로 보이고 구매는 항상 실패한다.
public class IAPManager : IInitializable
{
    [Inject] private PurchaseFactory purchaseFactory;
    [Inject] private IAPRewardHandler iapRewardHandler;

    public event System.Action OnStartPurchaseEvent;
    public event System.Action<bool> OnEndPurchaseEvent;
    public Subject<Unit> OnPurchaseSuccess = new Subject<Unit>();

    public event Action OnInitializedEvent;

    private static IAPManager _instance;
    public static IAPManager Instance
    {
        get { return _instance; }
    }

    public static bool IsPayment
    {
        get { return false; }
    }

    public IAPManager()
    {
        if (_instance == null)
        {
            _instance = this;
        }
    }

    public void Initialize()
    {
    }

    public Product GetProduct(string _productID)
    {
        return new Product(_productID);
    }

    public bool IsInitialized()
    {
        return false;
    }

    public void BuyProduct(IAPProductInfo shopInfo, UnityAction<PurchaseEventArgs> _actionSucess, UnityAction _actionFail)
    {
        _actionFail?.Invoke();
    }

    public void BuyProduct(string productID, UnityAction<PurchaseEventArgs> _actionSucess, UnityAction _actionFail)
    {
        Debug.Log("스팀판: 인앱 구매 없음 " + productID);
        _actionFail?.Invoke();
    }

    public void RestorePurchases()
    {
    }
}
