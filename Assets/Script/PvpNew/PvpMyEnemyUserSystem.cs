using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;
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
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
}