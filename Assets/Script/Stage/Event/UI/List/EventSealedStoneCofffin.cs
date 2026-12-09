using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventSealedStoneCoffin : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;

    public override void SelectUI()
    {
        BindSureChoice(YesButton, 0);

        BindChanceChoice(NoButton, 1, 70);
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
                for (int i = 0; i < 1; i++)
                {
                    int grade = 2;
                    int r = StageSeedSystem.RandomInt(0, 100);
                    if (r < 20)
                        grade = 4;
                    else if (r < 60)
                        grade = 3;
                    else
                        grade = 2;
                    resultList.Add(new StageResultArtifact.ArtifactData
                    {
                        id = -1,
                        grade = grade
                    });
                }
                eventResultObj.Init("봉인된 석관", "석관의 파편 속에서 딱 하나 건질걸 찾아냈습니다.", true, resultList: resultList);
            }
        }
        else if (result.id == 1)
        {
            if (result.isSuccess)
            {
                List<IResultObj> resultList = new List<IResultObj>();
                for (int i = 0; i < 2; i++)
                {
                    int grade = 2;
                    int r = StageSeedSystem.RandomInt(0, 100);
                    if (r < 20)
                        grade = 4;
                    else if (r < 60)
                        grade = 3;
                    else
                        grade = 2;
                    resultList.Add(new StageResultArtifact.ArtifactData
                    {
                        id = -1,
                        grade = grade
                    });
                }
                eventResultObj.Init("봉인된 석관", "온전한 전리품들이 보입니다!", true, resultList: resultList);
            }
            else
            {
                List<IResultObj> resultList = new List<IResultObj>();
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Damage,
                    value = 10,
                    plus = false,
                });
                eventResultObj.Init("봉인된 석관", "석관 안에는 다량의 먼지와 연도 미상의 바이러스들만 존재합니다..", false);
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
