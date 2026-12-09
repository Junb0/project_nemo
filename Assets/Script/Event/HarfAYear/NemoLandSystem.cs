using UnityEngine;
using Zenject;

public class NemoLandSystem : IInitializable
{
    private SMEventCoinShopSystem sMEventCoinShopSystem;
    public SMEventCoinShopSystem CoinShopSystem
    {
        get { return sMEventCoinShopSystem; }
    }

    private NemoLandAttendanceSystem nemoLandAttendanceSystem;
    public NemoLandAttendanceSystem AttendanceSystem
    {
        get
        {
            return nemoLandAttendanceSystem;
        }
    }

    private NemoLandQuizSystem nemoLandQuizSystem;
    public NemoLandQuizSystem QuizSystem
    {
        get
        {
            return nemoLandQuizSystem;
        }
    }

    private PeriodicResetHandler periodicResetHandler;

    public NemoLandSystem(PeriodicResetHandler periodicResetHandler)
    {
        // sMEventCoinShopSystem = new SMEventCoinShopSystem(20 + 1, 150);
        // sMEventCoinShopSystem.SetRedDotPath("NemoLand/CoinShop");
        // nemoLandAttendanceSystem = new NemoLandAttendanceSystem();
        nemoLandQuizSystem = new NemoLandQuizSystem();
        this.periodicResetHandler = periodicResetHandler;
    }

    public void Initialize()
    {
        // nemoLandAttendanceSystem.SetPeriodicResetHandler(periodicResetHandler);
        nemoLandQuizSystem.SetPeriodicResetHandler(periodicResetHandler);
    }
}
