using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;
using System.Linq;

public class SeasonPassUI : MonoBehaviour
{
    [SerializeField] private SeasonPassRewardIcon[] rewardIcons;
    public SeasonPassRewardIcon[] RewardIcons
    {
        get{ return rewardIcons; }
    }
    [SerializeField] private SeasonPassRewardIcon[] payRewardIcons;
    public SeasonPassRewardIcon[] PayRewardIcons
    {
        get{ return payRewardIcons; }
    }

    [SerializeField] private SlicedFilledImage pointSlider;
    public SlicedFilledImage PointSlider
    {
        get{ return pointSlider; }
    }

    [SerializeField] private TextMeshProUGUI pointText;


    private SeasonPassInfoDatabase.SeasonPassElemental[] seasonPassElementals;
    public SeasonPassInfoDatabase.SeasonPassElemental[] SeasonPassElementals
    {
        get{ return seasonPassElementals; }
    }

    private SeasonPassInfoDatabase seasonPassInfoDatabase;
    private SeasonPassDB seasonPassDB;

    private SeasonPassDB.PassData nowPassData;

    public Subject<int> OnChangePass = new Subject<int>();

    public void Start()
    {
        SeasonPassDB seasonPassDB = DatabaseCenter.Get<SeasonPassDB>();
        seasonPassDB.OnPayPassSubject.Subscribe(id => SetButtonState());

        rewardIcons.Select(rewardIcon => rewardIcon.OnRewardSubject)
            .Merge()
            .Subscribe(id => AddLastRewarded());

        payRewardIcons.Select(rewardIcon => rewardIcon.OnRewardSubject)
            .Merge()
            .Subscribe(id => AddPayLastRewarded());
    
        seasonPassDB.OnAddPointSubject
            .Subscribe(id => 
            {           
                SetPointText();
                SetButtonState();
            });
    }

    public void AddLastRewarded()
    {
        nowPassData.lastRewardedIndex += 1;

        SetButtonState();
    }

    public void AddPayLastRewarded()
    {
        nowPassData.payLastRewaredIndex += 1;

        SetButtonState();
    }

    public void AddPoint()
    {
        SeasonPassDB seasonPassDB = DatabaseCenter.Get<SeasonPassDB>();
        seasonPassDB.AddPoint(nowPassData.id, 100);
    }

    public void OnBuyPass()
    {
        SeasonPassDB seasonPassDB = DatabaseCenter.Get<SeasonPassDB>();
        seasonPassDB.BuyPass(nowPassData.id);
    }

    public void SetPointText()
    {
        pointSlider.fillAmount = nowPassData.nowPoint / (float)seasonPassInfoDatabase.GetSeasonPassInfo(1).maxPoint;
        pointText.text = string.Format("{0}pt", nowPassData.nowPoint, seasonPassInfoDatabase.GetSeasonPassInfo(1).maxPoint); 
    }

    public void Load(int passID)
    {
        seasonPassDB = DatabaseCenter.Get<SeasonPassDB>();
        seasonPassInfoDatabase = DatabaseCenter.Get<SeasonPassInfoDatabase>();
        seasonPassElementals 
            = seasonPassInfoDatabase.GetSeasonPassRewardElementals(passID);
        SeasonPassInfoDatabase.SeasonPassInfo seasonPassInfo
            = seasonPassInfoDatabase.GetSeasonPassInfo(passID);

        // nowPassData = seasonPassDB.LoadPassData(passID);

        for(int i = 0; i < seasonPassElementals.Length; ++i)
        {
            rewardIcons[i].SetReward(i, seasonPassElementals[i].rewardIndex, seasonPassElementals[i].rewardCount);
            payRewardIcons[i].SetReward(i, seasonPassElementals[i].payRewardIndex, seasonPassElementals[i].payRewardCount);
        
            rewardIcons[i].gameObject.SetActive(true);
            payRewardIcons[i].gameObject.SetActive(true);
        }

        for(int i = seasonPassElementals.Length; i < rewardIcons.Length; ++i)
        {
            rewardIcons[i].gameObject.SetActive(false);
            payRewardIcons[i].gameObject.SetActive(false);
        }

        SetPointText();

        SetButtonState();

        OnChangePass.OnNext(passID);
    }

    public void SetButtonState()
    {
        int nowPt = nowPassData.nowPoint;
        int lastRewardedIndex = nowPassData.lastRewardedIndex;
        int payLastRewardedIndex = nowPassData.payLastRewaredIndex;

        bool isPay = nowPassData.isPay;

        for(int i = 0; i < seasonPassElementals.Length; ++i)
        {
            SetButtonState(nowPt, seasonPassElementals[i].point, lastRewardedIndex, i, rewardIcons[i]);

            if(isPay)
            {
                payRewardIcons[i].SetLock(false);
                SetButtonState(nowPt, seasonPassElementals[i].point, payLastRewardedIndex, i, payRewardIcons[i]);
            }
            else
            {
                payRewardIcons[i].SetLock(true);
            }
        }
    }

    private void SetButtonState(int nowPoint, int targetPoint, int lastRewardedIndex, int index, SeasonPassRewardIcon seasonPassRewardIcon)
    {
        if(nowPoint >= targetPoint && lastRewardedIndex + 1 == index)
        {
            seasonPassRewardIcon.SetCanReward(true);
        }
        else
        {
            seasonPassRewardIcon.SetCanReward(false);
        }

        if(lastRewardedIndex >= index)
        {
            seasonPassRewardIcon.SetLock(true);
        }
    }
}
