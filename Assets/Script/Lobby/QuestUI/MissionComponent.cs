using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using System.Collections.Generic;

public class MissionComponent : MonoBehaviour
{
    private Mission _mission;
    public Mission Mission
    {
        get{ return _mission; }
    }
    [SerializeField] private TextMeshProUGUI pointText;
    [SerializeField] private SlicedFilledImage progressFill;

    [Header("Text")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI progressText;

    [SerializeField] private Color normalTextColor;
    [SerializeField] private Color claimableTextColor;

    [Header("Background")]
    [SerializeField] private Image background;
    [SerializeField] private Sprite canClaimBackground;
    [SerializeField] private Sprite normalBackground;
    [SerializeField] private GameObject claimedObject;
    [SerializeField] private ItemIconUI propertyIcon;
    [SerializeField] private Image pointIcon;
    [SerializeField] private Sprite[] pointIcons;

    // [SerializeField] private UIRedDot redDot;

    // private CoconutCanvas _coconutCanvas;
    private PopupAgent _popupAgent;

    private PeriodicQuest _periodicQuest;
    private PeriodicMission _periodicMission;
    private AchievementGroup _achievementGroup;
    private System.IDisposable _progressDisposable;
    private MissionsPopup.MissionType _missionType;
    
    public void Initialize(Mission mission, PeriodicQuest quest, PeriodicMission periodicMission,
        AchievementGroup achievementGroup,
         MissionsPopup.MissionType missionType, PopupAgent popupAgent)
    {
        _missionType = missionType;
        _periodicQuest = quest;
        _periodicMission = periodicMission;
        _popupAgent = popupAgent;
        _mission = mission;
        _achievementGroup = achievementGroup;
        _progressDisposable?.Dispose();
        if(_mission != null)
        {
            if(missionType == MissionsPopup.MissionType.Achievements)
            {
                if(_mission.Rewards.Count > 0)
                    propertyIcon.SetItem(_achievementGroup.CurrentMission.Rewards[0]);
            }
            else
                pointText.text = _periodicMission.QuestPoint.ToString();
                
            _progressDisposable = _mission.Progress.Subscribe(_ => UpdateComponent()).AddTo(this);
        }
        UpdateComponent();
        UpdateRedDot();

        titleText.text = _mission.GetDescription();
    }

    public void SetRewardIcon()
    {
        if(_missionType == MissionsPopup.MissionType.Achievements)
        {
            propertyIcon.gameObject.SetActive(true);
            propertyIcon.SetItem(_achievementGroup.CurrentMission.Rewards[0]);
            pointIcon.gameObject.SetActive(false);
        }
        else
        {
            propertyIcon.gameObject.SetActive(false);
            pointIcon.gameObject.SetActive(true);
        }
    }

    public void UpdateRedDot()
    {
        // if(_periodicQuest != null)
        // {
        //     redDot.SetPath(_periodicQuest.GetMissionRedDotPath(_periodicMission));
        // }
        // else if(_achievementGroup != null)
        // {
            
        // }
        // else
        // {
        //     redDot.SetPath(_mission.RedDotPath);
        // }
    }

    public void UpdateComponent()
    {
        SetRewardIcon();
        progressText.text = _mission.GetProgressString();
        progressFill.fillAmount = (float) _mission.Progress.Value / (float) _mission.Objective;
        background.sprite = _mission.IsRewardsClaimable ? canClaimBackground : normalBackground;
        claimedObject.SetActive(_mission.IsRewardsClaimed);

        if(_mission.IsRewardsClaimable)
        {
            titleText.color = claimableTextColor;
        }
        else
        {
            titleText.color = normalTextColor;
        }

        // redDot.gameObject.SetActive(_mission.IsRewardsClaimable);

        pointIcon.sprite = pointIcons[(int) _missionType];
    }

    public void Claim()
    {
        if(_mission.IsRewardsClaimable) 
        {
            if(_periodicQuest != null)
            {

                _periodicQuest.Complete(_periodicMission);
            }

            if(_achievementGroup != null)
            {
                List<ItemArgs> rewwards = _achievementGroup.Complete();

                ItemRewardPopup itemRewardPopup = _popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                itemRewardPopup.SetReward(rewwards);
            }
            UpdateComponent();

            transform.SetAsLastSibling(); 
        }
    }

    public List<ItemArgs> ClaimNotPopup()
    {
        List<ItemArgs> rewards = new List<ItemArgs>();
        if(_mission.IsRewardsClaimable) 
        {
            if(_periodicQuest != null)
            {

                _periodicQuest.Complete(_periodicMission);
            }

            if(_achievementGroup != null)
            {
                rewards.AddRange(_achievementGroup.Complete());
            }
            UpdateComponent();

            transform.SetAsLastSibling(); 
        }
        return rewards;
    }
}