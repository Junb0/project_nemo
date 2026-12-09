using UnityEngine;
using UniRx;
using System;
using System.Collections.Generic;

public class PassRewardIcon : MonoBehaviour
{
    [SerializeField] private ItemIconUI rewardIcon;
    [SerializeField] private GameObject lockImage;
    [SerializeField] private GameObject redDot;
    [SerializeField] private GameObject claimedImage;

    private PopupAgent _popupAgent;

    private Pass _currentPass;
    private PassNode _currentPassNode;
    private bool _isFree;

    private IDisposable _onActivatePremium;
    private PassNode.State _nowState;

    public void SetReward(ItemArgs itemArgs, Pass pass, PassNode passNode, bool isFree, PopupAgent popupAgent)
    {
        _popupAgent = popupAgent;
        rewardIcon.SetItem(itemArgs);
        _isFree = isFree;
        this._currentPass = pass;
        this._currentPassNode = passNode;

        if(!isFree)
        {
            _onActivatePremium?.Dispose();
            lockImage.gameObject.SetActive(!pass.IsPremiumActivated);
            _onActivatePremium = pass.OnActivateAdvanced.Subscribe(_ => SetState(passNode.PremiumRewardState)).AddTo(this);
        }
    }

    public void SetState(PassNode.State state)
    {
        _nowState = state;
        claimedImage.SetActive(state == PassNode.State.Claimed);
        if(_isFree)
        {
            lockImage.SetActive(state == PassNode.State.Locked);
            redDot.SetActive(state == PassNode.State.Claimable);
        }
        else
        {
            lockImage.SetActive(state == PassNode.State.Locked || !_currentPass.IsAdvancedActivated);
            redDot.SetActive(state == PassNode.State.Claimable && _currentPass.IsAdvancedActivated);
        }

        // rewardIcon.InfoButton.gameObject.SetActive(state != PassNode.State.Claimable);
    }

    public void OnClickReward()
    {
        if(_nowState != PassNode.State.Claimable)
        {
            return;
        }
        if(_isFree)
        {
            List<ItemArgs> properties = _currentPass.ClaimFreeRewards(_currentPassNode);
            SetState(PassNode.State.Claimed);

            // _coconutCanvas.Open(PropertyObtainedPopup.ID, new PropertyObtainedPopup.Args(properties));
            ItemRewardPopup itemRewardPopup = _popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(properties);
        }
        else
        {
            if(_currentPass.IsAdvancedActivated)
            {
                List<ItemArgs> properties = _currentPass.ClaimAdvancedRewards(_currentPassNode);
                SetState(PassNode.State.Claimed);
                ItemRewardPopup itemRewardPopup = _popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                itemRewardPopup.SetReward(properties);
            }
        }
    }
}
