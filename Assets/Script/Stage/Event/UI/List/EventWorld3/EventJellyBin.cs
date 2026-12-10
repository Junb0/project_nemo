using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventJellyBin : StageEventObjUI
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
            if (result.isSuccess)
            {
                List<IResultObj> resultList = new List<IResultObj>();
                int i = StageSeedSystem.RandomInt(0, 7);
                if(i == 0)
                {   ArtifactInfoDB.Artifact[] arr = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(new int[] {2,3,4});
                    int id = arr[StageSeedSystem.RandomInt(0, arr.Length)].id;
                    resultList.Add(new StageResultArtifact.ArtifactData
                    {
                        id = id
                    });
                }
                else if(i == 1)
                {
                    List<int> traitList = StageBinder.stageTraitController.GetTraits();
                    if(traitList.Count > 0)
                    {
                        int id = traitList[StageSeedSystem.RandomInt(0, traitList.Count)];
                        resultList.Add(new StageResultTrait.TraitData
                        {
                            id = id
                        });
                    }
                    else
                    {
                        resultList.Add(new StageResultNemo.NemoData
                        {
                            id = 0,
                            isAll = true,
                            type = StatType.Damage,
                            value = 30f,
                            plus = true
                        });
                    }
                }
                else if(i == 2)
                {
                    StageBlessing[] blessingArr = StageBinder.stageBlessingController.GetBlessingsToRarity(new BlessingRarity[] {BlessingRarity.Common, BlessingRarity.Epic, BlessingRarity.Legendary});
                    StageBlessing blessing = blessingArr[StageSeedSystem.RandomInt(0, blessingArr.Length)];
                    resultList.Add(new StageResultBlessing.BlessingData
                    {
                        id = blessing.Id
                    });
                }
                else if(i==3)
                {
                    resultList.Add(new StageResultNemo.NemoData
                    {
                        id = 0,
                        isAll = true,
                        type = StatType.Damage,
                        value = 30f,
                        plus = true
                    });
                }
                else if(i==4)
                {
                    resultList.Add(new StageResultNemo.NemoData
                    {
                        id = 0,
                        isAll = true,
                        type = StatType.Hp,
                        value = 30f,
                        plus = true
                    });
                }
                else if(i==5)
                {
                    resultList.Add(new StageResultNemo.NemoData
                    {
                        id = 0,
                        isAll = true,
                        type = StatType.Damage,
                        value = 100f,
                        plus = true
                    });
                }
                else if(i==6)
                {
                    resultList.Add(new StageResultNemo.NemoData
                    {
                        id = 0,
                        isAll = true,
                        type = StatType.Hp,
                        value = 100f,
                        plus = true
                    });
                }
                eventResultObj.Init(SteamText.T("stage.EventJellyBin.1"), SteamText.T("stage.EventJellyBin.2"), true, resultList:resultList);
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
