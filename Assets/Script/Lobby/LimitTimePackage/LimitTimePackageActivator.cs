using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Numerics;

public class LimitTimePackageActivator
{
    private LimitTimePackageSystem limitTimePackageSystem;
    private StageDB stageDB;
    public LimitTimePackageActivator(LimitTimePackageSystem limitTimePackageSystem)
    {
        this.limitTimePackageSystem = limitTimePackageSystem;
        stageDB = DatabaseCenter.Get<StageDB>();
        RegistSuccesstionPackageEvent();
        RegistStaminaPacakgeEvent();
        RegitsStagePackageEvent();
        TryActiveWord3Package();
        TryActiveWorld4Package();

        VillagePackageEvent();

        stageDB.OnLastClearStageChanged.Subscribe(value =>
        {
            ActiveCheckWorld1();
        });
        Observable.Timer(System.TimeSpan.FromSeconds(1)).Subscribe(_ =>
        {
            ActiveCheckWorld1();
        });
    }

    private bool IsActive10101()
    {
        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();
        return villageDB.TotalVillageLevel() >= 15 || villageDB.GetLevel(6) >= 3;
    }
    private bool IsActive10102()
    {
        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();
        return villageDB.TotalVillageLevel() >= 25 || villageDB.GetLevel(6) >= 5;
    }
    public void VillagePackageEvent()
    {

        VillageDB villageDB = DatabaseCenter.Get<VillageDB>();
        villageDB.OnVillageBuildLevelUp.Subscribe((_) =>
        {
            limitTimePackageSystem.ActivePackage(10100);
        
            if(IsActive10101())
            {
                limitTimePackageSystem.ActivePackage(10101);
            }
            if(IsActive10102())
            {
                limitTimePackageSystem.ActivePackage(10102);
            }
        });
    }

    public void RegistSuccesstionPackageEvent()
    {
        TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();

        tutorialDB.OnTutorialEnd
        .Where(value => value == 13)
        .Where(value => stageDB.GetLastClearStageData().stage >= 7)
        .Subscribe(value =>
        {
            limitTimePackageSystem.ActivePackage(10001);
        });
    }

    public void RegistStaminaPacakgeEvent()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        itemsDB.OnChangedItemValue
        .Where(value => stageDB.GetLastClearStageData().stage >= 7)
        .Subscribe(id =>
        {
            if (id == 16) // Stamina item ID
            {
                BigInteger stamina = itemsDB.GetItem(id).value;
                if (stamina < 10)
                {
                    limitTimePackageSystem.ActivePackage(10002);
                }
            }
        });
    }

    public void ActiveCheckWorld1()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        int lastClearWorld = stageDB.GetLastClearStageData().world; 
        int lastClearStage = stageDB.GetLastClearStageData().stage;
        
        var packages = limitTimePackageSystem.GetLimitTimePackageBeforeWorldStage(lastClearWorld, lastClearStage);
        foreach (var package in packages)
        {
            limitTimePackageSystem.ActivePackage(package.id);
        }
    }

    public void RegitsStagePackageEvent()
    {
        // stageDB.OnLastClearStageChanged
        // .Where(value => stageDB.GetLastClearStageData().world == 1)
        // .Where(value => stageDB.GetLastClearStageData().stage >= 5)
        // .Where(value => value.stage >= 10)
        // .Where(value => value.stage % 5 == 0)
        // .Subscribe(value =>
        // {
        //     int stage = value.stage;
        //     //10003(10 stage) ~
        //     int id = 10061 + ((stage - 10) / 5);
        //     limitTimePackageSystem.ActivePackage(id);
        // });

        // stageDB.OnLastClearStageChanged
        // .Where(value => stageDB.GetLastClearStageData().world == 2)
        // .Where(value => stageDB.GetLastClearStageData().stage >= 5)
        // .Where(value => value.stage >= 10)
        // .Where(value => value.stage % 10 == 0)
        // .Subscribe(value =>
        // {
        //     int stage = value.stage;
        //     //10003(10 stage) ~
        //     int id = 10067 + ((stage - 10) / 10);
        //     limitTimePackageSystem.ActivePackage(id);
        // });

        stageDB.OnLastClearStageChanged
        .Where(value => stageDB.GetLastClearStageData().world == 3)
        .Where(value => stageDB.GetLastClearStageData().stage >= 5)
        .Where(value => value.stage >= 5)
        .Where(value => value.stage % 5 == 0)
        .Subscribe(value =>
        {
            int stage = value.stage;
            //10003(10 stage) ~
            int id = 10031 + ((stage) / 5);
            Debug.Log("Activate Limit Time Package Id : " + id);
            limitTimePackageSystem.ActivePackage(id);
        });

        stageDB.OnLastClearStageChanged
        .Where(value => stageDB.GetLastClearStageData().world == 4)
        .Where(value => stageDB.GetLastClearStageData().stage >= 5)
        .Where(value => value.stage >= 5)
        .Where(value => value.stage % 5 == 0)
        .Subscribe(value =>
        {
            int stage = value.stage;
            int id = 10130 + ((stage) / 5);
            Debug.Log("Activate Limit Time Package Id : " + id);
            limitTimePackageSystem.ActivePackage(id);
        });
    }

    public void TryActiveWord3Package()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        int lastClearWorld = stageDB.GetLastClearStageData().world;
        int lastClearStage = stageDB.GetLastClearStageData().stage;

        if(lastClearWorld != 3)
        {
            return;
        }

        for(int i = 5; i <= lastClearStage; i += 5)
        {
            int id = 10031 + (i / 5);
            limitTimePackageSystem.ActivePackage(id);
        }
    }

    public void TryActiveWorld4Package()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        int lastClearWorld = stageDB.GetLastClearStageData().world;
        int lastClearStage = stageDB.GetLastClearStageData().stage;

        if(lastClearWorld != 4)
        {
            return;
        }

        for(int i = 5; i <= lastClearStage; i += 5)
        {
            int id = 10130 + (i / 5);
            limitTimePackageSystem.ActivePackage(id);
        }
    }
}
