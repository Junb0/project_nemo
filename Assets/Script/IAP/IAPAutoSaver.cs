using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UniRx;

public class IAPAutoSaver
{

    public IAPAutoSaver(IAPManager iapManager)
    {
        iapManager.OnPurchaseSuccess.Subscribe(_ =>
        {
            Observable.NextFrame().Take(1).Subscribe(_ =>
            {
                SaveDataManager.Instance.SaveImmediately();
            });
        });
    }
}
