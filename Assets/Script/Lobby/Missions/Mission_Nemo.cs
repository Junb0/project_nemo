using UniRx;

[Mission(MissionType.Nemo_gacha)]
public class Mission_CommonHeroRecruit : Mission
{
    public Mission_CommonHeroRecruit(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Nemo_gacha)
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            }).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "네모 뽑기";
    }


    public override string GetMissionPage()
    {
        return "Lobby_Shop";
    }
}

[Mission(MissionType.Have_nemo_level_over_count)]
public class Mission_HaveNemoLevelOverCount : Mission
{
    public Mission_HaveNemoLevelOverCount(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        CheckProgress();

        UserNemoDB heroDB = DatabaseCenter.Get<UserNemoDB>();
        heroDB.OnChangeLevelData.Subscribe(_ => 
        {
            CheckProgress();
        }).AddTo(base._disposables);
    }

    public override void Start()
    {
        CheckProgress();
    }

    public void CheckProgress()
    { 
        UserNemoDB heroDB = DatabaseCenter.Get<UserNemoDB>();

        int count = heroDB.GetNemoCountWithLevelOver(_missionData.var);
        SetProgress(count);
    }

    public override string GetDescription()
    {
        return _missionData.var + "레벨 이상 네모" + _missionData.objective + "개 보유";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Hero";
    }
}

[Mission(MissionType.Have_nemo_grade_over_count)]
public class Mission_HaveNemoGradeOverCount : Mission
{
    public Mission_HaveNemoGradeOverCount(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        CheckProgress();

        UserNemoDB heroDB = DatabaseCenter.Get<UserNemoDB>();
        heroDB.OnChangeGradeData.Subscribe(_ => 
        {
            CheckProgress();
        }).AddTo(base._disposables);
    }

    public override void Start()
    {
        CheckProgress();
    }

    public void CheckProgress()
    { 
        UserNemoDB heroDB = DatabaseCenter.Get<UserNemoDB>();

        int count = heroDB.GetNemoCountWithGradeOver(_missionData.var);
        SetProgress(count);
    }

    public override string GetDescription()
    {
        return _missionData.var + "성 이상 네모" + _missionData.objective + "개 보유";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Hero";
    }
}

[Mission(MissionType.Have_level_nemo)]
public class Mission_HaveLevelNemo : Mission
{
    public Mission_HaveLevelNemo(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        CheckProgress();

        UserNemoDB heroDB = DatabaseCenter.Get<UserNemoDB>();
        heroDB.OnChangeLevelData.Subscribe(_ => 
        {
            CheckProgress();
        }).AddTo(base._disposables);
    }
    public override void Start()
    {
        CheckProgress();
    }

    public void CheckProgress()
    { 
        UserNemoDB heroDB = DatabaseCenter.Get<UserNemoDB>();

        int count = heroDB.GetNemoCountWithLevelOver(_missionData.var);
        SetProgress(count);
    }

    public override string GetDescription()
    {
        return "아무 네모나 " + _missionData.var + "레벨 달성";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Hero";
    }
}

[Mission(MissionType.Deckpower)]
public class Mission_DeckPower : Mission
{
    public Mission_DeckPower(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        CheckProgress();
        
        DeckPowerCounter.NowPowerProperty
            .Subscribe(power => 
            {
                CheckProgress();
            }).AddTo(base._disposables);
    }
    public override void Start()
    {
        CheckProgress();
    }

    public void CheckProgress()
    { 
        if(base.Progress.Value < DeckPowerCounter.NowPowerProperty.Value)
            SetProgress(DeckPowerCounter.NowPowerProperty.Value);
    }

    public override string GetDescription()
    {
        return "네모 편성의 전투력 달성";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Hero";
    }
}

[Mission(MissionType.Have_star_record_option_count)]
public class Mission_HaveStarRecordOptionCount : Mission
{
    public Mission_HaveStarRecordOptionCount(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        CheckProgress();

        NemoCollectDB collectDB = DatabaseCenter.Get<NemoCollectDB>();
        collectDB.OnCollectSubject.Subscribe(_ => 
        {
            CheckProgress();
        }).AddTo(base._disposables);
    }

    public override void Start()
    {
        CheckProgress();
    }

    public void CheckProgress()
    { 
        
        NemoCollectDB collectDB = DatabaseCenter.Get<NemoCollectDB>();
        int count = collectDB.GetHasOptionCount();
        SetProgress(count);
        
    }

    public override string GetDescription()
    {
        return "별의 기록 옵션 " + _missionData.objective + "개 이상 보유";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Hero";
    }
}