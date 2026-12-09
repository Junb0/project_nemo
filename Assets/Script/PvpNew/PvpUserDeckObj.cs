using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;
using BackEnd;
using System;
using Unity.Mathematics;
using TMPro;

public class PvpUserDeckObj : RankPanelAdd
{
    [SerializeField] private NemoIcon[] nemoIcons;
    [SerializeField] private TMP_Text power;
    public NemoIcon[] NemoIcons
    {
        get { return nemoIcons; }
    }

    [Inject] private SceneLoadingSystem sceneLoadingSystem;
    [Inject] private PopupAgent popupAgent;
    private PvpDeck pvpDeck;
    private string nickname;
    private PlayerFriendDB.PlayerFriendData playerFriendData;
    private int rating;
    private int batterPower;

    public void Awake()
    {
    }
    public override void Invoke(PlayerFriendDB.PlayerFriendData playerFriendData)
    {
        this.playerFriendData = playerFriendData;
        UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();
        string deckData = userDataDB.GetPlayerDefenceDeck(playerFriendData.playerIndate);

        if (deckData == null)
        {
            deckData = userDataDB.GetPlayerPvpDeck(playerFriendData.playerIndate);
        }
        pvpDeck = PvpDeckConvert.ConvertToPvpDeck(deckData);
        nickname = playerFriendData.playerNickname;
        SetDeckType(pvpDeck);
    }
    public void SetRating(int rating)
    {
        this.rating = rating;
    }
    public void SetDeckType(PvpDeck pvpDeck)
    {
        SetIcons(pvpDeck);
    }

    public void SetIcons(PvpDeck pvpDeck)
    {
        batterPower = 0;
        if (pvpDeck.ids == null)
        {
            for (int i = 0; i < nemoIcons.Length; ++i)
            {
                nemoIcons[i].SetId(0, isUpdate: false);
            }
            power.text = batterPower.ToString();
            return;
        }

        int[] keys = pvpDeck.ids;

        for (int i = 0; i < nemoIcons.Length; ++i)
        {
            if (i < keys.Length)
            {
                int id = keys[i];
                nemoIcons[i].SetId(id, isUpdate: false);
                Debug.Log("네모 : " + pvpDeck.nemoList[i].grade + " " + pvpDeck.nemoList[i].battlePoint + " " + pvpDeck.nemoList[i].level);
                nemoIcons[i].SetGrade(math.min(pvpDeck.nemoList[i].grade, 5));
                (nemoIcons[i] as NemoIconDetail).SetNemoBattlePoint(pvpDeck.nemoList[i].battlePoint);
                batterPower += pvpDeck.nemoList[i].battlePoint;
                nemoIcons[i].SetLevel(pvpDeck.nemoList[i].level);
            }
            else
            {
                nemoIcons[i].SetId(0, isUpdate: false);
            }
        }

        power.text = batterPower.ToString();
    }
    public void OnClick()
    {
        NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();
        if (!newPvpDB.PvpTime())
        {
            popupAgent.ShowMessage("점검시간입니다.");
            return;
        }
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        if (itemsDB.GetItem(31).value <= 0)
            {
                popupAgent.ShowMessage("전투권이 부족합니다.");
                return;
            }
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        if(userDeckDB.GetDeckPower(UserDeckDB.DeckType.Pvp_Offense) <= 0)
        {
            popupAgent.ShowMessage("공격덱이 설정되지 않았습니다.");
            return;
        }
        popupAgent.ShowYesOrNo(nickname + " 님과의 전투를 시작하시겠습니까?", () =>
        {
            itemsDB.AddItem(31, -1);
            UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();

            newPvpDB.SetUser(playerFriendData.playerIndate, rating, nickname, batterPower);
            newPvpDB.ResetFindEnemyUserList();

            PvpSystem.PVP_DECK = pvpDeck;
            NormalStageSystem.STAGE_TYPE = StageType.RANKPVP;
            SaveDataManager.Instance.SaveImmediately();
            sceneLoadingSystem.StartLoad(2, 3);
        }, null
        );
    }
}