

using UniRx;


[Mission(MissionType.Equipment_gacha)]
public class Mission_EquipmentGacha : Mission
{
    public Mission_EquipmentGacha(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Equipment_gacha)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            });
    }

    public override string GetDescription()
    {
        return "장비 뽑기";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Shop";
    }
}

[Mission(MissionType.Equipment_Level_up)]
public class Mission_EquipmentLevelUp : Mission
{
    public Mission_EquipmentLevelUp(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Equipment_Level_up)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            });
    }

    public override string GetDescription()
    {
        return "장비 레벨 업";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Equipment";
    }
}

[Mission(MissionType.Get_equipment)]
public class Mission_GetEquipment : Mission
{
    public Mission_GetEquipment(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Get_equipment)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            });
    }

    public override string GetDescription()
    {
        return "장비 획득";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Equipment";
    }
}

[Mission(MissionType.Have_equipment_grade)]
public class Mission_HaveEquipmentGrade : Mission
{
    public Mission_HaveEquipmentGrade(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        // EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
        //     .Where(x => x.missionType == MissionType.Have_equipment_grade)
        //     .Subscribe((mission) => 
        //     {
        //         if(missionData.var == mission.var)
        //             AddProgress(1);
        //     }).AddTo(base._disposables);
        UserEquipmentDB equipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        equipmentDB.OnAddEquipment.Subscribe(_ => 
        {
            SetProgress();
        }).AddTo(base._disposables);

        equipmentDB.OnRemoveEquipment.Subscribe(_ => 
        {
            SetProgress();
        }).AddTo(base._disposables);

        SetProgress();
    }

    public void SetProgress()
    {
        UserEquipmentDB equipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        int count = equipmentDB.GetEquipmentCount(this._missionData.var - 1);

        SetProgress(count);
    }

    public override string GetDescription()
    {
        return GetGradeText(_missionData.var) + " 등급 장비 획득";
    }

    public string GetGradeText(int grade)
    {
        switch (grade)
        {
            case 1: return "일반";
            case 2: return "고급";
            case 3: return "희귀";
            case 4: return "전설";
            case 5: return "유물";
            default: return "신화";
        }
    }
}

[Mission(MissionType.Have_equipment_level)]
public class Mission_HaveEquipmentLevel : Mission
{
    public Mission_HaveEquipmentLevel(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Equipment_Level_up)
            .Subscribe((mission) => 
            {
                SetProgress();
            });

        SetProgress();
    }
    public void SetProgress()
    {
        UserEquipmentDB equipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        int count = equipmentDB.GetLevelOverEquipmentCount(this._missionData.var);

        SetProgress(count);
    }

    public override string GetDescription()
    {
        return "장비 " + _missionData.var + "레벨 이상 " + _missionData.objective + "개 보유";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Equipment";
    }
}


[Mission(MissionType.Treasure_gacha)]
public class Mission_TreasureGacha : Mission
{
    public Mission_TreasureGacha(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Treasure_gacha)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            });
    }

    public override string GetDescription()
    {
        return "보물 뽑기";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Shop";
    }
}

[Mission(MissionType.Achievements_Clear)]
public class Mission_AchievementsClear : Mission
{
    public Mission_AchievementsClear(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Achievements_Clear)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            });
    }

    public override string GetDescription()
    {
        return "업적 클리어";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Shop";
    }
}