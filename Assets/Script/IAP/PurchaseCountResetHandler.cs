using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using System.Linq;
using UniRx;

public class PurchaseCountResetHandler : IInitializable
{
    [Inject] private PurchaseFactory purchaseFactory;
    [Inject] private PeriodicResetHandler periodicResetHandler;

    public void Initialize()
    {
        periodicResetHandler.AddResetCallback(ResetPeriod.Monthly, "IAPMonthReset", ResetMonthlyPurchaseCount);
        periodicResetHandler.AddResetCallback(ResetPeriod.Weekly, "IAPWeekReset", ResetWeeklyPurchaseCount);
        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "IAPDayReset", ResetDailyPurchaseCount);
    }

    public void ResetMonthlyPurchaseCount()
    {
        ResetPurchaseCount(BuyLimitResetType.Monthly);
    }

    public void ResetWeeklyPurchaseCount()
    {
        ResetPurchaseCount(BuyLimitResetType.Weekly);
    }

    public void ResetDailyPurchaseCount()
    {
        ResetPurchaseCount(BuyLimitResetType.Daily);
    }

    public void ResetPurchaseCount(BuyLimitResetType resetType)
    {
        IAPProductInfo[] productInfos = purchaseFactory.GetIAPProductInfosToResetBuyLimit(resetType);
        if (productInfos == null || productInfos.Length == 0)
        {
            return;
        }

        foreach (IAPProductInfo productInfo in productInfos)
        {
            string productId = productInfo.productId;
            SaveDataManager.Instance.Get<PuchaseButton.PackageSaveData>(productId).buyCount = 0;
        }
    }
}