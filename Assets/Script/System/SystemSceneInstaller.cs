using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UnityEngine.SceneManagement;

public class SystemSceneInstaller : MonoInstaller
{
    [SerializeField] private Canvas canvas;
    public override void InstallBindings()
    {
        Container.Bind<Pass.Factory>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<LevelPassSystem>().AsSingle().NonLazy();

        Container.BindInterfacesAndSelfTo<StageFactorySystem>().AsSingle().NonLazy();

        var asyncOperation = SceneManager.LoadSceneAsync(2, LoadSceneMode.Additive);
        
        asyncOperation.completed += (operation) =>
        {
            canvas.enabled = false;
        };
            BindMission();
        
            BindShop();

            BindPvp();

        
        BindAttendance();
        BindTower();
        Container.BindInterfacesAndSelfTo<SaveFailPopupListener>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<ItemTableLogManager>().AsSingle().NonLazy();

        BindIAP();

        try
        {
            BindGameEvent();
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error initializing event systems: " + ex.Message);
        }
    }

    public void BindShop()
    {
        Container.Bind<DailyShopSystem>().AsSingle().NonLazy();

        List<DailyAdsGoods> dailyAdsGoods = new List<DailyAdsGoods>();
        dailyAdsGoods.Add(DailyAdsGoods.CreateGold());
        dailyAdsGoods.Add(DailyAdsGoods.CreateDia());
        dailyAdsGoods.Add(DailyAdsGoods.CreatePVPTicket());
        dailyAdsGoods.Add(DailyAdsGoods.CreateTreasureTicket());
        dailyAdsGoods.Add(DailyAdsGoods.CreateTimeTicket());

        // Container.Bind<DailyAdsGoods[]>().FromInstance(dailyAdsGoods.ToArray()).AsSingle().NonLazy();
        for (int i = 0; i < dailyAdsGoods.Count; i++)
        {
            Container.Bind<DailyAdsGoods>().FromInstance(dailyAdsGoods[i]).NonLazy();
            dailyAdsGoods[i].Initialize(Container.Resolve<PeriodicResetHandler>());
        }

        Container.Bind<EquipmentGachaSystem>().AsSingle().NonLazy();
        Container.Bind<NoAdsSystem>().AsSingle().NonLazy();

        Container.Bind<MemberShipSystem>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<LimitTimePackageSystem>().AsSingle().NonLazy();
        Container.Bind<LimitTimePackageActivator>().AsSingle().NonLazy();

        Container.Bind<NemoGachaFloorSystem>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<PurchaseCountResetHandler>().AsSingle().NonLazy();

        Container.Bind<JustFreeItemSystem>().AsSingle().NonLazy();
        Container.Bind<ShopItemSystem>().AsSingle().NonLazy();
    }

    public void BindAttendance()
    {
        Container.Bind<AttendanceSystem>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<DailyDungeonKeyAdd>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<PvpMonthReset>().AsSingle().NonLazy();
    }

    public void BindTower()
    {
        Container.BindInterfacesAndSelfTo<GardenSystem>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<GardenShopSystem>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<NemoStatGetterCache>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<InfinitieModeSystem>().AsSingle().NonLazy();
        Container.Bind<InfinitieModeRankSystem>().AsSingle().NonLazy();
    }

    public void BindMission()
    {
        Container.BindInterfacesAndSelfTo<AccountSystem>().AsSingle().NonLazy();

        Container.Bind<MissionFactory>().AsSingle().NonLazy();
        PeriodicQuest.InstallTo(Container, ResetPeriod.Daily);
        PeriodicQuest.InstallTo(Container, ResetPeriod.Weekly);
        PeriodicQuest.InstallTo(Container, ResetPeriod.Monthly);
        Container.BindInterfacesAndSelfTo<AchievementManager>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<AchievementDataProvider>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<AchievementProgressManager>().AsSingle().NonLazy();
        Container.Bind<SimpleValues>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<PeriodicResetHandler>().AsSingle().NonLazy();
    }

