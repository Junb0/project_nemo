using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventWanderingCamp : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;

    public override void SelectUI()
    {
        BindChanceChoice(YesButton, 0, 60);

        BindChanceChoice(NoButton, 1, 60);
    }
    public override Button GetMainButton()
    {
        return NoButton;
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
                eventResultObj.Init(SteamText.T("stage.EventWanderingCamp.1"), SteamText.T("stage.EventWanderingCamp.2"), true, resultList: resultList);
            }
            else
            {
                eventResultObj.Init(SteamText.T("stage.EventWanderingCamp.1"), SteamText.T("stage.EventWanderingCamp.3"), false);
            }
        }
        else if (result.id == 1)
        {
            if (result.isSuccess)
            {
                List<IResultObj> resultList = new List<IResultObj>();
                SortedSet<int> ids = new SortedSet<int>();
                int count = 0;
                for (int i = 0; i < 2; i++)
                {
                    BlessingRarity blessingRarity = (BlessingRarity)1;
                    int r = StageSeedSystem.RandomInt(0, 100);
                    if (r < 25)
                        blessingRarity = BlessingRarity.Common;
                    else if (r < 60)
                        blessingRarity = BlessingRarity.Epic;
                    else
                        blessingRarity = BlessingRarity.Legendary;

                    StageBlessing[] blessing = StageBinder.stageBlessingController.GetBlessingsToRarity(blessingRarity, true);
                    int id = blessing[StageSeedSystem.RandomInt(0, blessing.Length)].Id;
                    if (ids.Contains(id))
                    {
                        if (count > 50)
                        {
                            resultList.Add(new StageResultBlessing.BlessingData
                            {
                                id = id,
                            });
                            break;
                        }
                        count++;
                        i--;
                        continue;
                    }
                    ids.Add(id);
                    resultList.Add(new StageResultBlessing.BlessingData
                    {
                        id = id,
                    });
                }
                eventResultObj.Init(SteamText.T("stage.EventWanderingCamp.1"), SteamText.T("stage.EventWanderingCamp.4"), true, resultList: resultList);
            }
            else
            {
                eventResultObj.Init(SteamText.T("stage.EventWanderingCamp.1"), SteamText.T("stage.EventWanderingCamp.5"), false);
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
