using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;


[Mission(MissionType.Clear_event_stage)]
public class Mission_ClearEventStage : Mission
{
    public Mission_ClearEventStage(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Clear_event_stage)
            .Where(x => x.var == base._missionData.var || base._missionData.var == 0) // 필터링: var 값이 일치하는 경우에만 처리
            .Subscribe((mission) => 
            {
                AddProgress(mission.count);
            }).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "이벤트 스테이지" + GetMissionDifficultyName() + "클리어";
    }

    private string GetMissionDifficultyName()
    {
        switch (base._missionData.var)
        {
            case 1:
                return " 쉬움 ";
            case 2:
                return " 보통 ";
            case 3:
                return " 어려움 ";
            case 4:
                return " 매우 어려움 ";
            default:
                return " ";
        }
    }

    public override string GetMissionPage()
    {
        return "Lobby_StageArtifact";
    }
}


[Mission(MissionType.Event_stage_score)]
public class Mission_EventStageScore : Mission
{
    public Mission_EventStageScore(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Event_stage_score)
            .Subscribe((mission) => 
            {
                if(saveData.progress.Value >= (int)mission.count)
                    return;
                SetProgress(mission.count);
            }).AddTo(base._disposables);
    }

    public override string GetDescription()
    {
        return "이벤트 스테이지 " + this._missionData.objective + "점 달성";
    }

    public override string GetMissionPage()
    {
        return "Lobby_StageArtifact";
    }
}