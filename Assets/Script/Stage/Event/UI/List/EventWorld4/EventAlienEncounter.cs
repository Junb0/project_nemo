using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventAlienEncounter : StageEventObjUI
{
    [SerializeField] private Button CommunicateButton; // 교신한다
    [SerializeField] private Button AttackButton;       // 공격한다
    [SerializeField] private Button BackButton;
    [SerializeField] private GameObject[] firstObjects;
    [SerializeField] private GameObject[] secondObjects;

    private int nemoPos = -1;

    public override void SelectUI()
    {
        Page1();

        BindSureChoice(CommunicateButton, 0);

        AttackButton.onClick.RemoveAllListeners();
        AttackButton.onClick.AddListener(() =>
        {
            Page2();
        });
    }

    public void Page1()
    {
        foreach (var obj in firstObjects) obj.SetActive(true);
        foreach (var obj in secondObjects) obj.SetActive(false);
    }

    public void Page2()
    {
        foreach (var obj in firstObjects) obj.SetActive(false);
        foreach (var obj in secondObjects) obj.SetActive(true);

        BackButton.onClick.RemoveAllListeners();

        StageSelectUnitUI stageSelectUnitUI = StageSelectUnitUI.Instance;
        stageSelectUnitUI.SelectUnit();
        stageSelectUnitUI.OnClickSubject.Subscribe(_ =>
        {
            nemoPos = _;
            result.id = 1;
            result.isSuccess = StageSeedSystem.RandomInt(0, 100) < GetEventChance(50);
            ShowEventProgressUI();
        });
        BackButton.onClick.AddListener(() =>
        {
            stageSelectUnitUI.ClosePanel();
            Page1();
        });

        EventBroadcaster.Broadcast<AutoDataUnit>(new AutoDataUnit
        {
            autoDataType = AutoDataType.UNIT,
            unitType = AutoUnitType.ATTKING
        });
    }

    public override Button GetMainButton()
    {
        return CommunicateButton;
    }

    public override void ResultUI()
    {
        if (result.id == 0)
        {
            for (int i = 0; i < StageBinder.namoDeckCreate.GetNemoCount(); i++)
            {
                NemoOtherStat.AddStat(i, NamoStat.StatType.k_Shield, 1);
            }
            eventResultObj.Init(SteamText.T("stage.EventAlienEncounter.1"), SteamText.T("stage.EventAlienEncounter.2"), true);
        }
        else if (result.id == 1)
        {
            if (result.isSuccess)
            {
                if (nemoPos == -1) nemoPos = 0;
                NemoOtherStat.AddStat(nemoPos, NamoStat.StatType.k_Grow, 3);
                eventResultObj.Init(SteamText.T("stage.EventAlienEncounter.1"), SteamText.T("stage.EventAlienEncounter.3"), true);
            }
            else
            {
                eventResultObj.Init(SteamText.T("stage.EventAlienEncounter.1"), SteamText.T("stage.EventAlienEncounter.4"), false);
            }
        }
    }

    public void End()
    {
        EndEvent();
    }
}
