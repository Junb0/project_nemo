using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using System.Linq;
using System.Collections.Generic;
using Zenject;

public class NemoLandTourCycleRewardUI : MonoBehaviour
{
    [SerializeField] private NemoLandTourCycleRewardElement[] rewardElements;

    [SerializeField] private SlicedFilledImage progressBar;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private TextMeshProUGUI progressText;
    private NemoLandTourSystem nemoLandTourSystem;

    public void Start()
    {
        rewardElements.Select(x => x.OnClickClaimButton).Merge().Subscribe(_ =>
        {
            if(nemoLandTourSystem != null)
            {
                List<ItemArgs> claimedItems = nemoLandTourSystem.ClaimCycleReward();
                ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                itemRewardPopup.SetReward(claimedItems);
                SetUI();
            }
            
        }).AddTo(this);
    }

    public void SetCycleRewards(NemoLandTourSystem nemoLandTourSystem)
    {
        this.nemoLandTourSystem = nemoLandTourSystem;
        SetUI();

        // this.nemoLandTourSystem.OnChangedCycle.Subscribe((_) =>
        // {
        //     SetUI();
        // }).AddTo(this);
    }

    public void SetUI()
    {
        int totalCycles = nemoLandTourSystem.CycleRewardTable.Values.Max(x => x.cycle_count);
        int claimedRewards = nemoLandTourSystem.CurrentSaveData.lastReward;
        int nowCycles = nemoLandTourSystem.CurrentSaveData.cycleCount;
        progressBar.fillAmount = (float)nowCycles / totalCycles;

        int[] keys = nemoLandTourSystem.CycleRewardTable.Keys.ToArray();

        for(int i = 0; i < rewardElements.Length; ++i)
        {
            NemoLandTourSystem.CycleReward reward = nemoLandTourSystem.CycleRewardTable[keys[i]];
            rewardElements[i].SetInfo(reward);
            if (nemoLandTourSystem.IsClaimed(reward.id))
            {
                rewardElements[i].SetClaimed();
            }
            else if (nemoLandTourSystem.IsCanClaimCycleReward(reward.id))
            {
                rewardElements[i].SetClaimable();
            }
            else
            {
                rewardElements[i].SetNormal();
            }
        }
        progressText.text = $"현재 {nowCycles} 바퀴";
    }
}
