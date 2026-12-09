

using UniRx;

[Mission(MissionType.Login)]
public class Mission_Login : Mission
{
    public Mission_Login(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Login)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            });
    }

    public override string GetDescription()
    {
        return "출석";
    }
}
[Mission(MissionType.Login_Event)]
public class Mission_Login_Event : Mission
{
    public Mission_Login_Event(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Login_Event)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            });
    }

    public override string GetDescription()
    {
        return "출석";
    }
}