    public void BindGameEvent()
    {
        // GunnerBatteryEventSystem gunnerBatteryEventSystem = new GunnerBatteryEventSystem(2, 114, 2);
        // Container.Bind<GunnerBatteryEventSystem>().WithId("2")
        //     .FromInstance(gunnerBatteryEventSystem).AsSingle().NonLazy();
        // Container.Inject(gunnerBatteryEventSystem);


        try
        {
            SummerEventSystem summerEventSystem = new SummerEventSystem(1, 101, 102, 103);
            Container.Bind<SummerEventSystem>().WithId("1").FromInstance(summerEventSystem).AsSingle().NonLazy();
            Container.Inject(summerEventSystem);

            SummerEventCurrencyResetSystem summerEventCurrencyResetSystem = new SummerEventCurrencyResetSystem(7, summerEventSystem);
            Container.BindInterfacesAndSelfTo<SummerEventCurrencyResetSystem>().FromInstance(summerEventCurrencyResetSystem).AsSingle().NonLazy();

            Container.Bind<OutGameEventSystem>().AsSingle().NonLazy();

            Container.BindInterfacesAndSelfTo<AnotherWorldEventSystem>().AsSingle().NonLazy();

            DiaAttendanceEventSystem diaAttendanceEventSystem = new DiaAttendanceEventSystem(1, this.Container.Resolve<PeriodicResetHandler>());
            Container.Bind<DiaAttendanceEventSystem>().WithId("1").FromInstance(diaAttendanceEventSystem).AsSingle().NonLazy();

            Container.Bind<GuaidMissionSystem>().AsSingle().NonLazy();

            Container.BindInterfacesAndSelfTo<OldDataRemover>().AsSingle().NonLazy();

            // Container.BindInterfacesAndSelfTo<AnotherStoryBurningSystem>().AsSingle().NonLazy();

            SprigEventSystem sprigEventSystem = new SprigEventSystem(this.Container.Resolve<PeriodicResetHandler>());
            Container.Inject(sprigEventSystem);
            Container.BindInterfacesAndSelfTo<SprigEventSystem>().FromInstance(sprigEventSystem).AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<NemoLandTourSystem>().AsSingle().NonLazy();
            NemoLandTourSystem nemoLandTourSystem = Container.Resolve<NemoLandTourSystem>();
            nemoLandTourSystem.SetSaveVersion(3);

            PicnicFoodSystem picnicFoodSystem = new PicnicFoodSystem(1, this.Container.Resolve<PeriodicResetHandler>());
            Container.BindInterfacesAndSelfTo<PicnicFoodSystem>().FromInstance(picnicFoodSystem).AsSingle().NonLazy();

            Container.BindInterfacesAndSelfTo<ArtifactCollectEventSystem>().AsSingle().NonLazy();
            // ArtifactCollectEventPass artifactCollectEventPass = new ArtifactCollectEventPass(Container.Resolve<ArtifactCollectEventSystem>());
            // Container.BindInterfacesAndSelfTo<ArtifactCollectEventPass>().FromInstance(artifactCollectEventPass).AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<ArtifactCollectEventPass>().AsSingle().NonLazy();

            Container.BindInterfacesAndSelfTo<NemoLandSystem>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<OneYearEventAttandanceUI.RedDotChecker>().AsSingle().NonLazy();


            OneYearEventSystem oneYearEventSystem = new OneYearEventSystem(1, this.Container.Resolve<PeriodicResetHandler>());
            Container.Inject(oneYearEventSystem);
        
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error initializing event systems: " + ex.Message);
        }
            BingoEventSystem bingoEventSystem = new BingoEventSystem(1);
            Container.Inject(bingoEventSystem);
            Container.BindInterfacesAndSelfTo<BingoEventSystem>().FromInstance(bingoEventSystem).AsSingle().NonLazy();

            OneYearCakeAttendanceSystem oneYearCakeAttendanceSystem 
                = new OneYearCakeAttendanceSystem(this.Container.Resolve<PeriodicResetHandler>());
            Container.Inject(oneYearCakeAttendanceSystem);
            Container.BindInterfacesAndSelfTo<OneYearCakeAttendanceSystem>().FromInstance(oneYearCakeAttendanceSystem).AsSingle().NonLazy();

        // 차원 콜로세움(점수 보상·퀘스트·출석·패스). 실패해도 다른 이벤트에 영향이 없게 따로 감싼다.
        try
        {
            ColosseumEventSystem colosseumEventSystem = new ColosseumEventSystem(
                Container.Resolve<MissionFactory>(), Container.Resolve<PeriodicResetHandler>(), Container.Resolve<Pass.Factory>());
            Container.Bind<ColosseumEventSystem>().FromInstance(colosseumEventSystem).AsSingle().NonLazy();
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error initializing colosseum event: " + ex);
        }

        // 검투사 패스(접속일 패스). 실패해도 다른 이벤트에 영향이 없게 따로 감싼다.
        try
        {
            GladiatorPassEvent gladiatorPassEvent = new GladiatorPassEvent(Container.Resolve<Pass.Factory>());
            Container.Bind<GladiatorPassEvent>().FromInstance(gladiatorPassEvent).AsSingle().NonLazy();
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error initializing gladiator pass event: " + ex);
        }
    }

    public void BindIAP()
    {
        Container.BindInterfacesAndSelfTo<IAPManager>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<IAPRewardHandler>().AsSingle().NonLazy();
        Container.Bind<IAPAutoSaver>().AsSingle().NonLazy();
    }

    public void BindPvp()
    {
        PvpRankSystem pvpRankSystem = new PvpRankSystem();
        Container.Bind<PvpRankSystem>().FromInstance(pvpRankSystem).AsSingle().NonLazy();
        Container.Inject(pvpRankSystem);

        Container.BindInterfacesAndSelfTo<PVPTicketResetSystem>().AsSingle().NonLazy();
    }
}
