


[Mission(MissionType.Scroll_dungeon_count​)]
public class Mission_ScrollDungeonCount : Mission
{
    public Mission_ScrollDungeonCount(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
    }

    public override void Start()
    {
        
    }


    public override string GetMissionPage()
    {
        return "Lobby_Dungeon";
    }
}
