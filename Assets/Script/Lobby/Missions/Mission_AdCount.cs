
using UniRx;

[Mission(MissionType.Ad_count)]
public class Mission_AdCount : Mission
{
    public Mission_AdCount(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
    }

    public override void Start()
    {
    }

    public override string GetMissionPage()
    {
        return "Lobby_Shop";
    }
}
