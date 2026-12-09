using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Purchasing;
using System;
using UnityEngine.Purchasing.Extension;
using Zenject;
using System.Collections.Generic;
using System.Linq;
using BackEnd;
using UniRx;
using Cysharp.Threading.Tasks;

public class IAPManager : IInitializable, IDetailedStoreListener
{
    [Inject] private PurchaseFactory purchaseFactory;
    [Inject] private IAPRewardHandler iapRewardHandler;

    private UnityAction<PurchaseEventArgs> actionSuccess = (args) => { };
    private UnityAction actionFail = () => { };

    public event System.Action OnStartPurchaseEvent;
    public event System.Action<bool> OnEndPurchaseEvent;
    public Subject<Unit> OnPurchaseSuccess = new Subject<Unit>();

    public event Action OnInitializedEvent;

    private string lastBuyProductID;
    private PurchaseEventArgs lastArgs;
    private static IStoreController s_StoreController;
    private static IExtensionProvider s_StoreExtensionProvider;
    private static string kProductNameAppleSubscription = "com.unity3d.subscription.new";

    // Google Play Store-specific product identifier subscription product.
    private static string kProductNameGooglePlaySubscription = "com.unity3d.subscription.original";

    private static IAPManager _instance;
    public static IAPManager Instance
    {
        get
        {
            return _instance;
        }
    }

    private static bool _isPayment = false;
    public static bool IsPayment
    {
        get{ return _isPayment; }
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
        if (s_StoreController == null)
        {
            InitializePurchasing();
        }
    }

