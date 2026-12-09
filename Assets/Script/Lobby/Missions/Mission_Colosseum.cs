using UniRx;

// 차원 콜로세움 미션. 진행 신호는 ColosseumEventSystem이 판이 끝날 때(ColosseumRecord.OnPlayFinished)와 허브를 열 때 보낸다.

/// <summary>콜로세움 판 수 누적.</summary>
[Mission(MissionType.Colosseum_play)]
public class Mission_ColosseumPlay : Mission
{
    public Mission_ColosseumPlay(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Colosseum_play)
            .Subscribe(mission => AddProgress(mission.count)).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "차원 콜로세움 " + _missionData.objective + "회 도전";
    }
}

/// <summary>한 판에 보스 N마리 격파(최고 기록).</summary>
[Mission(MissionType.Colosseum_kills_one_run)]
public class Mission_ColosseumKillsOneRun : Mission
{
    public Mission_ColosseumKillsOneRun(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Colosseum_kills_one_run)
            .Subscribe(mission =>
            {
                if (Progress.Value >= mission.count) return;
                SetProgress(mission.count);
            }).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "차원 콜로세움 한 판에 보스 " + _missionData.objective + "마리 격파";
    }
}

/// <summary>N바퀴 진입(최고 기록).</summary>
[Mission(MissionType.Colosseum_lap)]
public class Mission_ColosseumLap : Mission
{
    public Mission_ColosseumLap(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Colosseum_lap)
            .Subscribe(mission =>
            {
                if (Progress.Value >= mission.count) return;
                SetProgress(mission.count);
            }).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "차원 콜로세움 " + _missionData.objective + "바퀴 진입";
    }
}

/// <summary>콜로세움 허브 방문.</summary>
[Mission(MissionType.Colosseum_visit)]
public class Mission_ColosseumVisit : Mission
{
    public Mission_ColosseumVisit(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Colosseum_visit)
            .Subscribe(mission => AddProgress(mission.count)).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "차원 콜로세움 방문";
    }
}

/// <summary>콜로세움을 플레이한 날 수 누적.</summary>
[Mission(MissionType.Colosseum_play_days)]
public class Mission_ColosseumPlayDays : Mission
{
    public Mission_ColosseumPlayDays(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Colosseum_play_days)
            .Subscribe(mission => AddProgress(mission.count)).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "차원 콜로세움 " + _missionData.objective + "일 플레이";
    }
}
