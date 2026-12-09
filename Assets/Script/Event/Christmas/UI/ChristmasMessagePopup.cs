using UnityEngine;
using UnityEngine.UI;
using Zenject;
using TMPro;
using System.Collections.Generic;
using System.Runtime.InteropServices;
public class ChristmasMessagePopup : MonoBehaviour
{
    [SerializeField] private ItemIconUI rewardIcon;
    [SerializeField] private NemoIcon nemoIcon;

    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private TextMeshProUGUI claimButtonText;
    [SerializeField] private Button claimButton;

    [Inject] private ChiristmasSystem chiristmasSystem;
    [Inject] private PopupAgent popupAgent;
    private ChiristmasSystem.ChiristmasElement currentElement;

    public void SetElement(ChiristmasSystem.ChiristmasElement element)
    {
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        NemoInfoDatabase.NemoInfoData nemoInfo = nemoInfoDatabase.GetNemoInfo(element.id + 1000);

        currentElement = element;

        rewardIcon.SetItem(new ItemArgs(element.reward_id, element.reward_amount));
        nemoIcon.SetId(element.id + 1000);

        titleText.text = nemoInfo.name + "의 선물상자";
        claimButtonText.text = "고마워 " + nemoInfo.name + "!";

        messageText.text = element.message;

        claimButton.onClick.RemoveAllListeners();
        claimButton.onClick.AddListener(() =>
        {
            ClaimReward();
        });

        claimButton.interactable = chiristmasSystem.IsClaimed(element.id) == false;
    }

    private void ClaimReward()
    {
        if(currentElement != null)
        {
            ItemArgs reward = chiristmasSystem.ClaimReward(currentElement.id);
            
            popupAgent.ClosePopup();

            
            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(new List<ItemArgs>() { reward });
        }
    }
}