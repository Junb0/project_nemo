using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventSacrifice : StageEventObjUI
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
    public void Page2()//이것도 일반화 시키기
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
        EventBroadcaster.Broadcast<AutoDataUnit>(
            new AutoDataUnit
            {
                autoDataType = AutoDataType.UNIT,
                unitType = AutoUnitType.HPKING
            });
    }
    /*
    public override void ResultUI()
    {
        if (Random.Range(0, 10) < 7)
        {
            resultText.text = "성공";
            descText.text = "제물을 바치자 성소가 이에 응답합니다.";
            int pos = Random.Range(0, StageBinder.namoDeckCreate.GetNemoCount());
            int id = StageBinder.namoDeckCreate.DeckNamoList[pos].GetId();
            NemoStageStatGetter.SubStatPoint(pos, StatType.Hp);
            NemoIcon.SetId(id);
            NemoIcon.SetDesc("랜덤 네모 최대체력↓");
            NemoIcon.FailEffect();
            StageSelectUnitUI stageSelectUnitUI = StageSelectUnitUI.Instance;

            stageSelectUnitUI.SelectUnit();
            stageSelectUnitUI.OnClickSubject.Subscribe(_ =>
            {
                NemoStageStatGetter.AddStatPoint(_, StatType.Damage);
                NemoStageStatGetter.AddStatPoint(_, StatType.Damage);
                CloseButtonActive();
            });
        }
        else
        {
            resultText.text = "실패";
            descText.text = "제물을 바쳤으나 아무런 변화가 없습니다.";
            int pos = Random.Range(0, StageBinder.namoDeckCreate.GetNemoCount());
            int id = StageBinder.namoDeckCreate.DeckNamoList[pos].GetId();
            NemoStageStatGetter.SubStatPoint(pos, StatType.Hp);
            NemoIcon.SetId(id);
            NemoIcon.SetDesc("랜덤 네모 최대체력↓");
            NemoIcon.FailEffect();
            CloseButtonActive();
        }
    }*/
    public override void ResultUI()
    {
        if (result.id == 0)
        {
            if (result.isSuccess)
            {
                List<IResultObj> resultList = new List<IResultObj>();
                if(nemoPos == -1) nemoPos = 0;
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = StageBinder.namoDeckCreate.DeckNamoList[nemoPos].GetId(),
                    isAll = false,
                    type = StatType.Damage,
                    value = 100,
                    plus = true,
                    pos = nemoPos
                });
                int pos = StageSeedSystem.RandomInt(0, StageBinder.namoDeckCreate.GetNemoCount());
                int id = StageBinder.namoDeckCreate.DeckNamoList[pos].GetId();
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = id,
                    isAll = false,
                    type = StatType.Hp,
                    value = 20,
                    plus = false,
                    pos = pos
                });

                eventResultObj.Init(SteamText.T("stage.EventSacrifice.1"), SteamText.T("stage.EventSacrifice.2"), true, resultList: resultList);
            }
            else
            {
                int pos = StageSeedSystem.RandomInt(0, StageBinder.namoDeckCreate.GetNemoCount());
                int id = StageBinder.namoDeckCreate.DeckNamoList[pos].GetId();
                List<IResultObj> resultList = new List<IResultObj>();
                resultList.Add(new StageResultNemo.NemoData
                {
                    id = id,
                    isAll = false,
                    type = StatType.Hp,
                    value = 20f,
                    plus = false,
                    pos = pos
                });
                eventResultObj.Init(SteamText.T("stage.EventSacrifice.1"), SteamText.T("stage.EventSacrifice.3"), true, resultList: resultList);
            }
        }
    }

    public void End()
    {
        EndEvent();
    }
}
