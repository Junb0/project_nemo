using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class StaminaPopup : MonoBehaviour
{
    [SerializeField] private ItemIconUI staminaIcon;

    [SerializeField] private TextMeshProUGUI diaText;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private Button claimButton;
    private int needStamina = 0;
    private ItemArgs cost;
    public void SetRequireStamina(int needStamina)
    {
        this.needStamina = needStamina;
        PlayerLevelInfoDatabase playerLevelInfoDatabase = DatabaseCenter.Get<PlayerLevelInfoDatabase>();
        PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();

        int diaPerDia = playerLevelInfoDatabase.GetPlayerLevelInfo(playerLevelDB.GetPlayerLevel()).diaPerStamina;
        diaText.text = "X" + (needStamina * diaPerDia).ToString();

        cost = new ItemArgs(12, needStamina * diaPerDia);
        staminaIcon.SetItem(16, needStamina);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger dia = itemsDB.GetItem(12).value;

        if (dia < cost.value)
        {
            claimButton.interactable = false;
        }
        else
        {
            claimButton.interactable = true;
        }
    }

    public void OnClaim()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        if (itemsDB.GetItem(cost.id).value < cost.value)
        {
            popupAgent.ShowMessage("다이아가 부족합니다.");
            return;
        }

        YesOrNoPopup yesOrNoPopup = popupAgent.ShowYesOrNo("스태미너를 구매하시겠습니까?", () =>
        {
            itemsDB.AddItem(cost.id, -cost.value);
            itemsDB.AddItem(16, needStamina);
            popupAgent.ClosePopup();

            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(new List<ItemArgs> { new ItemArgs(16, needStamina) });
        }, null);
    }
}
