using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using UniRx;

public class AdjustManager : MonoBehaviour
{
    private static AdjustManager _instance;
    public static AdjustManager Instance
    {
        get { return _instance; }
    }
    private System.Action rewardCallback = null;
    private string log;

    private string rewardId = "ecda9631789f6eb7";

    private static string AOS_REWARD_ID = "ecda9631789f6eb7";
    private static string IOS_REWARD_ID = "c66bac97972062b3";

    public Subject<Unit> OnNotReadyAdsOnTryAds = new Subject<Unit>();

    public void Awake()
    {
        _instance = this;

        #if UNITY_IOS
            rewardId = IOS_REWARD_ID;
        #elif UNITY_ANDROID
            rewardId = AOS_REWARD_ID;
        #else
            rewardId = AOS_REWARD_ID;
        #endif

        SetAD();
    }
    private void LoadRewardedAd()
    {
        MaxSdk.LoadRewardedAd(rewardId);
    }

    public void SetAD()
    {
        MaxSdkCallbacks.OnSdkInitializedEvent += (MaxSdkBase.SdkConfiguration sdkConfiguration) => {
            LoadRewardedAd();
        };

        MaxSdk.SetSdkKey("41IaNpMPRgx8XH1N5MHTx78TPATsr29r77s4Qp1fRxNkMKhG1JMJ2u0oyDrl46kTIlGZ40B_GaMQOgbVBTSTXW");
        MaxSdk.InitializeSdk();
        MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnReward;
        MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnDisplayed;
    }

    public void ShowAds(System.Action callback, string log)
    {
        AdsDB adsDB = DatabaseCenter.Get<AdsDB>();
        if(adsDB.IsNoAds())
        {
            callback?.Invoke();
            return;
        }

        if(!MaxSdk.IsRewardedAdReady(rewardId))
        {
            OnNotReadyAdsOnTryAds.OnNext(Unit.Default);
            MaxSdk.LoadRewardedAd(rewardId);
            return;
        }

        MaxSdk.ShowRewardedAd(rewardId);
        rewardCallback = callback;
        this.log = log;
    }

    public void OnReward(string x, MaxSdkBase.Reward y, MaxSdk.AdInfo z)
    {
        Debug.Log("OnReward");
        if(rewardCallback != null)
        {
            rewardCallback?.Invoke();
            rewardCallback = null;

            Param param = new Param();
            param.Add("reward", log);
            
            Backend.GameLog.InsertLogV2("ads_viewed", param);
            AnalyticsLog.Event("ad_reward", new Firebase.Analytics.Parameter("placement", log ?? ""));
            Debug.Log("Ads Viewed: " + log);
        }
        MaxSdk.LoadRewardedAd(rewardId);

    }
    public void OnDisplayed(string x, MaxSdk.AdInfo z)
    {
        Debug.Log("OnDisplayed");
        MaxSdk.LoadRewardedAd(rewardId);
    }
}
