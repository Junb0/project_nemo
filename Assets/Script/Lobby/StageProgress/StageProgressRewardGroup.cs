using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;
using Zenject;
using UnityEngine.UI;
using System;

public class StageProgressRewardGroup : MonoBehaviour
{
    private int world;
    private int stage;

    [SerializeField] private StageProgressRewardButton[] rewardButtons;
    // [Inject] private StageProgressRewardSystem stageProgressRewardSystem;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private SlicedFilledImage progressBar;
    [SerializeField] private RectTransform buttonGroupRect;

    [SerializeField] private Button allClaimButton;

    private StageProgressRewardSystem currentStageProgressRewardSystem;

    private CompositeDisposable allClaimButtonDisposable = new CompositeDisposable();

    public void SetStageProgressRewardSystem(StageProgressRewardSystem stageProgressRewardSystem)
    {
        this.currentStageProgressRewardSystem = stageProgressRewardSystem;
        // allClaimButton.gameObject.SetActive(currentStageProgressRewardSystem.HasNotClaimedReward());
        allClaimButton.gameObject.SetActive(false);

        if(allClaimButtonDisposable != null)
        {
            allClaimButtonDisposable.Clear();
        }

        allClaimButtonDisposable.Add(stageProgressRewardSystem.OnAllClaimed.Subscribe(_ =>
        {
            for(int i = 0; i < rewardButtons.Length; i++)
            {
                rewardButtons[i].RestoreUI();
            }
        }).AddTo(this));
    }

    public void OnDisable()
    {
        if(allClaimButtonDisposable != null)
        {
            allClaimButtonDisposable.Clear();
        }
    }

    public void OnDestroy()
    {
        if(allClaimButtonDisposable != null)
        {
            allClaimButtonDisposable.Dispose();
        }
    }

    public void AllClaimButtonClicked()
    {
        List<ItemArgs> reward = currentStageProgressRewardSystem.ClaimAll();
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(reward);

        allClaimButton.gameObject.SetActive(false);
        SetStageProgressRewardGroup(world, stage);
    }

    public void SetStageProgressRewardGroup(int world, int stage)
    {
        this.world = world;
        this.stage = stage;
        var stageProgressRewardData = currentStageProgressRewardSystem.GetStageProgressRewardDatas(world, stage);

        for (int i = 0; i < rewardButtons.Length; i++)
        {
            if (i < stageProgressRewardData.Length)
            {
                rewardButtons[i].gameObject.SetActive(true);
                rewardButtons[i].SetStageProgressRewardButton(currentStageProgressRewardSystem, stageProgressRewardData[i], popupAgent);
            }
            else
            {
                rewardButtons[i].gameObject.SetActive(false);
            }
        }

        Observable.NextFrame().Take(1).Subscribe(_ =>
        {
            progressBar.rectTransform.sizeDelta = new Vector2(buttonGroupRect.rect.width - 20, progressBar.rectTransform.sizeDelta.y);
            float progress = 0f;

            bool isFull = true;
            int activeRewardsButtonCount = rewardButtons.Select(x => x.gameObject.activeSelf).Count(x => x == true);
            for (int i = 0; i < activeRewardsButtonCount; i++)
            {
                if (rewardButtons[i].NowButtonState == StageProgressRewardSystem.StagePrgressRewardType.Claimable)
                {
                    progress += 1f / activeRewardsButtonCount;
                }
                else if (rewardButtons[i].NowButtonState == StageProgressRewardSystem.StagePrgressRewardType.Claimed)
                {
                    progress += 1f / activeRewardsButtonCount;
                }
                else if(rewardButtons[i].NowButtonState == StageProgressRewardSystem.StagePrgressRewardType.Disable)
                {
                    isFull = false;
                }
            }

            if(isFull)
            {
                progress = 1f;
            }
            progressBar.fillAmount = progress;
        }).AddTo(this);
    }
}
