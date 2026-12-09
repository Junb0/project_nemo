using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;
using BackEnd;

public class EventRankPopup : MonoBehaviour
{
    [SerializeField]private GameObject rankUI;
    [SerializeField]private GameObject loading;
    [SerializeField]private RankObj myRankUI;

    [Inject(Id = "1")] private SummerEventSystem summerEventSystem;
    private SMEventStageRankSystem smEventStageRankSystem;

    private List<RankObj> rankObjs = new List<RankObj>();

    [SerializeField]private Transform parent;

    private bool isInit = false;

    private System.IDisposable rankLoadSubscription;

    private void Start()
    {
        // SetRankSystem으로 다른 랭킹(예: 차원 콜로세움 주간/최종)을 넣지 않았으면 기존처럼 여름 이벤트 랭킹을 쓴다.
        if (smEventStageRankSystem == null)
        {
            smEventStageRankSystem = summerEventSystem.StageRankSystem;
        }
        Init();
        rankLoadSubscription = smEventStageRankSystem.OnRankDataLoad.Subscribe(_ => ShowTopRank()).AddTo(this);
        UpdateTopRank();
        ShowMyRank();
        isInit = true;
    }

    /// <summary>표시할 랭킹을 바꾼다. Start 전에 부르면 그 랭킹으로 시작하고, 뒤에 부르면 바로 다시 불러온다.</summary>
    public void SetRankSystem(SMEventStageRankSystem rankSystem)
    {
        smEventStageRankSystem = rankSystem;
        if (!isInit) return;
        rankLoadSubscription?.Dispose();
        rankLoadSubscription = smEventStageRankSystem.OnRankDataLoad.Subscribe(_ => ShowTopRank()).AddTo(this);
        UpdateTopRank();
        ShowMyRank();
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
        for(int i=0;i<50;i++)
        {
            GameObject rankObj = Instantiate(rankUI, parent);
            rankObj.SetActive(false);
            rankObjs.Add(rankObj.GetComponent<RankObj>());
        }
    }

    public void UpdateTopRank()
    {
        loading.SetActive(true);
        smEventStageRankSystem.UpdateStageRank();
    }

    public void ShowTopRank()
    {
        List<RankDB.RankData> rankData = smEventStageRankSystem.GetRankData();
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

        RankDB.RankData rankData = smEventStageRankSystem.GetMyRankData();
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();

        myRankUI.gameObject.SetActive(true);
        long score = rankData.score;
        int stage = (int)(score / 10000000000);
        
        playerFriendDB.GetPlayerDataAsync(Backend.UserInDate, (data) =>
        {
            myRankUI.InitEventRank(data, rankData.rank, (int)score);
        });
    }
}
