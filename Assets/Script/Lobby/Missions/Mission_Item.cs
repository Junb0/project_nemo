using UniRx;

[Mission(MissionType.Get_item)]
public class Mission_GetGold : Mission
{
    public Mission_GetGold(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Get_item)
            .Where(x => x.var == _missionData.var)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            }).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        ItemInfoDatabase itemDB = DatabaseCenter.Get<ItemInfoDatabase>();
        ItemInfoDatabase.ItemData itemData = itemDB.GetItemData(_missionData.var);

        return $"{itemData.name} 획득";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Shop";
    }
}

[Mission(MissionType.Use_item)]
public class Mission_UseItem : Mission
{
    public Mission_UseItem(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Use_item)
            .Where(x => x.var == _missionData.var)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            }).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        ItemInfoDatabase itemDB = DatabaseCenter.Get<ItemInfoDatabase>();
        ItemInfoDatabase.ItemData itemData = itemDB.GetItemData(_missionData.var);

        return $"{itemData.name} 사용";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Shop";
    }
}