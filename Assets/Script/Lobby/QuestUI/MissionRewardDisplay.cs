using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using UniRx;
using TMPro;
using DG.Tweening;

public class MissionRewardDisplay : MonoBehaviour
{
    [Inject(Id = ResetPeriod.Daily)] private PeriodicQuest _dailyQuest;
    [Inject(Id = ResetPeriod.Weekly)] private PeriodicQuest _weeklyQuest;
    [Inject(Id = ResetPeriod.Monthly)] private PeriodicQuest _monthlyQuest;

    [Inject] private PopupAgent popupAgent;

    [SerializeField] private MissionRewardComponent[] missionRewards;
    [SerializeField] private SlicedFilledImage missionFill;

    [SerializeField] private Image missionIcon;
    [SerializeField] private Sprite[] missionIcons;
    [SerializeField] private TextMeshProUGUI pointText;

    private float maxPoint = 100;

    private ResetPeriod _resetPeriod;
    private readonly Dictionary<PeriodicQuestReward, MissionRewardComponent> _rewardComponentMap = new();

    public void SetRewards(ResetPeriod resetPeriod)
    {
        _resetPeriod = resetPeriod;

        var quest = _dailyQuest;
        
        switch (resetPeriod)
        {
            case ResetPeriod.Daily:
                quest = _dailyQuest;
                break;
            case ResetPeriod.Weekly:
                quest = _weeklyQuest;
                break;
            case ResetPeriod.Monthly:
                quest = _monthlyQuest;
                break;
        }

        missionIcon.sprite = missionIcons[(int)resetPeriod];
        
        var rewards = quest.Rewards;

        maxPoint = 0;
        _rewardComponentMap.Clear();
        for (var i = 0; i < missionRewards.Length; i++)
        {
            if(rewards.Count <= i)
            {
                missionRewards[i].gameObject.SetActive(false);
                continue;
            }
            missionRewards[i].gameObject.SetActive(true);
            int targetPoint = rewards[i].requiredPoint;
            missionRewards[i].Initialize(rewards[i], OnRewardClick);
            _rewardComponentMap[rewards[i]] = missionRewards[i];
            maxPoint = Mathf.Max(maxPoint, targetPoint);
        }
        
        missionFill.fillAmount = quest.CurrentPoint / maxPoint;
        pointText.text = $"{quest.CurrentPoint}";

        quest.OnMissionComplete.Subscribe((_) =>
        {
            missionFill.fillAmount = quest.CurrentPoint / maxPoint;
            SetRewards(_resetPeriod);
            pointText.text = $"{quest.CurrentPoint}";
        }).AddTo(this);
    }

    private void OnRewardClick(PeriodicQuestReward reward)
    {
        var quest = _dailyQuest;

        switch (_resetPeriod)
        {
            case ResetPeriod.Daily:
                quest = _dailyQuest;
                break;
            case ResetPeriod.Weekly:
                quest = _weeklyQuest;
                break;
            case ResetPeriod.Monthly:
                quest = _monthlyQuest;
                break;
        }

        if (reward.RewardState != PeriodicQuestReward.State.Claimable)
        {
            OpenPreview(reward);
            return;
        }
        List<ItemArgs> rewards;
        ItemRewardPopup itemRewardPopup;

        List<ItemArgs> rs = quest.ClaimRewards();
        if(rs != null)
        {
            // if(rs.Count > 0)
            //     _canvas.Open(PropertyObtainedPopup.ID, new PropertyObtainedPopup.Args(rs));    
            itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(rs);    
        }

        SetRewards(_resetPeriod);
        switch (_resetPeriod)
        {
            case ResetPeriod.Daily:
                rewards = _dailyQuest.ClaimRewards();
                itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                itemRewardPopup.SetReward(rewards);
                break;
            case ResetPeriod.Weekly:
                rewards = _weeklyQuest.ClaimRewards();
                itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                itemRewardPopup.SetReward(rewards);
                break;
        }
    }

    private void OpenPreview(PeriodicQuestReward reward)
    {
        // _canvas.Open("Overlay_MissionRewards",
        //     new MissionRewardOverlay.Args(_rewardComponentMap[reward].transform as RectTransform, reward));
    }
}