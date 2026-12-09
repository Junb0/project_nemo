

[Mission(MissionType.Hero_level_up)]
public class Mission_HeroLevelUp : Mission
{

    public Mission_HeroLevelUp(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
    }

    public override void Start()
    {
        
    }


    public override string GetMissionPage()
    {
        return "Lobby_Heroes";
    }
}
