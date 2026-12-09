using UniRx;

[Mission(MissionType.Stage_clear)]
public class Mission_StageClear : Mission
{
    public Mission_StageClear(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Stage_clear)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            }).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "스테이지 클리어";
    }

    public override string GetMissionPage()
    {
        return "Lobby_StageArtifact";
    }
}

[Mission(MissionType.Stage_Last_Clear)]
public class Mission_StageLastClear : Mission
{
    public Mission_StageLastClear(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Stage_clear)
            .Subscribe((mission) =>
            {
                SetProgress();
            }).AddTo(base._disposables);

        SetProgress();
    }

    public void SetProgress()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        int lastCleared = stageDB.GetLastClearStageData().stage;
        int lastClearedWorld = stageDB.GetLastClearStageData().world;
        // if(lastCleared >= _missionData.objective)
        // {
        //     SetProgress(1);
        // }
        // SetProgress(lastCleared);
        if(lastClearedWorld > _missionData.var)
        {
            SetProgress(_missionData.objective);
        }
        else if(lastClearedWorld == _missionData.var)
        {
            SetProgress(lastCleared);
        }
        else
        {
            SetProgress(0);
        }
    }

    public override string GetDescription()
    {
        return string.Format("스테이지 {0}-{1} 클리어", _missionData.var, _missionData.objective);
    }

    public override string GetMissionPage()
    {
        return "Lobby_StageArtifact";
    }
}

[Mission(MissionType.Stage_artifact_get)]
public class Mission_StageArtifactGet : Mission
{
    public Mission_StageArtifactGet(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Stage_artifact_get)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            }).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "스테이지 아티팩트 획득";
    }

    public override string GetMissionPage()
    {
        return "Lobby_StageArtifact";
    }
}

[Mission(MissionType.Attribute_3_max_level)]
public class Mission_Attribute3MaxLevel : Mission
{
    public Mission_Attribute3MaxLevel(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Attribute_3_max_level)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            }).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "속성 3개 최대 레벨 달성";
    }

    public override string GetMissionPage()
    {
        return "Lobby_StageArtifact";
    }
}


[Mission(MissionType.Legend_artifact_full_one_nemo)]
public class Mission_LegendArtifactFullOneNemo : Mission
{
    public Mission_LegendArtifactFullOneNemo(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Legend_artifact_full_one_nemo)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            }).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "전설 아티팩트 3개를 하나의 네모가 장착";
    }

    public override string GetMissionPage()
    {
        return "Lobby_StageArtifact";
    }
}

[Mission(MissionType.Relics_artifact_full_one_nemo)]
public class Mission_RelicsArtifactFullOneNemo : Mission
{
    public Mission_RelicsArtifactFullOneNemo(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Relics_artifact_full_one_nemo)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            }).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "유물 아티팩트 3개를 하나의 네모가 장착";
    }

    public override string GetMissionPage()
    {
        return "Lobby_StageArtifact";
    }
}

[Mission(MissionType.Hardmode_stage_last_clear)]
public class Mission_HardmodeStageLastClear : Mission
{
    public Mission_HardmodeStageLastClear(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Stage_clear)
            .Subscribe((mission) =>
            {
                SetProgress();
            }).AddTo(base._disposables);

        SetProgress();
    }

    public void SetProgress()
    {
        StageDB stageDB = DatabaseCenter.Get<HardStageDB>();
        int lastCleared = stageDB.GetLastClearStageData().stage;
        int lastClearedWorld = stageDB.GetLastClearStageData().world;
        // if(lastCleared >= _missionData.objective)
        // {
        //     SetProgress(1);
        // }
        // SetProgress(lastCleared);
        if(lastClearedWorld > _missionData.var)
        {
            SetProgress(_missionData.objective);
        }
        else if(lastClearedWorld == _missionData.var)
        {
            SetProgress(lastCleared);
        }
        else
        {
            SetProgress(0);
        }
    }

    public override string GetDescription()
    {
        return string.Format("하드모드 스테이지 {0}-{1} 클리어", _missionData.var, _missionData.objective);
    }

    public override string GetMissionPage()
    {
        return "Lobby_StageArtifact";
    }
}



[Mission(MissionType.Another_story_last_clear)]
public class Mission_AnotherStoryLastClear : Mission
{
    public Mission_AnotherStoryLastClear(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Another_story_last_clear)
            .Subscribe((mission) =>
            {
                SetProgress();
            }).AddTo(base._disposables);

        SetProgress();
    }

    public void SetProgress()
    {
        AnotherStageDBFactory anotherStageDBFactory = DatabaseCenter.Get<AnotherStageDBFactory>();
        AnotherStoryStageDB anotherStoryStageDB = anotherStageDBFactory.GetAnotherStoryStageDB(_missionData.var);
        int lastCleared = anotherStoryStageDB.GetLastClearStageData().stage;
        // if(lastCleared >= _missionData.objective)
        // {
        //     SetProgress(1);
        // }
        // SetProgress(lastCleared);
        SetProgress(lastCleared);
    }

    public override string GetDescription()
    {
        AnotherStageInfoDatabaseFactory anotherStageInfoDatabaseFactory = DatabaseCenter.Get<AnotherStageInfoDatabaseFactory>();
        AnotherStoryThemaInfoDatabase anotherStoryThemaInfoDatabase = DatabaseCenter.Get<AnotherStoryThemaInfoDatabase>();

        var info = anotherStoryThemaInfoDatabase.GetAnotherStoryInfo(_missionData.var);
        return string.Format("{0} {1} 클리어", info.name, _missionData.objective);
    }

    public override string GetMissionPage()
    {
        return "Lobby_StageArtifact";
    }
}