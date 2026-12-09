


[Mission(MissionType.Iap_count​​)]
public class Mission_IapCount : Mission
{
    public Mission_IapCount(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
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
