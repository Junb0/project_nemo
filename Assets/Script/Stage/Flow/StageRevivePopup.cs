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
    

    // 스팀판: 광고(카메라) 아이콘을 숨기고 "무료 부활!"로(docs/steam/PLAN.md 2-8).
    private void ShowFreeRevive()
    {
        foreach (var img in ReviveButton.GetComponentsInChildren<Image>(true))
            if (img.sprite != null && img.sprite.name == "icon_comercial") img.gameObject.SetActive(false);
        var label = ReviveButton.GetComponentInChildren<TMPro.TMP_Text>(true);
        if (label != null) label.text = SteamText.T("stage.StageRevivePopup.1");
    }

    public void Init()
    {

        ReviveButton.gameObject.SetActive(true);
        SkipButton.gameObject.SetActive(true);
        OnEnd = new Subject<bool>();

        if (F2PCut.Enabled) ShowFreeRevive();
        ReviveButton.onClick.RemoveAllListeners();
        ReviveButton.onClick.AddListener(() =>
        {
            System.Action revive = () =>
            {
                ReviveButton.gameObject.SetActive(false);
                SkipButton.gameObject.SetActive(false);

                SteamMetrics.Revive();
                SteamMission.OnRevive();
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
