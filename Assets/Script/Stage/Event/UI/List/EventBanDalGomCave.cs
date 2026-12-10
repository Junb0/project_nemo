using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventBanDalGomCave : StageEventObjUI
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
            BattleWave battleWave = new BattleWave();

            battleWave.enemyIDs = new List<BattleWave.Data>();
            for (int i = 0; i < 3; i++)
                battleWave.enemyIDs.Add(new BattleWave.Data
                {
                    id = 1004,
                    size = 1.5f,
                    hp = 6,
                    attack = 1.5f
                });

            for (int i = 0; i < 5; i++)
                battleWave.enemyIDs.Add(new BattleWave.Data
                {
                    id = 1004,
                    size = 1,
                    hp = 2,
                    attack = 1
                });
            battleWave.form = new Form();
            battleWave.form.posList = new List<int>() { 13, 15, 17, 31, 33, 35, 37, 39 };
            StageBinder.stageActSystem.StartEventWave(battleWave, StageBinder.stageEventSystem.waveIndex);
            HideUI();
            disposable = StageBinder.stageActSystem.onEndEventSubject.Subscribe(_ =>
            {
                result.id = 0;
                result.isSuccess = true;
                ShowEventProgressUISkip();
                disposable?.Dispose();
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
            List<IResultObj> resultList = new List<IResultObj>();
                int id = 0;

                int r = StageSeedSystem.RandomInt(2, 4);
                ArtifactInfoDB.Artifact[] arr = DatabaseCenter.Get<ArtifactInfoDB>().GetArtifactsToGrade(r);
                id = arr[StageSeedSystem.RandomInt(0, arr.Length)].id;
                

                resultList.Add(new StageResultArtifact.ArtifactData
                {
                    id = -1,
                    grade = 3
                });
                resultList.Add(new StageResultArtifact.ArtifactData
                {
                    id = -1,
                    grade = 3
                });
            eventResultObj.Init(SteamText.T("stage.EventBanDalGomCave.1"), SteamText.T("stage.EventBanDalGomCave.2"), true, resultList:resultList);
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
