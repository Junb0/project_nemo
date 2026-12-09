using System.Collections;
using System.Collections.Generic;
using BackEnd.Quobject.SocketIoClientDotNet.Client;
using UniRx;
using UnityEngine;
using Zenject;

public class SummerEventCurrencyResetSystem : IInitializable
{
    [System.Serializable]
    public class LastUpdateVersion
    {
        public int version = 0;
    }

    private LastUpdateVersion lastUpdateVersion;
    private int nowVersion;

    private SummerEventSystem summerEventSystem;

    public SummerEventCurrencyResetSystem(int nowVersion, SummerEventSystem summerEventSystem)
    {
        this.nowVersion = nowVersion;
        this.summerEventSystem = summerEventSystem;
    }

    public void Initialize()
    {
        lastUpdateVersion = SaveDataManager.Instance.Get<LastUpdateVersion>("SmEventCurrency");

        Observable.NextFrame().Take(1).Subscribe(_ => 
        {
            
            if(lastUpdateVersion.version < nowVersion)
            {
                ResetVersion();
            }
        });
    }

    public void ResetVersion()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        for(int i = 105; i <= 113; ++i)
        {
            itemsDB.SetItem(i, 0);
        }

        // itemsDB.SetItem(101, 0);
        // itemsDB.SetItem(102, 0);

        // summerEventSystem.CoinShopSystem.ResetPurchaseCount();
        // summerEventSystem.RoulletSystem.ResetRoullet();
    
        lastUpdateVersion.version = nowVersion;
    }
}
