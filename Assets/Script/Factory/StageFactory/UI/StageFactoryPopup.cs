using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UnityEngine.UI;
using TMPro;

public class StageFactoryPopup : MonoBehaviour
{
    [Inject] private StageFactorySystem stageFactorySystem;

    [SerializeField] private StageFactoryElemetUI[] stageFactoryElemetUIs;

    [SerializeField] private ItemIconUI[] rewardsIcons;
    [SerializeField] private Button claimButton;
    [SerializeField] private PopupAgent popupAgent;
    [SerializeField] private Button adsButton;
    [SerializeField] private TextMeshProUGUI leftAdsText;

    public void Start()
    {
        // for(int i = 0; i < rewardsIcons.Length; ++i)
        // {
        //     rewardsIcons[i].gameObject.SetActive(false);
        // }

        for(int i = 0; i < stageFactoryElemetUIs.Length; ++i)
        {
            StageFactoryElement target = stageFactorySystem
                .StageFactoryElements.Find(x => x.FactoryData.machine_id == stageFactoryElemetUIs[i].TargetId);
        
            stageFactoryElemetUIs[i].SetData(target);

            rewardsIcons[i].SetItem(target.FactoryData.item_id, 0);
            rewardsIcons[i].gameObject.SetActive(true);
        }
        SetAdsButton();
    }

    public void SetAdsButton()
    {
        int leftAdsCount = StageFactorySystem.MAX_ADS_COUNT - stageFactorySystem.GetAdsCount();
        adsButton.interactable = leftAdsCount > 0;
        leftAdsText.text = $"{leftAdsCount}/{StageFactorySystem.MAX_ADS_COUNT}";
    }

    public void OnClickAdsButton()
    {

        // AdjustManager.Instance.ShowAds(() => { 
        //     List<ItemArgs> rewards = stageFactorySystem.OnSkipAll();

        //     if(rewards != null)
        //     {
        //         ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        //         itemRewardPopup.SetReward(rewards);
        //     }

        //     SetAdsButton();
        // }, "stage_factory_skip");

        popupAgent.PushPopup("Popup/StageFactorySkipPopup").GetComponent<StageFactorySkipPopup>();
    }

    public void Update()
    {
        bool isClaimable = false;
        for(int i = 0; i < stageFactoryElemetUIs.Length; ++i)
        {
            ItemArgs item = stageFactorySystem.StageFactoryElements[i].GetNowReward();
            rewardsIcons[i].SetText(item.value.ToString());

            rewardsIcons[i].gameObject.SetActive(item.value > 0);

            isClaimable |= item.value > 0;
        }

        claimButton.interactable = isClaimable;
    }

    public void OnClaimAll()
    {
        List<ItemArgs> args = stageFactorySystem.ClaimAll();
        
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(args);
    }
}
