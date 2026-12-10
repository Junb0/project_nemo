using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventDriftingCargoShip : StageEventObjUI
{
    [SerializeField] private Button YesButton;

    public override void SelectUI()
    {
        BindSureChoice(YesButton, 0);
    }
    public override Button GetMainButton()
    {
        return YesButton;
    }
    public override void ResultUI()
    {
        if (result.id == 0)
        {
            List<IResultObj> resultList = new List<IResultObj>();
            int count = 1 + StageSeedSystem.RandomInt(0, 3);
            for (int i = 0; i < count; i++)
            {
                int r = StageSeedSystem.RandomInt(0, 100);
                int grade;
                if (r < 40) grade = 2;
                else if (r < 80) grade = 3;
                else grade = 4;

                resultList.Add(new StageResultArtifact.ArtifactData
                {
                    id = -1,
                    grade = grade
                });
            }
            eventResultObj.Init(SteamText.T("stage.EventDriftingCargoShip.1"), SteamText.T("stage.EventDriftingCargoShip.2"), true, resultList: resultList);
        }
    }

    public void End()
    {
        EndEvent();
    }
}
