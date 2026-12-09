using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventDesertFindNiddle: StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;

    public override void SelectUI()
    {
        BindSureChoice(YesButton, 0);

        BindChanceChoice(NoButton, 1, 10);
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

                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Damage,
                    value = 20f,
                    plus = true,
                });
                eventResultObj.Init("사막에서 바늘찾기", "휴식은 언제나 중요하죠.", true, resultList: resultList);
            }
        }
        else if (result.id == 1)
        {
            if (result.isSuccess)
            {
                List<IResultObj> resultList = new List<IResultObj>();
                for (int i = 0; i < 5; i++)
                {
                    ArtifactInfoDB artifactInfo = DatabaseCenter.Get<ArtifactInfoDB>();
                    ArtifactInfoDB.Artifact[] artifacts;
                    int r = StageSeedSystem.RandomInt(0, 10);
                    if (r < 3)
                        artifacts = artifactInfo.GetArtifactsToGrade(4);
                    else if(r < 7)
                        artifacts = artifactInfo.GetArtifactsToGrade(3);
                    else
                        artifacts = artifactInfo.GetArtifactsToGrade(2);
                    resultList.Add(new StageResultArtifact.ArtifactData
                    {
                        id = artifacts[StageSeedSystem.RandomInt(0, artifacts.Length)].id,
                    });
                }
                eventResultObj.Init("사막에서 바늘찾기", "이거 진짜에요?", true, resultList: resultList);
            }
            else
            {
                eventResultObj.Init("사막에서 바늘찾기", "더위에 지친 네모들이 불만을 토로합니다..", false);
            }
        }
    }
    /*
    public override void ResultUI()
    {
        if (type == 0)
        {
            resultText.text = "성공";
            descText.text = "달콤한 향기가 네모들을 감쌉니다.(모든 네모 체력↑)";


            for (int pos = 0; pos < StageBinder.namoDeckCreate.DeckNamoList.Count; pos++)
            {
                NemoStageStatGetter.AddStatPoint(pos, StatType.Hp);
            }
            CloseButtonActive();
        }
        else
        {
            if (Random.Range(0, 10) < 5)
            {
                resultText.text = "성공";
                descText.text = "가장 아름다운 꽃을 획득하였습니다.(모든 네모 체력↑↑)";


                for (int pos = 0; pos < StageBinder.namoDeckCreate.DeckNamoList.Count; pos++)
                {
                    NemoStageStatGetter.AddStatPoint(pos, StatType.Hp);
                    NemoStageStatGetter.AddStatPoint(pos, StatType.Hp);
                }
                CloseButtonActive();

            }
            else
            {
                resultText.text = "실패";
                descText.text = "꽃을 꺾으려 하자 끔찍한 비명소리가 들립니다..";
                int pos = Random.Range(0, StageBinder.namoDeckCreate.GetNemoCount());
                int id = StageBinder.namoDeckCreate.DeckNamoList[pos].GetId();
                NemoStageStatGetter.SubStatPoint(pos, StatType.Damage);
                NemoStageStatGetter.SubStatPoint(pos, StatType.Damage);
                NemoStageStatGetter.SubStatPoint(pos, StatType.Damage);
                NemoIcon.gameObject.SetActive(true);
                NemoIcon.SetId(id);
                NemoIcon.SetDesc("랜덤 네모 공격력↓↓↓");
                NemoIcon.FailEffect();
                CloseButtonActive();
            }
        }
    }*/

    public void End()
    {
        EndEvent();
    }
}
