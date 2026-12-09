using UnityEngine;
using UniRx;

// 스팀판: 보상형 광고 SDK(AppLovin MAX)를 뺐다. 광고 보상 버튼은 광고 없이 바로 보상을 준다.
public class AdjustManager : MonoBehaviour
{
    private static AdjustManager _instance;
    public static AdjustManager Instance
    {
        get { return _instance; }
    }

    public Subject<Unit> OnNotReadyAdsOnTryAds = new Subject<Unit>();

    public void Awake()
    {
        _instance = this;
    }

    public void ShowAds(System.Action callback, string log)
    {
        callback?.Invoke();
    }
}