    private void InitializePurchasing()
    {
        if (IsInitialized())
        {
            return;
        }

        ConfigurationBuilder builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        foreach (IAPProductInfo soProduct in purchaseFactory.IAPProductInfos)
        {
            builder.AddProduct(soProduct.productId, soProduct.productType);
        }

        UnityPurchasing.Initialize(this, builder);
    }
    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        Debug.Log("OnInitializeFailed InitializationFailureReason:" + error);
    }

    #region 외부 호출 함수.

    public Product GetProduct(string _productID)
    {
        if(s_StoreController == null)
        {
            return null;
        }
        return s_StoreController.products.WithID(_productID);
    }

    public bool IsInitialized()
    {
        return s_StoreController != null && s_StoreExtensionProvider != null;
    }

    public void BuyProduct(IAPProductInfo shopInfo, UnityAction<PurchaseEventArgs> _actionSucess, UnityAction _actionFail)
    {
        IAPProductInfo item = shopInfo;

        if (item == null)
        {
            _actionFail?.Invoke();
            return;
        }

        lastBuyProductID = item.productId;

        BuyProduct(item.productId, _actionSucess, _actionFail);
    }

    public void BuyProduct(string productID, UnityAction<PurchaseEventArgs> _actionSucess, UnityAction _actionFail)
    {

        if(NemoQuickPopup.Instance != null)
        {
            NemoQuickPopup.Instance.SetActiveIapPuchasingCanvas(true);
        }

        actionSuccess = _actionSucess;
        actionFail = _actionFail;
        BuyproductID(productID);
    }

    #endregion 외부 호출 함수.

    private void BuyproductID(string productID)
    {
        if (IsInitialized())
        {
            Product product = s_StoreController.products.WithID(productID);

            if (product != null && product.availableToPurchase)
            {
                Debug.Log(string.Format("Purchasing product asychronously: '{0}'", product.definition.id));
                s_StoreController.InitiatePurchase(product);
            }
            else
            {
                Debug.Log(
                    "BuyproductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
                if(NemoQuickPopup.Instance != null)
                {
                    NemoQuickPopup.Instance.SetActiveIapPuchasingCanvas(false);
                }
            }
            Param param = new Param()
                .Add("product_id", productID);
            Backend.GameLog.InsertLogV2("iap_try", param);
        }
        else
        {
            Debug.Log("BuyproductID FAIL. Not initialized.");
            if(NemoQuickPopup.Instance != null)
            {
                NemoQuickPopup.Instance.SetActiveIapPuchasingCanvas(false);
            }
        }
    }

    public void RestorePurchases()
    {
        if (!IsInitialized())
        {
            return;
        }

        if ((Application.platform == RuntimePlatform.IPhonePlayer) || (Application.platform == RuntimePlatform.OSXPlayer))
        {
            var apple = s_StoreExtensionProvider.GetExtension<IAppleExtensions>();

            // apple.RestoreTransactions((result) =>
            // {
            //     Debug.Log("RestorePurchases continuing: " + result +
            //                 ". If no further messages, no purchases available to restore.");
            // });
            apple.RestoreTransactions((isSuccess, result) =>
            {
                // OnInitializedEvent?.Invoke();
            });
        }
        else
        {
        }
    }

    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        Debug.Log("OnInitialized: PASS");

        s_StoreController = controller;
        s_StoreExtensionProvider = extensions;

        // RestoreNonConsumable(controller);

        ConfirmPendingPurchase(controller);

        OnInitializedEvent?.Invoke();
    }

    private void ConfirmPendingPurchase(IStoreController controller)
    {
        // for(int i = 0; i < controller.products.all.Length; ++i)
        // {
        //     if(controller.products.all[i].availableToPurchase)
        //     {
        //         controller.ConfirmPendingPurchase(controller.products.all[i]);
        //     }
        // }
        // for(int i = 0; i < controller.products.all.Length; ++i)
        // {
        //     Product product = controller.products.all[i];

        //     if (product != null)
        //     {
        //         s_StoreController.fe
        //     }
        // }
    }
    // (1-2/8)*(1/8*1/7)
    private void RestoreNonConsumable(IStoreController controller)
    {
        for(int i = 0; i < controller.products.all.Length; ++i)
        {
            if(controller.products.all[i].hasReceipt)
            {
                // IAPProductInfo item = Array.Find(PurchaseFactory.s_packages, (x) => { return x.Equals(controller.products.all[i].definition.id); });
            }
        }
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {
        OnReceiptCheckEnd(false, null);
        if(NemoQuickPopup.Instance != null)
        {
            NemoQuickPopup.Instance.SetActiveIapPuchasingCanvas(false);
        }
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        lastArgs = args;
        // OnReceiptCheckEnd(IsReceiptIsValid(args), args);
        Debug.Log("ProcessPurchase: PASS. Product: " + args.purchasedProduct.definition.id);
        CheckReceipt(args, (ReceiptCheckResult result) =>
        {
            if (result == ReceiptCheckResult.Valid)
            {
                OnReceiptCheckEnd(true, args);
            }
            else if (result == ReceiptCheckResult.Retry)
            {
                OnReceiptCheckDeferred(args);
            }
            else
            {
                OnReceiptCheckEnd(false, args);
            }
        });

        _isPayment = false;
        return PurchaseProcessingResult.Pending;
    }

    public enum ReceiptCheckResult
    {
        Valid,
        Invalid,
        // 네트워크·서버 문제로 확인하지 못함. 구매를 확정하지 않고 다음에 다시 검증한다.
        Retry,
    }

    public void CheckReceipt(PurchaseEventArgs args, System.Action<ReceiptCheckResult> onComplete)
    {
        IsReceiptIsValid(args, onComplete).Forget();
    }

    /// <summary>
    /// 영수증 검증이 네트워크·서버 문제로 끝나지 못한 경우. 구매를 확정(소모)하지 않고 대기 상태로 둔다.
    /// 그러면 다음 앱 시작 때 스토어가 ProcessPurchase를 다시 불러 재검증하고 지급한다.
    /// (예전에는 이 경우에도 구매를 확정해서 결제만 되고 아이템을 못 받았다. decisions.md 18)
    /// </summary>
    private void OnReceiptCheckDeferred(PurchaseEventArgs args)
    {
        Debug.LogWarning("OnReceiptCheckDeferred: 영수증 확인 실패(네트워크/서버). 구매를 확정하지 않고 다음 실행 때 다시 검증합니다. Product: " + args.purchasedProduct.definition.id);
        actionFail?.Invoke();
        actionFail = null;

        OnEndPurchaseEvent?.Invoke(false);
        if(NemoQuickPopup.Instance != null)
        {
            NemoQuickPopup.Instance.SetActiveIapPuchasingCanvas(false);
        }
    }

    private static bool IsRetryableReceiptError(BackendReturnObject bro)
    {
        return bro.IsClientRequestFailError()
            || bro.IsServerError()
            || bro.IsMaintenanceError()
            || bro.IsTooManyRequestError()
            || bro.IsTooManyRequestByLocalError()
            || bro.IsBadAccessTokenError();
    }
    private void OnReceiptCheckEnd(bool isSuccess, PurchaseEventArgs args)
    {
        if (isSuccess && args != null)
        {
            Debug.Log("OnReceiptCheckEnd: Receipt is valid for product: " + args.purchasedProduct.definition.id);
            if(iapRewardHandler.OnPurchase(args.purchasedProduct.definition.id))
            {
                actionSuccess?.Invoke(lastArgs);
                OnPurchaseSuccess.OnNext(Unit.Default);
                s_StoreController.ConfirmPendingPurchase(args.purchasedProduct);

                Observable.Timer(TimeSpan.FromSeconds(0.5f))
                    .Subscribe(_ =>
                    {
                        LogOrderCompleteEvent(lastArgs);
                        LogFB(lastArgs);
                    });
            }
        }
        else
        {
            Debug.Log("OnReceiptCheckEnd: Receipt is invalid or purchase failed.");
            actionFail?.Invoke();
            actionFail = null;
            
            if(args != null)
            {
                s_StoreController.ConfirmPendingPurchase(args.purchasedProduct);
            }
        }
        OnEndPurchaseEvent?.Invoke(isSuccess);
        if(NemoQuickPopup.Instance != null)
        {
            NemoQuickPopup.Instance.SetActiveIapPuchasingCanvas(false);
        }
    }
    private void LogOrderCompleteEvent(PurchaseEventArgs purchaseEventArgs)
    {
        Param param = new Param();

        param.Add("definition",purchaseEventArgs.purchasedProduct.definition);
        param.Add("transaction_id",purchaseEventArgs.purchasedProduct.transactionID);
        Backend.GameLog.InsertLogV2("iap_success", param);
        AnalyticsLog.Event("iap_purchase", new Firebase.Analytics.Parameter("product_id", purchaseEventArgs.purchasedProduct.definition.id));
        AnalyticsLog.UserProperty("payer", "1");
    }

    public void LogFB(PurchaseEventArgs purchaseEventArgs)
    {

        var iapParameters = new Dictionary<string, object>();
        Facebook.Unity.FB.LogPurchase(
            purchaseEventArgs.purchasedProduct.metadata.localizedPrice,
            purchaseEventArgs.purchasedProduct.metadata.isoCurrencyCode
        );
    }


    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        actionFail?.Invoke();
        actionFail = null;
        
        _isPayment = false;
        OnEndPurchaseEvent?.Invoke(false);
        Backend.GameLog.InsertLogV2("iap_fail", new Param()
            .Add("product_id", product.definition.id)
            .Add("failure_reason", failureReason.ToString())
        );
        Debug.Log($"OnPurchaseFailed: FAIL. Product: {product.definition.id}, Reason: {failureReason}");
        if(NemoQuickPopup.Instance != null)
        {
            NemoQuickPopup.Instance.SetActiveIapPuchasingCanvas(false);
        }
    }
    
    public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
    {
        actionFail?.Invoke();
        actionFail = null;
        
        _isPayment = false;
        OnEndPurchaseEvent?.Invoke(false);
        Backend.GameLog.InsertLogV2("iap_fail", new Param()
            .Add("product_id", product.definition.id)
            .Add("failure_description", failureDescription.reason)
        );
        Debug.Log($"OnPurchaseFailed: FAIL. Product: {product.definition.id}, Description: {failureDescription.reason}");
        if(NemoQuickPopup.Instance != null)
        {
            NemoQuickPopup.Instance.SetActiveIapPuchasingCanvas(false);
        }
    }

    public async UniTaskVoid IsReceiptIsValid(PurchaseEventArgs args, System.Action<ReceiptCheckResult> onComplete)
    {
        #if UNITY_EDITOR
        onComplete?.Invoke(ReceiptCheckResult.Valid);
        #elif UNITY_ANDROID
            string receiptJson = args.purchasedProduct.receipt;
            decimal iapPrice = args.purchasedProduct.metadata.localizedPrice;
            string iapCurrency = args.purchasedProduct.metadata.isoCurrencyCode;
            BackendReturnObject bro = Backend.Receipt.IsValidateGooglePurchase(receiptJson, "receiptDescription", iapPrice, iapCurrency);
            if (bro.IsSuccess())
            {
                // 영수증 검증에 성공한 경우
                onComplete?.Invoke(ReceiptCheckResult.Valid);
            }
            else
            {
                Debug.LogError("IsReceiptIsValid: Error: " + bro.GetMessage());
                // 영수증 검증에 실패한 경우. 네트워크·서버 문제면 확정하지 않고 다음에 다시 검증한다.
                onComplete?.Invoke(IsRetryableReceiptError(bro) ? ReceiptCheckResult.Retry : ReceiptCheckResult.Invalid);
            }
            
        #elif UNITY_IOS
            string receiptJson = args.purchasedProduct.receipt;
            BackendReturnObject bro = Backend.Receipt.IsValidateApplePurchase(receiptJson, "receiptDescription");
            if (bro.IsSuccess())
            {
                // 영수증 검증에 성공한 경우
                onComplete?.Invoke(ReceiptCheckResult.Valid);
            }
            else
            {
                Debug.LogError("IsReceiptIsValid: Error: " + bro.GetMessage());
                // 영수증 검증에 실패한 경우. 네트워크·서버 문제면 확정하지 않고 다음에 다시 검증한다.
                onComplete?.Invoke(IsRetryableReceiptError(bro) ? ReceiptCheckResult.Retry : ReceiptCheckResult.Invalid);
            }
        #endif

        
        Debug.Log("IsReceiptIsValid called for product: " + args.purchasedProduct.definition.id);
    }
}