using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventMagician : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;

    public override void SelectUI()
    {
        BindChanceChoice(YesButton, 0, 60);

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
                NemoStageStatGetter.SetArtifactMax(StageSeedSystem.RandomInt(0, NemoStageStatGetter.GetNemoCount()), 1, "Magician Event" + Random.Range(0f, 1f));
                eventResultObj.Init("불완전한 마법진", "마법진의 지식을 습득하였습니다.(랜덤 유닛 아티팩트 슬롯 + 1)", true);
            }
            else
            {

                eventResultObj.Init("불완전한 마법진", "마법진을 밟자 강한 전기충격이 가해집니다.", false);

            }
        }
        else if (result.id == 1)
        {
            if (result.isSuccess)
            {
                int pos = StageSeedSystem.RandomInt(0, StageBinder.namoDeckCreate.GetNemoCount());
                int id = StageBinder.namoDeckCreate.DeckNamoList[pos].GetId();

                List<IResultObj> resultList = new List<IResultObj>();
                resultList.Add(new StageResultNemo.NemoData
                {
                    isAll = true,
                    type = StatType.Hp,
                    value = 50f,
                    plus = true,
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    isAll = true,
                    type = StatType.Damage,
                    value = 50f,
                    plus = true,
                });
                eventResultObj.Init("불완전한 마법진", "마법진을 지우며 통찰력을 키웠습니다.", true, resultList: resultList);
            }
            else
            {
                List<IResultObj> resultList = new List<IResultObj>();
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.FinalDamage,
                    value = 0.05f,
                    plus = false
                });
                eventResultObj.Init("불완전한 마법진", "마법진이 폭발했습니다!", false, resultList: resultList);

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
