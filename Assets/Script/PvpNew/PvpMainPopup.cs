using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using UnityEngine;
using Zenject;
using BackEnd;
using UniRx;

public class PvpMainPopup : MonoBehaviour
{
    [SerializeField] private PvpTierUI tierUI;
    [SerializeField] private TMP_Text nicknameText;
    [SerializeField] private TMP_Text playerLevelText;
    [SerializeField] private PlayerTitlePanel playerTitlePanel;
    [SerializeField] private TMP_Text playerRatingText;
    [SerializeField] private NemoIcon nemoIcon;
    [SerializeField] private TMP_Text playerOffensePowerText;
    [SerializeField] private TMP_Text playerDefensePowerText;
    [SerializeField] private TMP_Text playerTicketsText;
    [SerializeField] private TMP_Text playerRerollText;
    [SerializeField] private TMP_Text playerRankPercentText;
    [Inject] private PvpRankSystem pvpRankSystem;
    [Inject] private PopupAgent popupAgent;
    [Inject]
    public void Construct()
    {
        pvpRankSystem.GetMyRankData();
        pvpRankSystem.UpdateStageRank();
        NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();


        NewPvpDB pvpDB = DatabaseCenter.Get<NewPvpDB>();
        PvpTierDatabase pvpTierDatabase = DatabaseCenter.Get<PvpTierDatabase>();
        tierUI.Initialize(pvpRankSystem.GetMyTierData());
        nicknameText.text = Backend.UserNickName;
        PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
        playerLevelText.text = playerLevelDB.GetPlayerLevel().ToString();
        PlayerTitleDB playerTitleDB = DatabaseCenter.Get<PlayerTitleDB>();
        playerTitlePanel.SetTitle(playerTitleDB.GetCurrentTitleId());
        playerRatingText.text = pvpRankSystem.GetMyRankData().score.ToString();
        PlayerIconDB playerIconDB = DatabaseCenter.Get<PlayerIconDB>();
        nemoIcon.SetId(playerIconDB.GetIconID() + 1000);

        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();
        playerOffensePowerText.text = "공격덱 전투력 : " + userDeckDB.GetDeckPower(UserDeckDB.DeckType.Pvp_Offense).ToString();
        string defense = userDataDB.GetPlayerDefenceDeck(Backend.PlayerInDate).ToString();
        if (defense == null || defense == "")
        {
            playerDefensePowerText.text = "방어덱 전투력 : " + PvpDeckConvert.GetPvpDeckPower(PvpDeckConvert.CreatePvpDeck(UserDeckDB.DeckType.Pvp_Defense));
            userDataDB.SaveDefenceDeck();
        }
        else
        {
            playerDefensePowerText.text = "방어덱 전투력 : " + PvpDeckConvert.GetPvpDeckPower(defense);
        }
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        int tickets = (int)itemsDB.GetItem(31).value;

        int maxTickets = PVPTicketResetSystem.GetMaxTicketCount();
        int maxRerolls = PVPTicketResetSystem.GetMaxReloadTicketCount();

        playerTicketsText.text = tickets.ToString() + "/" + maxTickets;
        playerRerollText.text = itemsDB.GetItem(33).value.ToString() + "/" + maxRerolls;

        playerRankPercentText.text = "상위 " + pvpRankSystem.GetMyRankPercent().ToString() + "%";

        itemsDB.OnChangedItemValue.Subscribe(item =>
        {
            if (item == 31)
            {
                playerTicketsText.text = itemsDB.GetItem(31).value.ToString() + "/" + maxTickets;
            }
            else if (item == 33)
            {
                playerRerollText.text = itemsDB.GetItem(33).value.ToString() + "/" + maxRerolls;
            }
        }).AddTo(this);

        userDeckDB.OnDeckDataChange.Subscribe(deckData =>
        {
            if (deckData.Item1 == UserDeckDB.DeckType.Pvp_Offense)
            {
                playerOffensePowerText.text = "공격덱 전투력 : " + userDeckDB.GetDeckPower(UserDeckDB.DeckType.Pvp_Offense).ToString();
            }
            else if (deckData.Item1 == UserDeckDB.DeckType.Pvp_Defense)
            {
                playerDefensePowerText.text = "방어덱 전투력 : " + userDeckDB.GetDeckPower(UserDeckDB.DeckType.Pvp_Defense).ToString();
                userDataDB.SaveDefenceDeck();
            }
        }).AddTo(this);

    }
    public void OnCoinShopPopup()
    {
        NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();
        GameObject G = popupAgent.PushPopup("Popup/Pvp/PvpCoinShopPopup");
        // G.GetComponent<SMEventCoinShopPopup>().SetCoinShop(newPvpDB.pvpCoinShopSystem);
    }
}
