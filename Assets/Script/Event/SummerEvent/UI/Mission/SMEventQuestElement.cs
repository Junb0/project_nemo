using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using System.Collections.Generic;


public class SMEventQuestElement : MonoBehaviour
{
    private Mission _mission;
    public Mission Mission
    {
        get{ return _mission; }
    }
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
    [SerializeField] private ItemIconUI[] propertyIcon;

    private PopupAgent _popupAgent;
    private System.IDisposable _progressDisposable;
    
    public void Initialize(Mission mission, PopupAgent popupAgent)
    {
        _popupAgent = popupAgent;
        _mission = mission;
        _progressDisposable?.Dispose();
        if(_mission != null)
        {
            _progressDisposable = _mission.Progress.Subscribe(_ => UpdateComponent()).AddTo(this);
        }
        UpdateComponent();
        UpdateRedDot();

        titleText.text = _mission.GetDescription();
    }

    public void SetRewardIcon()
    {
        if(_mission.Rewards.Count > 0)
        {
            for(int i = 0; i < propertyIcon.Length; i++)
            {
                if(i < _mission.Rewards.Count)
                {
                    propertyIcon[i].gameObject.SetActive(true);
                    propertyIcon[i].SetItem(_mission.Rewards[i]);
                }
                else
                {
                    propertyIcon[i].gameObject.SetActive(false);
                }
            }
        }
        else
        {
            foreach(var icon in propertyIcon)
            {
                icon.gameObject.SetActive(false);
            }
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
    }

    public void Claim()
    {
        if(_mission.IsRewardsClaimable) 
        {
            List<ItemArgs> rewwards = _mission.Claim();

            ItemRewardPopup itemRewardPopup = _popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(rewwards);
            UpdateComponent();

            transform.SetAsLastSibling();
        }
    }
}
