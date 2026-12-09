using System.Collections;
using System.Collections.Generic;
using TMPro;
using UniRx;
using UnityEngine;

public class EventStageRewardElement : MonoBehaviour
{
    [SerializeField] private ItemIconUI itemIconUI;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private GameObject claimedObj;
    [SerializeField] private GameObject[] canClaimObjs;
    public Subject<EventStageRewardElement> onClickSubject = new Subject<EventStageRewardElement>();
    private SMEventRankScoreRewardSystem.RankScoreReward rankScoreReward;
    public SMEventRankScoreRewardSystem.RankScoreReward RankScoreReward => rankScoreReward;
    public void Init(SMEventRankScoreRewardSystem.RankScoreReward rankScoreReward)
    {
        this.rankScoreReward = rankScoreReward;
        itemIconUI.SetItem(new ItemArgs(rankScoreReward.reward_id, rankScoreReward.reward_amount));
        costText.text = rankScoreReward.score.ToString();
    }

    public void SetClaimed(bool claimed)
    {
        claimedObj.SetActive(claimed);
    }

    public void SetCanClaim(bool canClaim)
    {
        foreach (var obj in canClaimObjs)
        {
            obj.SetActive(canClaim);
        }
    }

    public void OnClick()
    {
        onClickSubject.OnNext(this);
    }
}
