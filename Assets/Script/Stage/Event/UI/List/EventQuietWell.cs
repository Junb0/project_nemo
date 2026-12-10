using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventQuietWell : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;
    [SerializeField] private Button BackButton;
    
    [SerializeField] private GameObject[] firstObjects;
    [SerializeField] private GameObject[] secondObjects;
    private int nemoPos;

    public override void SelectUI()
    {
        BindSureChoice(YesButton, 0);

        BindChanceChoice(NoButton, 1, 70);
    }
    public override Button GetMainButton()
    {
        return NoButton;
    }
    public override void ResultUI()
    {
        if (result.id == 0)
        {
            List<IResultObj> resultList = new List<IResultObj>();

            resultList.Add(new StageResultNemo.NemoData
            {
                id = StageBinder.namoDeckCreate.DeckNamoList[nemoPos].GetId(),
                isAll = true,
                type = StatType.Hp,
                value = 70,
                plus = true,
                pos = nemoPos
            });

            eventResultObj.Init(SteamText.T("stage.EventQuietWell.1"), SteamText.T("stage.EventQuietWell.2"), true, resultList: resultList);
        }
        else if (result.id == 1)
        {
            if (result.isSuccess)
            {
                List<IResultObj> resultList = new List<IResultObj>();
                for(int j=0;j<2;j++)
                {
                    int r = StageSeedSystem.RandomInt(0, 10);
                    int grade = 0;
                    if (r < 2)
                    {
                        grade = 4;
                    }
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
                eventResultObj.Init(SteamText.T("stage.EventQuietWell.1"), SteamText.T("stage.EventQuietWell.3"), true, resultList: resultList);
            }
            else
            {
                int pos = StageSeedSystem.RandomInt(0, StageBinder.namoDeckCreate.GetNemoCount());
                int id = StageBinder.namoDeckCreate.DeckNamoList[pos].GetId();

                List<IResultObj> resultList = new List<IResultObj>();
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = id,
                    isAll = false,
                    type = StatType.Damage,
                    value = 10,
                    plus = false,
                    pos = pos
                });
                eventResultObj.Init(SteamText.T("stage.EventQuietWell.1"), SteamText.T("stage.EventQuietWell.4"), true, resultList: resultList);
            }
        }
    }
    /*
    public override void ResultUI()
    {
        if (type == 0)
        {
            resultText.text = "성공";
            descText.text = "물을 마시자 활력이 샘솟습니다.";

            StageSelectUnitUI stageSelectUnitUI = StageSelectUnitUI.Instance;

            stageSelectUnitUI.SelectUnit("선택한 네모의 체력↑↑");
            stageSelectUnitUI.OnClickSubject.Subscribe(_ =>
            {
                NemoStageStatGetter.AddStatPoint(_, StatType.Hp);
                NemoStageStatGetter.AddStatPoint(_, StatType.Hp);
                CloseButtonActive();
            });
        }
        else
        {
            if (Random.Range(0, 10) < 5)
            {
                resultText.text = "성공";
                descText.text = "우물의 밑바닥에서 보물을 발견했습니다.";
                ArtifactInfoDB artifactInfoDB = DatabaseCenter.Get<ArtifactInfoDB>();
                ArtifactInfoDB.Artifact[] artifactList = artifactInfoDB.GetArtifactsToGrade(2);
                int id = artifactList[Random.Range(0, artifactList.Length)].id;
                artifactIconButton.SetId(id);
                artifactImageIcon.SetId(id);

                artifactIconButton.gameObject.SetActive(true);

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
                descText.text = "우물을 탐험하던 도중 감기에 걸렸습니다..";
                int pos = Random.Range(0, StageBinder.namoDeckCreate.GetNemoCount());
                int id = StageBinder.namoDeckCreate.DeckNamoList[pos].GetId();
                NemoStageStatGetter.SubStatPoint(pos, StatType.Damage);
                NemoIcon.gameObject.SetActive(true);
                NemoIcon.SetId(id);
                NemoIcon.SetDesc("랜덤 네모 공격력↓");
                NemoIcon.FailEffect();
                CloseButtonActive();
            }
        }
    }
*/
    public void End()
    {
        EndEvent();
    }
}
