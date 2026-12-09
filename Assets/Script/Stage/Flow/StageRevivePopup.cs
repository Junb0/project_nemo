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
            AdjustManager.Instance.ShowAds(() =>
            {
                ReviveButton.gameObject.SetActive(false);
                SkipButton.gameObject.SetActive(false);

                NemoStageStatGetter.AddStat(StatType.Damage, 100f);
                NemoStageStatGetter.AddStat(StatType.Hp, 100f);
            
                OnEnd.OnNext(false);
            }, "stage_revive");
        });

        SkipButton.onClick.RemoveAllListeners();
        SkipButton.onClick.AddListener(() =>
        {
            OnEnd.OnNext(true);
        });
    }
}
