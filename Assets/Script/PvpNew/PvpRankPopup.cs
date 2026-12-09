using System;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;
using BackEnd;

public class PvpRankPopup : MonoBehaviour
{
    [SerializeField]private GameObject rankUI;
    [SerializeField]private GameObject loading;
    [SerializeField]private RankObj myRankUI;

    [Inject] private PvpRankSystem pvpRankSystem;
    [Inject] private DiContainer diContainer;

    private List<RankObj> rankObjs = new List<RankObj>();

    [SerializeField]private Transform parent;

    private bool isInit = false;

    private void Start()
    {
        
        Init();
        pvpRankSystem.OnRankDataLoad.Subscribe(_ => ShowTopRank()).AddTo(this);
        ShowMyRank();
        UpdateTopRank();
        isInit = true;
    }

    public void OnEnable()
    {
        if(isInit)
        {
            UpdateTopRank();
            ShowMyRank();
        }
    }

    public void Init()
    {
        for (int i = 0; i < 50; i++)
        {
            GameObject rankObj = Instantiate(rankUI, parent);
            rankObj.SetActive(false);
            rankObjs.Add(rankObj.GetComponent<RankObj>());
            diContainer.Inject(rankObjs[i]);
        }
    }

    public void UpdateTopRank()
    {
        loading.SetActive(true);
        pvpRankSystem.UpdateStageRank();
    }

    public void ShowTopRank()
    {
        List<RankDB.RankData> rankData = pvpRankSystem.GetRankData();
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();

        for (int i = 0; i < rankObjs.Count; i++)
        {
            rankObjs[i].gameObject.SetActive(false);
        }
        for (int i = 0; i < rankData.Count; i++)
        {

            RankObj rankObj = rankObjs[i];
            rankObj.gameObject.SetActive(true);
            long score = rankData[i].score;
            int stage = (int)(score / 10000000000);

            int index = i;

            playerFriendDB.GetPlayerDataAsync(rankData[index].indate, (data) =>
            {
                rankObj.InitEventRank(data, rankData[index].rank, (int)score);
            });

        }
        loading.SetActive(false);
        ShowMyRank();
    }
    public void ShowMyRank()
    {
        loading.SetActive(false);
        parent = rankUI.transform.parent;

        RankDB.RankData rankData = pvpRankSystem.GetMyRankData();
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();

        myRankUI.gameObject.SetActive(true);
        diContainer.Inject(myRankUI);
        long score = rankData.score;
        int stage = (int)(score / 10000000000);
        
        playerFriendDB.GetPlayerDataAsync(Backend.UserInDate, (data) =>
        {
            myRankUI.InitEventRank(data, rankData.rank, (int)score);
        });
    }
}