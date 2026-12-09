using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class StageProgressRewardButton : MonoBehaviour
{
    [SerializeField] private Button rewardButton;
    [SerializeField] private ItemIconUI rewardItemIcon;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private GameObject claimedObject;
    [SerializeField] private GameObject claimableObject;
    private PopupAgent popupAgent;
    private StageProgressRewardSystem.StagePrgressRewardType buttonState = StageProgressRewardSystem.StagePrgressRewardType.Disable;
    public StageProgressRewardSystem.StagePrgressRewardType NowButtonState => buttonState;
    
    private StageProgressRewardData stageProgressRewardData;
    private StageProgressRewardSystem stageProgressRewardSystem;

    public void SetStageProgressRewardButton(StageProgressRewardSystem stageProgressRewardSystem, StageProgressRewardData stageProgressRewardData, PopupAgent popupAgent)
    {
        this.popupAgent = popupAgent;
        this.stageProgressRewardData = stageProgressRewardData;
        this.stageProgressRewardSystem = stageProgressRewardSystem;
        rewardItemIcon.SetItem(stageProgressRewardData.GetItemArgs());
        
        // rewardButton.onClick.AsObservable().Subscribe(_ => OnRewardButtonClicked(stageProgressRewardData)).AddTo(this);
        waveText.text = stageProgressRewardData.wave.ToString();
        RestoreUI();
    }

    public void RestoreUI()
    {
        if(stageProgressRewardSystem == null)
        {
            return;
        }
        buttonState = stageProgressRewardSystem.GetStagePrgressRewardType(stageProgressRewardData);

        claimedObject.SetActive(buttonState == StageProgressRewardSystem.StagePrgressRewardType.Claimed);
        claimableObject.SetActive(buttonState == StageProgressRewardSystem.StagePrgressRewardType.Claimable);
        rewardButton.interactable = buttonState == StageProgressRewardSystem.StagePrgressRewardType.Claimable;
    }

    public void OnClick()
    {
        ItemArgs itemArgs = stageProgressRewardSystem.ClaimReward(stageProgressRewardData.id);
        
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(new List<ItemArgs>{ itemArgs });  
        RestoreUI();
    }
}
