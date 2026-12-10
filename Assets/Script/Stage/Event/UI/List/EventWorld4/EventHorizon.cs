using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class EventHorizon : StageEventObjUI
{
    [SerializeField] private Button DeclineButton;   // 돌아간다
    [SerializeField] private Button ApproachButton;  // 더 가까이 다가간다

    [Header("Approach Scene")]
    [SerializeField] private Button TakeButton;
    [SerializeField] private Button UpgradeButton;
    [SerializeField] private TMP_Text descText;
    [SerializeField] private TMP_Text persentText;
    [SerializeField] private GameObject[] scene;

    private System.IDisposable autoSubscription;

    private int stageLevel = 0;
    private readonly int[] stageTable = { 80, 80, 80 };

    public override void SelectUI()
    {
        DeclineButton.onClick.RemoveAllListeners();
        DeclineButton.onClick.AddListener(() =>
        {
            EndEvent();
        });

        ApproachButton.onClick.RemoveAllListeners();
        ApproachButton.onClick.AddListener(() =>
        {
            scene[0].SetActive(false);
            scene[1].SetActive(true);
            SelectApproachUI();

            autoSubscription = AutoSystem.GetAutoIngameSystem().onAutoReturnSubject.Subscribe(_ =>
            {
                if (_.type != AutoDataType.EVENT_OTHER)
                {
                    return;
                }
                // 정책: 항상 끝까지 진행
                UpgradeButton.onClick.Invoke();
            }).AddTo(this);
        });
    }

    public void SelectApproachUI()
    {
        if (stageLevel >= stageTable.Length)
        {
            persentText.gameObject.SetActive(false);
            UpgradeButton.gameObject.SetActive(false);
        }
        else
        {
            persentText.gameObject.SetActive(true);
            persentText.text = stageTable[stageLevel] + "%";
        }
        descText.text = SteamText.T("stage.EventHorizon.1", 10 * (stageLevel + 1), 10 * (stageLevel + 1));

        TakeButton.onClick.RemoveAllListeners();
        TakeButton.onClick.AddListener(() =>
        {
            result.id = 0;
            result.isSuccess = true;
            scene[0].SetActive(false);
            scene[1].SetActive(false);
            ShowEventProgressUI();
            autoSubscription?.Dispose();
        });

        UpgradeButton.onClick.RemoveAllListeners();
        UpgradeButton.onClick.AddListener(() =>
        {
            if (stageLevel >= stageTable.Length)
            {
                return;
            }
            bool success = StageSeedSystem.RandomInt(0, 100) < stageTable[stageLevel];
            if (success)
            {
                stageLevel++;
                SelectApproachUI();
            }
            else
            {
                scene[0].SetActive(false);
                scene[1].SetActive(false);
                result.id = 0;
                result.isSuccess = false;
                ShowEventProgressUI();
                autoSubscription?.Dispose();
            }
        });

        EventBroadcaster.Broadcast<AutoDataEventOther>(new AutoDataEventOther
        {
            autoDataType = AutoDataType.EVENT_OTHER
        });
    }

    public override Button GetMainButton()
    {
        return ApproachButton;
    }

    public override void ResultUI()
    {
        if (result.isSuccess)
        {
            List<IResultObj> resultList = new List<IResultObj>();
            float value = 10f * (stageLevel + 1);
            resultList.Add(new StageResultNemo.NemoData
            {
                id = 0,
                isAll = true,
                type = StatType.Damage,
                value = value,
                plus = true
            });
            resultList.Add(new StageResultNemo.NemoData
            {
                id = 0,
                isAll = true,
                type = StatType.Hp,
                value = value,
                plus = true
            });
            eventResultObj.Init(SteamText.T("stage.EventHorizon.2"), SteamText.T("stage.EventHorizon.3"), true, resultList: resultList);
        }
        else
        {
            eventResultObj.Init(SteamText.T("stage.EventHorizon.2"), SteamText.T("stage.EventHorizon.4"), false);
        }
    }

    public void End()
    {
        EndEvent();
    }
}
