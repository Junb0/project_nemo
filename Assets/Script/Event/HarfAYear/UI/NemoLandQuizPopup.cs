using TMPro;
using UnityEngine;
using Zenject;
using System.Collections.Generic;
using UniRx;
using BackEnd;
using UnityEngine.UI;
using DG.Tweening;

public class NemoLandQuizPopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI leftCoinText;
    [SerializeField]private GameObject rankUI;
    [SerializeField]private GameObject loading;
    [SerializeField]private RankObj myRankUI;

    [Inject] private NemoLandSystem nemoLandSystem;

    private List<RankObj> rankObjs = new List<RankObj>();

    [SerializeField]private Transform parent;
    [SerializeField] private Button switchButton;
    [SerializeField] private Sprite dailySprite;
    [SerializeField] private Sprite totalSprite;

    private bool isInit = false;

    private NemoLandQuizSystem.RankType state = NemoLandQuizSystem.RankType.Daily;

    private void Start()
    {
        Init();
        nemoLandSystem.QuizSystem.OnRankDataLoad.Subscribe(_ => ShowTopRank()).AddTo(this);
        UpdateTopRank();
        ShowMyRank(state);

        leftCoinText.text = "일일 노블 코인 획득량: " + nemoLandSystem.QuizSystem.GetTodayCoin().ToString() + " / " + NemoLandQuizSystem.TODAY_MAX_COIN.ToString();
        isInit = true;
    }

    public void OnEnable()
    {
        if(isInit)
        {
            UpdateTopRank();
            ShowMyRank(state);
        }
    }

    public void Init()
    {
        for(int i=0;i < 50;i++)
        {
            GameObject rankObj = Instantiate(rankUI, parent);
            rankObj.SetActive(false);
            rankObjs.Add(rankObj.GetComponent<RankObj>());
        }
    }

    public void UpdateTopRank()
    {
        loading.SetActive(true);
        nemoLandSystem.QuizSystem.UpdateStageRank(rankType: state);
    }
    public void StateRank()
    {
        state = !state.Equals(NemoLandQuizSystem.RankType.Total) ? NemoLandQuizSystem.RankType.Total : NemoLandQuizSystem.RankType.Daily;
        UpdateTopRank();
        ShowMyRank(state);
    }

    public void ShowTopRank()
    {
        List<RankDB.RankData> rankData = nemoLandSystem.QuizSystem.GetRankData(state);
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();

        for (int i = 0; i < rankObjs.Count; i++)
        {
            rankObjs[i].gameObject.SetActive(false);
        }
        for (int i = 0; i < rankData.Count; i++)
        {

            RankObj rankObj = rankObjs[i];
            rankObj.gameObject.SetActive(true);
            long score = rankData[i].score / 10000000000;

            int index = i;

            playerFriendDB.GetPlayerDataAsync(rankData[index].indate, (data) =>
            {
                rankObj.InitEventRank(data, rankData[index].rank, (int)score);
            });

        }
        loading.SetActive(false);
        ShowMyRank(state);
    }
    public void ShowMyRank(NemoLandQuizSystem.RankType rankType = NemoLandQuizSystem.RankType.Total)
    {
        loading.SetActive(false);
        parent = rankUI.transform.parent;

        RankDB.RankData rankData = nemoLandSystem.QuizSystem.GetMyRankData(rankType);
        PlayerFriendDB playerFriendDB = DatabaseCenter.Get<PlayerFriendDB>();

        myRankUI.gameObject.SetActive(true);
        long score = rankData.score/ 10000000000;
        
        playerFriendDB.GetPlayerDataAsync(Backend.UserInDate, (data) =>
        {
            myRankUI.InitEventRank(data, rankData.rank, (int)score);
        });

        switchButton.image.sprite = rankType == NemoLandQuizSystem.RankType.Daily ? dailySprite : totalSprite;
        switchButton.transform.localScale = Vector3.one;
        switchButton.transform.DOKill();
        switchButton.transform.DOScaleX(-1, 0.1f).OnComplete(() =>
        {
            switchButton.transform.DOScaleX(1, 0.1f);
        });
    }
}
