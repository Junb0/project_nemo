using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System.Collections.Generic;
using TMPro;
using System.Collections;
using BackEnd;

public class PvpInGamePlayerPanel : MonoBehaviour
{
    [SerializeField] private PvpTierUI TierUI;
    [SerializeField] private TMP_Text nicknameText;
    [SerializeField] private NemoIcon nemoIcon;
    [SerializeField] private TMP_Text playerLevelText;
    [SerializeField] private PlayerTitlePanel playerTitlePanel;
    [SerializeField] private TMP_Text playerBattlePowerText;

    private string nickname;
    private int battlePower;
    [SerializeField] private bool isMyPanel;
    [Inject] private PvpRankSystem pvpRankSystem;

    [Inject]
    public void Construct()
    {
        if(NormalStageSystem.STAGE_TYPE != StageType.RANKPVP)
        {
            gameObject.SetActive(false);
            return;
        }
        if (isMyPanel)
        {
            InitializeMyPanel();
        }
        else
        {
            InitializeEnemyPanel();
        }
    }
    public void InitializeEnemyPanel()
    {
        NewPvpDB pvpDB = DatabaseCenter.Get<NewPvpDB>();
        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();
        PvpTierDatabase pvpTierDatabase = DatabaseCenter.Get<PvpTierDatabase>();

        nickname = pvpDB.GetNickname();
        battlePower = pvpDB.GetDeckPower();
        nicknameText.text = nickname;
        playerBattlePowerText.text = battlePower.ToString();
        TierUI.Initialize(pvpRankSystem.GetOtherUserTierData(pvpDB.GetUUID()));

        nemoIcon.SetId(userDataDB.GetPlayerIcon(pvpDB.GetUUID())+1000);
        playerLevelText.text = userDataDB.GetPlayerLevel(pvpDB.GetUUID()).ToString();
        playerTitlePanel.SetTitle(userDataDB.GetCurrentTitleId(pvpDB.GetUUID()));
    }
    public void InitializeMyPanel()
    {
        NewPvpDB pvpDB = DatabaseCenter.Get<NewPvpDB>();
        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        PvpTierDatabase pvpTierDatabase = DatabaseCenter.Get<PvpTierDatabase>();

        nickname = Backend.UserNickName;
        battlePower = userDeckDB.GetDeckPower(UserDeckDB.DeckType.Pvp_Offense);
        nicknameText.text = nickname;
        playerBattlePowerText.text = battlePower.ToString();

        TierUI.Initialize(pvpRankSystem.GetMyTierData());

        PlayerIconDB playerIconDB = DatabaseCenter.Get<PlayerIconDB>();
        nemoIcon.SetId(playerIconDB.GetIconID()+1000);
        PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
        playerLevelText.text = playerLevelDB.GetPlayerLevel().ToString();
        
        PlayerTitleDB playerTitleDB = DatabaseCenter.Get<PlayerTitleDB>();
        playerTitlePanel.SetTitle(playerTitleDB.GetCurrentTitleId());
    }

}