using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventIceStatus : StageEventObjUI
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
            List<IResultObj> resultList = new List<IResultObj>();

            int pos = StageSeedSystem.RandomInt(0, StageBinder.namoDeckCreate.GetNemoCount());
            int id = StageBinder.namoDeckCreate.DeckNamoList[pos].GetId();

            resultList.Add(new StageResultNemo.NemoData
            {
                id = id,
                isAll = false,
                type = StatType.Damage,
                value = 50,
                plus = true,
                pos = pos
            });

            eventResultObj.Init(SteamText.T("stage.EventIceStatus.1"), SteamText.T("stage.EventIceStatus.2"), true, resultList:resultList);
        }
        else if (result.id == 1)
        {
            if (result.isSuccess)
            {
                List<IResultObj> resultList = new List<IResultObj>();
                for(int i=0;i<2;i++)
                {
                int id = 0;
                int ran = StageSeedSystem.RandomInt(0, 10);
                if (ran < 3)
                    id = 4;
                else if (ran < 7)
                    id = 3;
                else
                    id = 2;

                resultList.Add(new StageResultArtifact.ArtifactData
                {
                    id = -1,
                    grade = id
                });
                }
                eventResultObj.Init(SteamText.T("stage.EventIceStatus.1"), SteamText.T("stage.EventIceStatus.3"), true, resultList: resultList);
            }
            else
            {
                int pos = StageSeedSystem.RandomInt(0, StageBinder.namoDeckCreate.GetNemoCount());
                int id = StageBinder.namoDeckCreate.DeckNamoList[pos].GetId();


                eventResultObj.Init(SteamText.T("stage.EventIceStatus.1"), SteamText.T("stage.EventIceStatus.4"), false);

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
