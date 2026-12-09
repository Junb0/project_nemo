using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class StageRevivePopup : MonoBehaviour
{
    [SerializeField] StageResultArtifact artifactResult;

    public Button ReviveButton;
    public Button SkipButton;
    
    public Subject<bool> OnEnd = new Subject<bool>();
    

    public void Init()
    {

        ReviveButton.gameObject.SetActive(true);
        SkipButton.gameObject.SetActive(true);
        OnEnd = new Subject<bool>();

        ReviveButton.onClick.RemoveAllListeners();
        ReviveButton.onClick.AddListener(() =>
        {
            System.Action revive = () =>
            {
                ReviveButton.gameObject.SetActive(false);
                SkipButton.gameObject.SetActive(false);

                NemoStageStatGetter.AddStat(StatType.Damage, 100f);
                NemoStageStatGetter.AddStat(StatType.Hp, 100f);
            
                OnEnd.OnNext(false);
            };
            // 스팀판: 판당 1번 무료 부활(광고 없음). 두 번째 전멸에는 NormalStageSystem.isRevive가 창을 띄우지 않는다. docs/steam/PLAN.md 2-8.
            if (F2PCut.Enabled) revive();
            else AdjustManager.Instance.ShowAds(revive, "stage_revive");
        });

        SkipButton.onClick.RemoveAllListeners();
        SkipButton.onClick.AddListener(() =>
        {
            OnEnd.OnNext(true);
        });
    }
}
