using UnityEngine;

public class SprigEventSystem
{    
    private SMEventCoinShopSystem sMEventCoinShopSystem;
    public SMEventCoinShopSystem CoinShopSystem
    {
        get { return sMEventCoinShopSystem; }
    }

    private PeriodicResetHandler periodicResetHandler;

    public SprigEventSystem(PeriodicResetHandler periodicResetHandler)
    {
        // sMEventCoinShopSystem = new SMEventCoinShopSystem(20 + 1, 153);
        // sMEventCoinShopSystem.SetRedDotPath("SpringEvent/CoinShop");
        this.periodicResetHandler = periodicResetHandler;
    }
}
