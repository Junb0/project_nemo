using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;
using System;

public class IAPRewardPopupListner : IDisposable
{
    private PopupAgent popupAgent;
    private IAPRewardHandler iAPRewardHandler;
    private IAPManager iAPManager;

    private CompositeDisposable disposables = new CompositeDisposable();
    private CompositeDisposable enterDisposables = new CompositeDisposable();

    private int enterCount = 0;

    public IAPRewardPopupListner(PopupAgent popupAgent, IAPManager iAPManager, IAPRewardHandler iAPRewardHandler)
    {
        this.popupAgent = popupAgent;
        this.iAPManager = iAPManager;
        this.iAPRewardHandler = iAPRewardHandler;

        disposables.Add(iAPManager.OnPurchaseSuccess.Subscribe((_) => 
        {
            TryPopup();
        }));
        TryPopup();
    }

    public void Dispose()
    {
        disposables.Dispose();
    }

    private void TryPopup()
    {
        enterDisposables.Clear();
        enterDisposables.Add(Observable.Timer(System.TimeSpan.FromSeconds(0.1f)).Subscribe(_ =>
        {
            OnPurchaseSuccess();
        }));
    }
    private void OnPurchaseSuccess()
    {
        if (iAPRewardHandler.RewardViewItems.Count > 0)
        {
            List<ItemArgs> rewardItems = new List<ItemArgs>(iAPRewardHandler.RewardViewItems);
            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(rewardItems);

            iAPRewardHandler.ClearList();
        }
    }
}
