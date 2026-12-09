using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using System;
using UniRx;
using System.Linq;
using TMPro;

public class EventStageRewardGroup : MonoBehaviour
{
    
    [Inject(Id = "1")] private SummerEventSystem summerEventSystem;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private EventStageRewardElement[] rewardElements;

    private SMEventRankScoreRewardSystem rewardSystem;
    [SerializeField] private SlicedFilledImage progressBar;
    [SerializeField] private TextMeshProUGUI progressText;

    // SetRewardSystem으로 다른 이벤트(차원 콜로세움)의 점수 보상을 넣었는지. 넣지 않으면 기존처럼 여름 이벤트 것을 쓴다.
    private bool isCustomSystem = false;

    /// <summary>표시할 점수 보상 시스템을 바꾼다. Start 전에 불러야 한다.</summary>
    public void SetRewardSystem(SMEventRankScoreRewardSystem system)
    {
        rewardSystem = system;
        isCustomSystem = true;
    }

    public void Start()
    {
        if (!isCustomSystem)
        {
            rewardSystem = summerEventSystem.RankScoreRewardSystem;
        }

        Init();

        rewardElements.Select(x => x.onClickSubject).Merge().Subscribe(OnClickReward).AddTo(this);
        Debug.Log("EventStageRewardGroup Start");
    }

    public void Init()
    {
        List<SMEventRankScoreRewardSystem.RankScoreReward> rankScoreRewards = rewardSystem.RankScoreRewards;        
       
        for (int i = 0; i < rewardElements.Length; i++)
        {
           if (i < rankScoreRewards.Count)
            {
                rewardElements[i].Init(rankScoreRewards[i]);
                rewardElements[i].gameObject.SetActive(true);
            
            }
            else if (isCustomSystem)
            {
                rewardElements[i].gameObject.SetActive(false);
            }
        }


        RestoreState();
    }

    public void RestoreState()
    {
        
        foreach (var element in rewardElements)
        {
            if(element.gameObject.activeSelf == false)
            {
                continue;
            }
            bool isReceived = rewardSystem.IsReceivedReward(element.RankScoreReward);
            bool canGet = rewardSystem.IsCanGetReward(element.RankScoreReward);

            element.SetClaimed(isReceived);
            element.SetCanClaim(canGet);
        }

        int currentScore = rewardSystem.CurrentScore;
        int maxScore = rewardSystem.GetMaxScore();
        progressBar.fillAmount = maxScore == 0 ? 0 : (float)currentScore / maxScore;

        progressText.text = "최고 점수: " + currentScore;
    }


    public void OnClickReward(EventStageRewardElement element)
    {
        ItemArgs itemArgs = rewardSystem.ClaimReward(element.RankScoreReward);
        if(itemArgs == null)
        {
            return;
        }
        RestoreState();
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(new List<ItemArgs>(){ itemArgs } );
    }
}
