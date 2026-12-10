using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventPreasure : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;

    private bool artifact;
    private bool bless;

    public override void SelectUI()
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        float value = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.StartStageLegendaryArtifact).value1;
        artifact = StageSeedSystem.RandomInt(0, 100) < (int)value;
        value = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.StartStageRandomTrait).value1;
        bless = StageSeedSystem.RandomInt(0, 100) < (int)value;
        YesButton.onClick.RemoveAllListeners();
        YesButton.onClick.AddListener(() =>
        {
            result.id = 0;
            result.isSuccess = artifact || bless;
            ShowEventProgressUI();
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
                if (artifact)
                {
                    
                    ArtifactInfoDB.Artifact[] arr = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(3);

                    resultList.Add(new StageResultArtifact.ArtifactData
                    {
                        id = arr[StageSeedSystem.RandomInt(0, arr.Length)].id
                    });
                }
                if (bless)
                {
                    resultList.Add(new StageResultTrait.TraitData
                    {
                        id = 0,
                        random = true,
                        level = 1
                    });
                }
                string desc = SteamText.T("stage.EventPreasure.1");
                if (bless&&!artifact) desc = SteamText.T("stage.EventPreasure.2");
                else if(bless&&artifact) desc = SteamText.T("stage.EventPreasure.3");
                eventResultObj.Init(SteamText.T("stage.EventPreasure.4"), desc, true, resultList: resultList);
            }
            else
            {
                eventResultObj.Init(SteamText.T("stage.EventPreasure.4"), SteamText.T("stage.EventPreasure.5"), false);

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
