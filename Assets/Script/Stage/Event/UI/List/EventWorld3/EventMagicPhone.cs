using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventMagicPhone : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;
    [SerializeField] private Button BackButton;
    [SerializeField] private GameObject[] firstObjects;
    [SerializeField] private GameObject[] secondObjects;
        private int nemoPos;

    public override void SelectUI()
    {
        Page1();
        YesButton.onClick.RemoveAllListeners();
        YesButton.onClick.AddListener(() =>
        {
            result.id = 0;
            result.isSuccess = true;
            Page2();
        });

        BindChanceChoice(NoButton, 1, 70);
    }
    public override Button GetMainButton()
    {
        return NoButton;
    }
        public void Page1()
    {
        foreach (var obj in firstObjects)
        {
            obj.SetActive(true);
        }
        foreach (var obj in secondObjects)
        {
            obj.SetActive(false);
        }
    }
    public void Page2()
    {
        foreach (var obj in firstObjects)
        {
            obj.SetActive(false);
        }
        foreach (var obj in secondObjects)
        {
            obj.SetActive(true);
        }
        BackButton.onClick.RemoveAllListeners();

        StageSelectUnitUI stageSelectUnitUI = StageSelectUnitUI.Instance;
        stageSelectUnitUI.SelectUnit();
        stageSelectUnitUI.OnClickSubject.Subscribe(_ =>
        {
            nemoPos = _;
            ShowEventProgressUI();
        });
        BackButton.onClick.AddListener(() =>
        {
            stageSelectUnitUI.ClosePanel();
            Page1();
        });
    }
    public override void ResultUI()
    {
        if (result.id == 0)
        {
            List<IResultObj> resultList = new List<IResultObj>();

            int pos = nemoPos;
            int id = StageBinder.namoDeckCreate.DeckNamoList[pos].GetId();

            NemoOtherStat.AddStat(pos, NamoStat.StatType.k_Poison, 1);
            NemoOtherStat.AddStat(pos, NamoStat.StatType.k_Shield, 1);

            eventResultObj.Init(SteamText.T("stage.EventMagicPhone.1"), SteamText.T("stage.EventMagicPhone.2"), true);
        }
        else if (result.id == 1)
        {
            if (result.isSuccess)
            {
                List<IResultObj> resultList = new List<IResultObj>();
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Hp,
                    value = 50,
                    plus = true
                });
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = 0,
                    isAll = true,
                    type = StatType.Damage,
                    value = 50,
                    plus = true
                });
                eventResultObj.Init(SteamText.T("stage.EventMagicPhone.1"), SteamText.T("stage.EventMagicPhone.3"), true, resultList: resultList);
            }
            else
            {
                eventResultObj.Init(SteamText.T("stage.EventMagicPhone.1"), SteamText.T("stage.EventMagicPhone.4"), false);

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
