using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventBlazingStarSystem : StageEventObjUI
{
    [SerializeField] private Button ExploreButton; // 탐색한다
    [SerializeField] private Button DiveButton;     // 뛰어든다

    private const int FireKeyword = 1102;

    public override void SelectUI()
    {
        BindSureChoice(ExploreButton, 0);

        BindChanceChoice(DiveButton, 1, 70);
    }

    public override Button GetMainButton()
    {
        return ExploreButton;
    }

    private int GetRandomFireArtifactId()
    {
        ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();

        StageWorldDataBase stageWorldDataBase = DatabaseCenter.Get<StageWorldDataBase>();
        List<int> worldArtifacts = stageWorldDataBase.GetWorldArtifacts(NormalStageSystem.GetStageWorld(), NormalStageSystem.stageInfo.isHardMode);

        List<int> fireArtifacts = new List<int>();
        foreach (var artifact in artifactInfoDB.ArtifactDic.Values)
        {
            if (artifact.keywords.Exists(k => k.keyword == FireKeyword) && worldArtifacts.Contains(artifact.id))
            {
                fireArtifacts.Add(artifact.id);
            }
        }

        if (fireArtifacts.Count == 0)
        {
            // 현재 월드에 화염 속성 아티팩트가 없을 경우: 등급 기반으로 폴백
            int r = StageSeedSystem.RandomInt(0, 100);
            int grade = r < 40 ? 2 : (r < 80 ? 3 : 4);
            ArtifactInfoDB.Artifact[] arr = artifactInfoDB.GetArtifactsToGrade(grade);
            return arr[StageSeedSystem.RandomInt(0, arr.Length)].id;
        }

        return fireArtifacts[StageSeedSystem.RandomInt(0, fireArtifacts.Count)];
    }

    public override void ResultUI()
    {
        if (result.id == 0)
        {
            List<IResultObj> resultList = new List<IResultObj>();
            resultList.Add(new StageResultArtifact.ArtifactData
            {
                id = GetRandomFireArtifactId()
            });
            eventResultObj.Init(SteamText.T("stage.EventBlazingStarSystem.1"), SteamText.T("stage.EventBlazingStarSystem.2"), true, resultList: resultList);
        }
        else if (result.id == 1)
        {
            if (result.isSuccess)
            {
                List<IResultObj> resultList = new List<IResultObj>();
                resultList.Add(new StageResultArtifact.ArtifactData
                {
                    id = GetRandomFireArtifactId()
                });
                resultList.Add(new StageResultArtifact.ArtifactData
                {
                    id = GetRandomFireArtifactId()
                });
                eventResultObj.Init(SteamText.T("stage.EventBlazingStarSystem.1"), SteamText.T("stage.EventBlazingStarSystem.3"), true, resultList: resultList);
            }
            else
            {
                eventResultObj.Init(SteamText.T("stage.EventBlazingStarSystem.1"), SteamText.T("stage.EventBlazingStarSystem.4"), false);
            }
        }
    }

    public void End()
    {
        EndEvent();
    }
}
