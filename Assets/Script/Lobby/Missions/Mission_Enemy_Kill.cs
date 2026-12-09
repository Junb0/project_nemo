
using UniRx;

[Mission(MissionType.Enemy_kill)]
public class Mission_Enemy_Kill : Mission
{
    public Mission_Enemy_Kill(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.QuestAction>()
            .Where(x => x.goalType == MainQuestInfoDatabase.MainQuestGoalType.KillEnemy)
            .Subscribe((mission) => 
            {
                if (mission.count > 0)
                {
                    AddProgress(mission.count);
                }
            }).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "적 처치";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Main";
    }
}

[Mission(MissionType.Boss_kill)]
public class Mission_Boss_Kill : Mission
{
    public Mission_Boss_Kill(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Boss_kill)
            .Subscribe((mission) => 
            {
                if (mission.count > 0)
                {
                    AddProgress(mission.count);
                }
            }).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "보스 처치";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Main";
    }
}

