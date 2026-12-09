using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using Zenject;
using BackEnd;
using TMPro;

public class InfinityRankPopup : MonoBehaviour
{
    [SerializeField] private GameObject rankUI;
    [SerializeField] private GameObject loading;
    [SerializeField] private InfinityRankObj myRankUI;
    [SerializeField] private Transform parent;

    [SerializeField] private Button easyTabButton;
    [SerializeField] private Button normalTabButton;
    [SerializeField] private Button hardTabButton;
    [SerializeField] private Button rewardTabButton;

    [SerializeField] private GameObject rankTab;
    [SerializeField] private GameObject rewardTab;

    [Inject] private InfinitieModeRankSystem infinitieModeRankSystem;

    private List<InfinityRankObj> rankObjs = new List<InfinityRankObj>();
    private InfinitieModeSystem.InfiniteModeDifficulty currentDifficulty = InfinitieModeSystem.InfiniteModeDifficulty.Easy;
    private bool isInit = false;

    /// <summary>Start() 호출 전에 설정해야 합니다.</summary>
    public void SetInitialDifficulty(InfinitieModeSystem.InfiniteModeDifficulty difficulty)
    {
        currentDifficulty = difficulty;
    }

    private void Start()
    {
        Init();
        infinitieModeRankSystem.OnRankDataLoad.Subscribe(_ => ShowTopRank()).AddTo(this);

        easyTabButton.onClick.AddListener(()   => SelectDifficulty(InfinitieModeSystem.InfiniteModeDifficulty.Easy));
        normalTabButton.onClick.AddListener(() => SelectDifficulty(InfinitieModeSystem.InfiniteModeDifficulty.Normal));
        hardTabButton.onClick.AddListener(()   => SelectDifficulty(InfinitieModeSystem.InfiniteModeDifficulty.Hard));
        rewardTabButton.onClick.AddListener(() =>
        {
            rankTab.SetActive(false);
            rewardTab.SetActive(true);
            RefreshTabVisual(true);
        });

        SelectDifficulty(currentDifficulty);
        isInit = true;
    }

    private void OnEnable()
    {
        if (isInit)
            UpdateRank();
    }

    private void Init()
    {
        for (int i = 0; i < 50; i++)
        {
            GameObject rankObj = Instantiate(rankUI, parent);
            rankObj.SetActive(false);
            rankObjs.Add(rankObj.GetComponent<InfinityRankObj>());
        }
    }

    private void SelectDifficulty(InfinitieModeSystem.InfiniteModeDifficulty difficulty)
    {
        currentDifficulty = difficulty;
        RefreshTabVisual();
        UpdateRank();
    }

    private void RefreshTabVisual(bool isRewardTab = false)
    {
        easyTabButton.interactable   = (currentDifficulty != InfinitieModeSystem.InfiniteModeDifficulty.Easy) || isRewardTab;
        normalTabButton.interactable = (currentDifficulty != InfinitieModeSystem.InfiniteModeDifficulty.Normal) || isRewardTab;
        hardTabButton.interactable   = (currentDifficulty != InfinitieModeSystem.InfiniteModeDifficulty.Hard) || isRewardTab;
        rewardTabButton.interactable = !isRewardTab;

        rankTab.SetActive(!isRewardTab);
        rewardTab.SetActive(isRewardTab);
    }

    private void UpdateRank()
    {
        loading.SetActive(true);
        infinitieModeRankSystem.UpdateRank(currentDifficulty);
    }

    private void ShowTopRank()
    {
        List<RankDB.RankData> rankData = infinitieModeRankSystem.GetRankData();
        List<int> rankScores = infinitieModeRankSystem.GetRankScores();
        Debug.Log($"[InfinityRankPopup] ShowTopRank: rankData={rankData.Count}, rankScores={rankScores.Count}");
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();

        for (int i = 0; i < rankObjs.Count; i++)
            rankObjs[i].gameObject.SetActive(false);

        for (int i = 0; i < rankData.Count; i++)
        {
            InfinityRankObj rankObj = rankObjs[i];
            rankObj.gameObject.SetActive(true);

            int wave  = ExtractWave(rankData[i].score);
            long result = rankData[i].score;
            int index = i;
            playerFriendDB.GetPlayerDataAsync(rankData[index].indate, (data) =>
            {
                rankObj.InitEventRank(data, rankData[index].rank, wave);
                rankObj.SetResult(result);
            });
        }

        loading.SetActive(false);
        ShowMyRank();
    }
    

    private void ShowMyRank()
    {
        RankDB.RankData myRank = infinitieModeRankSystem.GetMyRankData();
        int myScore = infinitieModeRankSystem.GetMyRankScore();
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();

        myRankUI.gameObject.SetActive(true);
        int wave = ExtractWave(myRank.score);
        playerFriendDB.GetPlayerDataAsync(Backend.UserInDate, (data) =>
        {
            myRankUI.InitEventRank(data, myRank.rank, wave);
            myRankUI.SetResult(myRank.score);
        });
    }

    // wave * 10_000_000L + score 에서 wave 추출
    private static int ExtractWave(long result) => (int)(result / 10_000_000L);
}
