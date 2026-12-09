
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using System.Linq;
using UniRx;

public class AdsDB : Database, IDatabaseLoad
{

    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }

    // 광고 제거가 활성화되면 발행된다. 예전에는 접근할 때마다 새 Subject를 돌려줘서 구독이 동작하지 않았다(decisions.md 19).
    public Subject<Unit> OnActiveNoAds { get; } = new Subject<Unit>();

    private bool isNoAds = false;

    public Subject<Unit> OnCheckNoAdsCall = new Subject<Unit>();
    

    public AdsDB()
    {
    }

    public void SetNoAds(bool isNoAds)
    {
        this.isNoAds = isNoAds;
        // 멤버십 확인은 광고 제거가 없는 유저에게도 SetNoAds(false)를 부르므로, 활성일 때만 알린다.
        if (isNoAds)
        {
            OnActiveNoAds.OnNext(Unit.Default);
        }
    }


    public bool IsNoAds()
    {
        return isNoAds;
    }

}
