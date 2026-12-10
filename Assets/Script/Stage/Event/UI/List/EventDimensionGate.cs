using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventDimensionGate : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;

    public override void SelectUI()
    {
        BindChanceChoice(YesButton, 0, 70);

        NoButton.onClick.RemoveAllListeners();
        NoButton.onClick.AddListener(() =>
        {
            EndEvent();
        });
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
                StageBlessing[] blessing;
                int ran = StageSeedSystem.RandomInt(0, 10);
                if (ran < 2)
                    blessing = StageBinder.stageBlessingController.GetBlessingsToRarity(BlessingRarity.Legendary,true);
                else if (ran < 5)
                    blessing = StageBinder.stageBlessingController.GetBlessingsToRarity(BlessingRarity.Epic);
                else
                    blessing = StageBinder.stageBlessingController.GetBlessingsToRarity(BlessingRarity.Common);
                List<IResultObj> resultList = new List<IResultObj>();
                resultList.Add(new StageResultBlessing.BlessingData
                {
                    id = blessing[StageSeedSystem.RandomInt(0, blessing.Length)].Id,
                });
                eventResultObj.Init(SteamText.T("stage.EventDimensionGate.1"), SteamText.T("stage.EventDimensionGate.2"), true, resultList: resultList);
            }
            else
            {
                eventResultObj.Init(SteamText.T("stage.EventDimensionGate.1"), SteamText.T("stage.EventDimensionGate.3"), false);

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
