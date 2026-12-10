using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventMushRoomReward : StageEventObjUI
{
    [SerializeField] private Button YesButton;

    private System.IDisposable disposable;
    private System.IDisposable disposable2;

    private int artifactId;
    private Namo bossNamo;
    private float persent = 0;
    private int level = 0;
    public override void SelectUI()
    {
        YesButton.onClick.AddListener(() =>
        {
            eventState = EventState.Processing;
            persent = 0;
            BossWave bossWave = new BossWave();
            bossWave.bossID = 3007;
            disposable2 = StageBinder.stageActSystem.OnSpawnBossSubject.Subscribe(_ =>
            {
                bossNamo = _;
                _.StatAdd(new modifierStat()            
                {
                    statType = NamoStat.StatType.Hp,
                    type = NamoStat.ModifierType.Additive,
                    value = 0.1f,
                    layer = StatLayer.FinalMultiply,
                });
                disposable2.Dispose();
            }).AddTo(this);
            StageBinder.stageActSystem.StartEventWave(bossWave, StageBinder.stageEventSystem.waveIndex);
            foreach (var i in StageBinder.stageActSystem.spawnedNamoList)
            {
                i.transform.position = new Vector3(0, 0, 0);
            }
            HideUI();
            disposable = StageBinder.stageActSystem.onEndEventSubject.Subscribe(_ =>
            {
                result.id = 0;
                result.isSuccess = true;
                ShowEventProgressUISkip();
                disposable.Dispose();
            });
            StartCoroutine(WaitForBoss());
        });
    }

    public override Button GetMainButton()
    {
        return YesButton;
    }

    IEnumerator WaitForBoss()
    {
        StageTimerBossUI.GetInstance().SetTimer(30, false);
        yield return new WaitForSeconds(30f);
        if (bossNamo != null && bossNamo.gameObject.activeSelf)
        {
            persent = bossNamo.GetHp() / bossNamo.GetHpm();
            bossNamo.GetDamage(bossNamo.GetHpm(), 100, 1, null, 100);
        }
    }
    public override void ResultUI()
    {
        if (result.id == 0)
        {
                StageTimerBossUI.GetInstance().StopTimer();
                List<IResultObj> resultList = new List<IResultObj>();

                int id = 0;
                if (persent <= 0)
                {
                    level = 6;
                }//전설
                else if(persent <= 0.25f)
                {
                    level = 5;
                }
                else if(persent <= 0.47f)
                {
                    level = 4;
                }
                else if(persent <= 0.65f)
                {
                    level = 3;
                }
                else if(persent <= 0.80f)
                {
                    level = 2;
                }
                else if(persent <= 0.92f)
                {
                    level = 1;
                }
                else
                {
                    level = 0;
                }


            resultList.Add(new StageResultNemo.NemoData
            {
                id = 0,
                isAll = true,
                type = StatType.Hp,
                value = 30f * level,
                plus = true
            });
            resultList.Add(new StageResultNemo.NemoData
            {
                id = 0,
                isAll = true,
                type = StatType.Damage,
                value = 30f * level,
                plus = true
            });

            eventResultObj.Init(SteamText.T("stage.EventMushRoomReward.1"), SteamText.T("stage.EventMushRoomReward.2"), true, resultList: resultList);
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
