using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventTwoBox : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;


    int type = 0;
    public override void SelectUI()
    {
        BindChanceChoice(YesButton, 0, 50);

        BindSureChoice(NoButton, 1);
    }
    public override Button GetMainButton()
    {
        return YesButton;
    }
    public override void ResultUI()
    {

        if (result.id == 0)
        {
            if (result.isSuccess)
            {
                List<IResultObj> resultList = new List<IResultObj>();
                for (int i = 0; i < 2; i++)
                {
                int grade = 2;
                int r = StageSeedSystem.RandomInt(0, 10);
                if (r< 2)
                {
                    grade = 4;
                }//전설
                else if (r < 6)
                {
                    grade = 3;
                }
                else
                {
                    grade = 2;
                }

                resultList.Add(new StageResultArtifact.ArtifactData
                {
                    id = -1,
                    grade = grade
                });
                }
                eventResultObj.Init(SteamText.T("stage.EventTwoBox.1"), SteamText.T("stage.EventTwoBox.2"), true, resultList: resultList);
            }
            else
            {
                eventResultObj.Init(SteamText.T("stage.EventTwoBox.1"), SteamText.T("stage.EventTwoBox.3"), false);
            }

        }
        else if (result.id == 1)
        {
            List<IResultObj> resultList = new List<IResultObj>();
                int grade = 2;
                int r = StageSeedSystem.RandomInt(0, 10);
                if (r< 2)
                {
                    grade = 4;
                }//전설
                else if (r < 6)
                {
                    grade = 3;
                }
                else
                {
                    grade = 2;
                }

                resultList.Add(new StageResultArtifact.ArtifactData
                {
                    id = -1,
                    grade = grade
                });
            eventResultObj.Init(SteamText.T("stage.EventTwoBox.1"), SteamText.T("stage.EventTwoBox.4"), true, resultList: resultList);
        }
    }
    /*
    public override void ResultUI()
    {
        if (type == 0)
        {
            if (Random.Range(0, 10) < 3)
            {
                resultText.text = "성공";
                descText.text = "섬세한 상자를 열어 값진 보물을 획득했습니다.";

                int id = 0;
                if (Random.Range(0, 10) < 3)
                {
                    ArtifactInfoDB.Artifact[] arr = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(3);
                    id = arr[Random.Range(0, arr.Length)].id;
                }//전설
                else
                {
                    ArtifactInfoDB.Artifact[] arr = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(2);
                    id = arr[Random.Range(0, arr.Length)].id;
                }
                artifactIconButton.SetId(id);
                artifactImageIcon.SetId(id);

                StageSelectUnitUI stageSelectUnitUI = StageSelectUnitUI.Instance;

                stageSelectUnitUI.SelectUnitArtifact("아티팩트를 착용할 네모를 선택하세요.");
                stageSelectUnitUI.OnClickSubject.Subscribe(_ =>
                {
                    NemoStageStatGetter.AddArtifact(_, id);
                    CloseButtonActive();
                });
            }
            else
            {
                resultText.text = "실패";
                descText.text = "섬세한 상자를 열었으나 아무것도 들어있지 않습니다.";
                artifactIconButton.gameObject.SetActive(false);
                CloseButtonActive();
            }
        }
        else if (type == 1)
        {
            resultText.text = "성공";
            descText.text = "허름한 상자를 열어 보물을 획득했습니다.";

            int id = 0;
            ArtifactInfoDB.Artifact[] arr = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(0);
            ArtifactInfoDB.Artifact[] arr2 = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(1);
            //두개 합치기
            ArtifactInfoDB.Artifact[] arr3 = new ArtifactInfoDB.Artifact[arr.Length + arr2.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                arr3[i] = arr[i];
            }
            for (int i = 0; i < arr2.Length; i++)
            {
                arr3[arr.Length + i] = arr2[i];
            }
            //랜덤으로 뽑기
            id = arr3[Random.Range(0, arr3.Length)].id;

            artifactIconButton.SetId(id);
            artifactImageIcon.SetId(id);

            StageSelectUnitUI stageSelectUnitUI = StageSelectUnitUI.Instance;

            stageSelectUnitUI.SelectUnitArtifact("아티팩트를 착용할 네모를 선택하세요.");
            stageSelectUnitUI.OnClickSubject.Subscribe(_ =>
            {
                NemoStageStatGetter.AddArtifact(_, id);
                CloseButtonActive();
            });
        }
    }*/

    public void End()
    {
        EndEvent();
    }
}
