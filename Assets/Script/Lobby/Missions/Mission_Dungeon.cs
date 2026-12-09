using UniRx;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using System.Data.Common;
using System;

[Mission(MissionType.Main_stage_clear_var)]
public class Mission_MainStageClearVar : Mission
{
    public Mission_MainStageClearVar(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        CheckProgress();

        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        stageDB.OnLastClearStageChanged.Subscribe(_ => 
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
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        var lastCleared = stageDB.GetLastClearStageData();

        if(lastCleared.stage >=  _missionData.var)
        {
            AddProgress(1);
        }
    }


    public override string GetMissionPage()
    {
        return "Lobby_Main";
    }
}

[Mission(MissionType.Slime_dungeon_last_clear)]
public class Mission_DailyDungeonLastClear : Mission
{
    public Mission_DailyDungeonLastClear(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        CheckProgress();

        DailyDungeonDB dailyDungeonDB = DatabaseCenter.Get<DailyDungeonDB>();
        dailyDungeonDB.OnLastClearStageChanged.Subscribe(_ => 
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
        DailyDungeonDB dailyDungeonDB = DatabaseCenter.Get<DailyDungeonDB>();
        int lastCleared = dailyDungeonDB.GetLastClearStage((DailyDungeonDB.DailyDungeonType.Slime));

        // if(lastCleared >=  _missionData.objective)
        // {
        //     SetProgress(1);
        // }
        SetProgress(lastCleared - 1);
    }

    public override string GetMissionPage()
    {
        return "Lobby_DailyDungeon";
    }

    public override string GetDescription()
    {
        return "킹슬라임 토벌작전 " + _missionData.objective + "단계 클리어";
    }
}

[Mission(MissionType.Fight_dungeon_last_clear)]
public class Mission_FightDungeonLastClear : Mission
{
    public Mission_FightDungeonLastClear(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        CheckProgress();

        DailyDungeonDB dailyDungeonDB = DatabaseCenter.Get<DailyDungeonDB>();
        dailyDungeonDB.OnLastClearStageChanged.Subscribe(_ => 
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
        DailyDungeonDB dailyDungeonDB = DatabaseCenter.Get<DailyDungeonDB>();
        int lastCleared = dailyDungeonDB.GetLastClearStage((DailyDungeonDB.DailyDungeonType.Fight));

        // if(lastCleared >= _missionData.objective)
        // {
        //     SetProgress(1);
        // }
        SetProgress(lastCleared - 1);
    }

    public override string GetMissionPage()
    {
        return "Lobby_DailyDungeon";
    }

    public override string GetDescription()
    {
        return "파이터 군단의 습격 " + _missionData.objective + "단계 클리어";
    }
}

[Mission(MissionType.Devil_dungeon_last_clear)]
public class Mission_DevilDungeonLastClear : Mission
{
    public Mission_DevilDungeonLastClear(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        CheckProgress();

        DailyDungeonDB dailyDungeonDB = DatabaseCenter.Get<DailyDungeonDB>();
        dailyDungeonDB.OnLastClearStageChanged.Subscribe(_ => 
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
        DailyDungeonDB dailyDungeonDB = DatabaseCenter.Get<DailyDungeonDB>();
        int lastCleared = dailyDungeonDB.GetLastClearStage((DailyDungeonDB.DailyDungeonType.Devil));

        // if(lastCleared >=  _missionData.objective)
        // {
        //     SetProgress(1);
        // }
        SetProgress(lastCleared - 1);
    }

    public override string GetMissionPage()
    {
        return "Lobby_DailyDungeon";
    }

    public override string GetDescription()
    {
        return "악마성 대탈출 " + _missionData.objective + "단계 클리어";
    }
}