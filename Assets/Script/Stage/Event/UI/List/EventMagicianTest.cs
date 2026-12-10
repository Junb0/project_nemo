using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventMagicianTest : StageEventObjUI
{
    [SerializeField] private Button YesButton;
    [SerializeField] private Button NoButton;

    private System.IDisposable disposable;

    private int artifactId;
    public override void SelectUI()
    {
        YesButton.onClick.AddListener(() =>
        {
            eventState = EventState.Processing;
            BossWave bossWave = new BossWave();
            bossWave.bossID = 1003;
            StageBinder.stageActSystem.StartEventWave(bossWave, StageBinder.stageEventSystem.waveIndex);
            HideUI();
            disposable = StageBinder.stageActSystem.onEndEventSubject.Subscribe(_ =>
            {
                result.id = 0;
                result.isSuccess = true;
                ShowEventProgressUISkip();
                disposable.Dispose();
            }).AddTo(this);
        });

        NoButton.onClick.AddListener(() =>
        {
            // Handle No button click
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
            BlessingRarity blessingRarity = (BlessingRarity)StageSeedSystem.RandomInt(1,4);
            StageBlessing[] blessing = StageBinder.stageBlessingController.GetBlessingsToRarity(blessingRarity,true);
            List<IResultObj> resultList = new List<IResultObj>();
            resultList.Add(new StageResultBlessing.BlessingData
            {
                id = blessing[StageSeedSystem.RandomInt(0, blessing.Length)].Id,
            });
            eventResultObj.Init(SteamText.T("stage.EventMagicianTest.1"), SteamText.T("stage.EventMagicianTest.2"), true, resultList:resultList);
        }
    }
    /*
    public override void ResultUI()
    {
        resultText.text = "승리";
        descText.text = "전설의 파이터에게 가르침을 받았습니다.";

        int id = StageBinder.stageTraitController.RandomLevelUp(2);
        TraitInfoDB traitInfoDB = DatabaseCenter.Get<TraitInfoDB>();
        if (id == -1)
        {
            traitText.text = "축복의 원인으로 인해 레벨업에 실패하였습니다.";
        }
        else
        {
            traitText.text = traitInfoDB.TraitDic[id].name + "이(가) 레벨업 하였습니다.";
        }

        CloseButtonActive();


    }*/

    public void End()
    {
        EndEvent();
    }
}
