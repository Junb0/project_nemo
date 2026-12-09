
using UniRx;

[Mission(MissionType.Stage_factory_claim)]
public class Mission_StageFactoryClaim : Mission
{
    public Mission_StageFactoryClaim(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Stage_factory_claim)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            }).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "네모 팩토리 보상 획득";
    }

    public override string GetMissionPage()
    {
        return "Lobby_StageFactory";
    }
}

[Mission(MissionType.Garden_plant_leveling)]
public class Mission_GardenPlantAllLeveling : Mission
{
    public Mission_GardenPlantAllLeveling(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        CheckProgress();

        GardenDatabase gardenDB = DatabaseCenter.Get<GardenDatabase>();
        gardenDB.OnLevelUp.Subscribe(_ => 
        {
            CheckProgress();
        }).AddTo(base._disposables);
    }

    public override void Start()
    {
        CheckProgress();
    }

    public void CheckProgress()
    {
        GardenDatabase gardenDB = DatabaseCenter.Get<GardenDatabase>();

        SetProgress(gardenDB.GetPlantData(_missionData.var).saveData.level); 
    }

    public override string GetDescription()
    {
        GardenInfoDatabase gardenDB = DatabaseCenter.Get<GardenInfoDatabase>();
        string plantName = gardenDB.GetName(_missionData.var);

        return "네모 식물원 " + plantName + " "+ _missionData.objective + "레벨 달성";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Garden";
    }
}

[Mission(MissionType.Treasure_type_own)]
public class Mission_TreasureTypeOwn : Mission
{
    public Mission_TreasureTypeOwn(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        TreasureDB treasureDB = DatabaseCenter.Get<TreasureDB>();
        treasureDB.OnTreasureUpdated
            .Subscribe(_ => 
            {
                SetProgress();
            }).AddTo(base._disposables);

        SetProgress();
    }

    public void SetProgress()
    {
        TreasureDB treasureDB = DatabaseCenter.Get<TreasureDB>();
        int count = treasureDB.GetTreasureHasCount();
        SetProgress(count);
    }

    public override string GetDescription()
    {
        return "보물 " + _missionData.objective + "종류 획득";
    }

    public override string GetMissionPage()
    {
        return "Lobby_StageFactory";
    }
}

[Mission(MissionType.Ancient_tower_floor_clear)]
public class Mission_AncientTowerFloorClear : Mission
{
    public Mission_AncientTowerFloorClear(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        TowerDB towerDB = DatabaseCenter.Get<TowerDB>();
        towerDB.OnRankDataSave
            .Subscribe(_ => 
            {
                SetProgress();
            }).AddTo(base._disposables);
        SetProgress();
    }

    public void SetProgress()
    {
        TowerDB towerDB = DatabaseCenter.Get<TowerDB>();
        int lastClearedFloor = towerDB.GetTowerLastClearFloor();
        SetProgress(lastClearedFloor);
    }

    public override string GetDescription()
    {
        return "고대의 탑 " + _missionData.objective + "층 클리어";
    }

    public override string GetMissionPage()
    {
        return "Lobby_NemoTower";
    }
}