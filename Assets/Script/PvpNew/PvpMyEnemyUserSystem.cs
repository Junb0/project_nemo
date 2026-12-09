using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;
using BackEnd;
using System;
using Unity.Mathematics;

public class PvpMyEnemyUserSystem : MonoBehaviour
{
    [SerializeField] private RankObj[] enemyDecks;
    [SerializeField] private Transform trans;
    [SerializeField] private GameObject enemyDeckPrefab;
    [Inject] private PvpRankSystem pvpRankSystem;
    [Inject] private DiContainer container;
    [Inject] private PopupAgent popupAgent;

    private string key;

    public void Start()
    {
        key = pvpRankSystem.key;
        NewPvpDB pvpDB = DatabaseCenter.Get<NewPvpDB>();

        if (pvpDB.GetFindEnemyUserList() == null || pvpDB.GetFindEnemyUserList().Count == 0)
        {
            FindBattleUser();
        }
        else
        {
            PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();
            foreach (var user in pvpDB.GetFindEnemyUserList())
            {
                if(pvpRankSystem.GetOtherUserTierData(user.Item1) == null)
                {
                    Debug.LogError("PvpMyEnemyUserSystem : GetOtherUserTierData is null");
                    continue;
                }
                {
                    GameObject enemyDeck = Instantiate(enemyDeckPrefab, trans);
                    container.Inject(enemyDeck.GetComponent<PvpUserDeckObj>());
                    enemyDeck.GetComponent<RankObj>().InitPvpUser(playerFriendDB.GetPlayerData(user.Item1), user.Item2);
                }
            }
        }
    }
    [Inject]
    public void Construct()
    {
        pvpRankSystem.OnRerollPvpUser.Subscribe(_ =>
        {
            FindBattleUser();
        }).AddTo(this);
    }
    public void Reroll()
    {
        if(pvpRankSystem.GetMyTierData().id >= 17)
        {
            popupAgent.ShowMessage("챔피언 티어에서는 상대를 재선택할 수 없습니다.");
            return;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        if (itemsDB.GetItem(33).value <= 0)
        {
            return;
        }
        itemsDB.AddItem(33, -1);
        FindBattleUser();
    }
    public void FindBattleUser()
    {
        if (OfflineMode.Enabled) return;
        if (trans.childCount > 0)
        {
            foreach (Transform child in trans)
            {
                Destroy(child.gameObject);
            }
        }

        BackEnd.Leaderboard.BackendUserLeaderboardReturnObject bro = null;
        bro = Backend.Leaderboard.User.GetMyLeaderboard(key, 10);

        if (bro.IsSuccess() == false)
        {
            return;
        }

        Debug.Log("리더보드 총 유저 등록 수 : " + bro.GetTotalCount());

        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();
        List<BackEnd.Leaderboard.UserLeaderboardItem> userList = new List<BackEnd.Leaderboard.UserLeaderboardItem>();
        foreach (BackEnd.Leaderboard.UserLeaderboardItem item in bro.GetUserLeaderboardList())
        {
            if (item.gamerInDate == Backend.PlayerInDate)
            {
                continue; // Skip the current user
            }
            userList.Add(item);
        }
        //shuffle the list
        for (int i = 0; i < userList.Count; i++)
        {
            int randomIndex = UnityEngine.Random.Range(i, userList.Count);
            var temp = userList[i];
            userList[i] = userList[randomIndex];
            userList[randomIndex] = temp;
        }
        List<(string, int)> findEnemyUserList = new List<(string, int)>();

        int userCount = pvpRankSystem.GetMyTierData().id >= 15 ? 1 : 3;

        for (int i = 0; i < math.min(userCount, userList.Count); i++)
        {
            if (i >= enemyDecks.Length)
            {
                GameObject enemyDeck = Instantiate(enemyDeckPrefab, trans);
                container.Inject(enemyDeck.GetComponent<PvpUserDeckObj>());
                enemyDeck.GetComponent<RankObj>().InitPvpUser(playerFriendDB.GetPlayerData(userList[i].gamerInDate), int.Parse(userList[i].score));
                findEnemyUserList.Add((userList[i].gamerInDate, int.Parse(userList[i].score)));
            }
        }
        NewPvpDB pvpDB = DatabaseCenter.Get<NewPvpDB>();
        pvpDB.SetFindEnemyUserList(findEnemyUserList);
    }
}