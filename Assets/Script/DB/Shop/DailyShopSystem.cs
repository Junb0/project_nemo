using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using Zenject;

public class DailyShopSystem
{
    public DailyShopSystem(PeriodicResetHandler periodicResetHandler)
    {
        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "DailyShop", ResetDailyShop);
    }

    public void ResetDailyShop()
    {
        DailyShopDB dailyShopDB = DatabaseCenter.Get<DailyShopDB>();
        dailyShopDB.ResetAll();
    }
}
