using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Zenject;
using System;

public class PvpTierRewardElement : MonoBehaviour
{
    [SerializeField] private PvpTierUI tierUI;
    [SerializeField] private ItemIconUI[] rewardItemIcons;
    [SerializeField] private PlayerTitlePanel playerTitleObj;
    [SerializeField] private Button claimButton;
    [SerializeField] private TextMeshProUGUI claimButtonText;
    [SerializeField] private GameObject claimCompleteEffect;
    [SerializeField] private GameObject cantClaimEffect;

    [Inject] private PopupAgent popupAgent;
    [Inject] private PvpRankSystem pvpRankSystem;
    List<ItemArgs> rewardItems = new List<ItemArgs>();
    private int rewardTitle;
    int id;

    public void Init(PvpTierData rank, List<ItemArgs> rewards, int rewardTitle, int id)
    {
        this.id = id;
        this.rewardTitle = rewardTitle;
        tierUI.Initialize(rank);

        for (int i = 0; i < rewardItemIcons.Length; i++)
        {
            if (i < rewards.Count)
            {
                rewardItemIcons[i].SetItem(rewards[i]);
            }
            else
            {
                rewardItemIcons[i].gameObject.SetActive(false);
            }
        }
        rewardItems = rewards;

        NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();
        if (newPvpDB.GetHighTier() >= id && !newPvpDB.IsGetTierReward(id))
        {
            claimButton.interactable = true;
            claimCompleteEffect.SetActive(false);
            cantClaimEffect.SetActive(false);
            claimButtonText.gameObject.SetActive(true);
        }
        else if (newPvpDB.IsGetTierReward(id))
        {
            claimButton.interactable = false;
            claimCompleteEffect.SetActive(true);
            cantClaimEffect.SetActive(false);
            claimButtonText.gameObject.SetActive(false);
        }
        else
        {
            claimButton.interactable = false;
            cantClaimEffect.SetActive(true);
            claimCompleteEffect.SetActive(false);
            claimButtonText.gameObject.SetActive(false);
        }

        claimButton.onClick.RemoveAllListeners();
        claimButton.onClick.AddListener(OnClaimButtonClicked);

        playerTitleObj.gameObject.SetActive(rewardTitle > 0);
        if (rewardTitle > 0)
        {
            playerTitleObj.SetTitle(rewardTitle);
        }
    }
    public void OnClaimButtonClicked()
    {
        NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();
        if (!newPvpDB.PvpTime())
        {
            popupAgent.ShowMessage("점검시간입니다.");
            return;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        PlayerTitleDB playerTitleDB = DatabaseCenter.Get<PlayerTitleDB>();
        itemsDB.AddItem(rewardItems);
        if(rewardTitle > 0)
        {
            playerTitleDB.AddTitle(rewardTitle);
        }
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(rewardItems);

        newPvpDB.SetGetTierReward(id);

            claimButton.interactable = false;
            claimCompleteEffect.SetActive(true);
            cantClaimEffect.SetActive(false);
            claimButtonText.gameObject.SetActive(false);

    }
}
