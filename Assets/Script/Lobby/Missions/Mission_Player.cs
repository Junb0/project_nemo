
using UniRx;

[Mission(MissionType.Player_level_achieve)]
public class Mission_PlayerLevelAchieve : Mission
{
    public Mission_PlayerLevelAchieve(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
        playerLevelDB.OnPlayerLevelUp.Subscribe(_ => 
        {
            SetProgress();
        }).AddTo(base._disposables);

        SetProgress();
    }

    public void SetProgress()
    {
        PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
        int level = playerLevelDB.GetPlayerLevel();
        SetProgress(level);
    }

    public override string GetDescription()
    {
        return "플레이어 레벨 " + _missionData.objective + "달성";
    }

    public override string GetMissionPage()
    {
        return "Lobby_StageFactory";
    }
}

[Mission(MissionType.Training_basic)]
public class Mission_TrainingBasic : Mission
{   
    
    public Mission_TrainingBasic(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        

        SetProgress();
    }

    public void SetProgress()
    {
        
    }


    public override string GetMissionPage()
    {
        return "Overlay_Training";
    }
}