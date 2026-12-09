using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
public class RankSystem : MonoBehaviour
{
    [SerializeField]private GameObject rankUI;
    [SerializeField] private GameObject guildUI;
    [SerializeField] private GameObject towerUI;
    [SerializeField]private GameObject loading;
    [SerializeField]private RankObj myRankUI;

    private Transform parent;

    private void Start()
    {
        for (int i = 0; i < 50; i++)
        {
            GameObject rankObj = Instantiate(rankUI, rankUI.transform.parent);
            rankObj.SetActive(false);
        }
        for (int i = 0; i < 50; i++)
        {
            GameObject rankObj = Instantiate(guildUI, guildUI.transform.parent);
            rankObj.SetActive(false);
        }
        for(int i=0;i<50;i++)
        {
            GameObject rankObj = Instantiate(towerUI, towerUI.transform.parent);
            rankObj.SetActive(false);
        }
        RankDB.OnRankDataLoad.Subscribe(_ => ShowTopRank()).AddTo(this);
        RankDB.OnGuildDataLoad.Subscribe(_ => ShowGuildTopRank()).AddTo(this);
        RankDB.OnTowerDataLoad.Subscribe(_ => ShowTowerTopRank()).AddTo(this);
        RankDB.OnStageHardDataLoad.Subscribe(_ => ShowHardTopRank()).AddTo(this);
        UpdateTopRank();
        
    }
    public void UpdateTopRank()
    {
        loading.SetActive(true);
        parent = rankUI.transform.parent;
        RankDB rankDB = DatabaseCenter.Get<RankDB>();
        rankDB.UpdateStageRank();
    }
    public void UpdateHardTopRank()
    {
        loading.SetActive(true);
        parent = rankUI.transform.parent;
        RankDB rankDB = DatabaseCenter.Get<RankDB>();
        rankDB.UpdateHardStageRank();
    }
    public void UpdateGuildRank()
    {
        loading.SetActive(true);
        parent = rankUI.transform.parent;
        RankDB rankDB = DatabaseCenter.Get<RankDB>();
        rankDB.UpdateGuildRank();
    }
    public void UpdateTowerRank()
    {
        loading.SetActive(true);
        parent = rankUI.transform.parent;
        RankDB rankDB = DatabaseCenter.Get<RankDB>();
        rankDB.UpdateTowerRank();
    }
    public void ShowTopRank()
    {
        loading.SetActive(false);
        parent = rankUI.transform.parent;
        RankDB rankDB = DatabaseCenter.Get<RankDB>();
        List<RankDB.RankData> rankData = rankDB.GetRankData();
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();

        for (int i = 0; i < parent.childCount; i++)
        {
            parent.GetChild(i).gameObject.SetActive(false);
        }
        for (int i = 0; i < rankData.Count; i++)
        {

            GameObject rankObj = parent.GetChild(i + 3).gameObject;
            rankObj.SetActive(true);
            long score = rankData[i].score;
            int stage = (int)(score / 10000000000);

            int index = i;

            playerFriendDB.GetPlayerDataAsync(rankData[index].indate, (data) =>
            {
                rankObj.GetComponent<RankObj>().Init(data, rankData[index].rank, stage, 0, "");
            });

        }
        ShowMyRank();
    }
    public void ShowHardTopRank()
    {
        loading.SetActive(false);
        parent = rankUI.transform.parent;
        RankDB rankDB = DatabaseCenter.Get<RankDB>();
        List<RankDB.RankData> rankData = rankDB.GetHardRankData();
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();

        for (int i = 0; i < parent.childCount; i++)
        {
            parent.GetChild(i).gameObject.SetActive(false);
        }
        for (int i = 0; i < rankData.Count; i++)
        {

            GameObject rankObj = parent.GetChild(i + 3).gameObject;
            rankObj.SetActive(true);
            long score = rankData[i].score;
            int stage = (int)(score / 10000000000);

            int index = i;

            playerFriendDB.GetPlayerDataAsync(rankData[index].indate, (data) =>
            {
                rankObj.GetComponent<RankObj>().Init(data, rankData[index].rank, stage, 0, "");
            });

        }
        ShowMyHardRank();
    }
    public void ShowMyRank()
    {
        loading.SetActive(false);
        parent = rankUI.transform.parent;
        RankDB rankDB = DatabaseCenter.Get<RankDB>();
        RankDB.RankData rankData = rankDB.GetMyRankData();
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();

        myRankUI.gameObject.SetActive(true);
        long score = rankData.score;
        int stage = (int)(score / 10000000000);
        playerFriendDB.GetPlayerDataAsync(rankData.indate, (data) =>
        {
            myRankUI.Init(data, rankData.rank, stage, 0, "");
        });
    }
    public void ShowMyHardRank()
    {
        loading.SetActive(false);
        parent = rankUI.transform.parent;
        RankDB rankDB = DatabaseCenter.Get<RankDB>();
        RankDB.RankData rankData = rankDB.GetMyHardRankData();
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();

        myRankUI.gameObject.SetActive(true);
        long score = rankData.score;
        int stage = (int)(score / 10000000000);
        playerFriendDB.GetPlayerDataAsync(rankData.indate, (data) =>
        {
            myRankUI.Init(data, rankData.rank, stage, 0, "");
        });
    }
    public void ShowGuildTopRank()
    {
        loading.SetActive(false);
        parent = rankUI.transform.parent;
        RankDB rankDB = DatabaseCenter.Get<RankDB>();
        List<RankDB.RankData> rankData = rankDB.GetGuildData();
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();


        for (int i = 0; i < parent.childCount; i++)
        {
            parent.GetChild(i).gameObject.SetActive(false);
        }
        for (int i = 0; i < rankData.Count; i++)
        {
            GameObject rankObj = parent.GetChild(i + 53).gameObject;
            rankObj.SetActive(true);
            long score = rankData[i].score;
            int stage = (int)(score);
            rankObj.GetComponent<GuildRankObj>().Init(stage, rankData[i].rank, rankData[i].nickname, rankData[i].guildMaster, rankData[i].memberCount);
        }
    }
    public void ShowTowerTopRank()
    {
        loading.SetActive(false);
        parent = rankUI.transform.parent;
        RankDB rankDB = DatabaseCenter.Get<RankDB>();
        List<RankDB.RankData> rankData = rankDB.GetTowerRankData();
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();

        for (int i = 0; i < parent.childCount; i++)
        {
            parent.GetChild(i).gameObject.SetActive(false);
        }
        for (int i = 0; i < rankData.Count; i++)
        {

            GameObject rankObj = parent.GetChild(i + 103).gameObject;
            rankObj.SetActive(true);
            long score = rankData[i].score;
            int stage = (int)(score / 10000000000);

            int index = i;

            playerFriendDB.GetPlayerDataAsync(rankData[index].indate, (data) =>
            {
                rankObj.GetComponent<RankObj>().Init(data, rankData[index].rank, stage, 0, "");
                rankObj.GetComponent<RankObj>().SetTowerScore(stage);
            });

        }
        ShowMyTowerRank();
    }
    public void ShowMyTowerRank()
    {
        loading.SetActive(false);
        parent = rankUI.transform.parent;
        RankDB rankDB = DatabaseCenter.Get<RankDB>();
        RankDB.RankData rankData = rankDB.GetMyTowerRankData();
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();

        myRankUI.gameObject.SetActive(true);
        long score = rankData.score;
        int stage = (int)(score / 10000000000);
        playerFriendDB.GetPlayerDataAsync(rankData.indate, (data) =>
        {
            myRankUI.Init(data, rankData.rank, stage, 0, "");
            myRankUI.SetTowerScore(stage);
        });
    }
}
