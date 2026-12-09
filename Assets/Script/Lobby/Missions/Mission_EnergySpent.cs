
using UniRx;

[Mission(MissionType.Energy_spent)]
public class Mission_EnergySpent : Mission
{
    public Mission_EnergySpent(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
    }

    public override void Start()
    {
    }

    public override string GetDescription()
    {
        return "스태미나 사용";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Main";
    }
}
