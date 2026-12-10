using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventMagicTower : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;
    [SerializeField] private Button MiddleButton;

    public override void SelectUI()
    {
        BindChanceChoice(YesButton, 0, 80);

        BindChanceChoice(MiddleButton, 1, 80);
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
                eventResultObj.Init(SteamText.T("stage.EventMagicTower.1"), SteamText.T("stage.EventMagicTower.2"), true, resultList: resultList);
            }
            else
            {
                eventResultObj.Init(SteamText.T("stage.EventMagicTower.1"), SteamText.T("stage.EventMagicTower.3"), false);
            }
        }
        else if (result.id == 1)
        {
            if (result.isSuccess)
            {
                List<IResultObj> resultList = new List<IResultObj>();
                for (int i = 0; i < 1; i++)
                {
                    BlessingRarity blessingRarity = (BlessingRarity)1;
                    int r = StageSeedSystem.RandomInt(0, 100);
                    if (r < 25)
                        blessingRarity = BlessingRarity.Common;
                    else if (r < 55)
                        blessingRarity = BlessingRarity.Epic;
                    else
                        blessingRarity = BlessingRarity.Legendary;

                    StageBlessing[] blessing = StageBinder.stageBlessingController.GetBlessingsToRarity(blessingRarity, true);
                    resultList.Add(new StageResultBlessing.BlessingData
                    {
                        id = blessing[StageSeedSystem.RandomInt(0, blessing.Length)].Id,
                    });
                }
                eventResultObj.Init(SteamText.T("stage.EventMagicTower.1"), SteamText.T("stage.EventMagicTower.4"), true, resultList: resultList);
            }
            else
            {
                eventResultObj.Init(SteamText.T("stage.EventMagicTower.1"), SteamText.T("stage.EventMagicTower.5"), false);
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
