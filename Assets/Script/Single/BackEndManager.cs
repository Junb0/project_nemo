using System;
using UnityEngine;
using UnityEngine.Events;
using UniRx;

// 스팀판: 뒤끝 SDK를 뺐다(docs/steam/PLAN.md 1-6). 남은 일은 시간(PC 시계)과 초기화 신호뿐이다.
public class BackEndManager
{
    public static BackEndManager Instance
    {
        get
        { return instance; }
    }
    private static BackEndManager instance = null;

    private bool isInit = false;
    public bool IsInit
    {
        get { return isInit; }
    }
    private DateTime lastServerTime = DateTime.MinValue;
    private DateTime lastLocalTime;
    public Subject<Unit> OnInit = new Subject<Unit>();

    private readonly OfflineTextFilter filterManager = new OfflineTextFilter();
    public OfflineTextFilter FilterManager => filterManager;

    public BackEndManager()
    {
        if (instance == null)
            instance = this;

        Init();
        LoadTime();
    }

    public void LoadTime()
    {
        lastServerTime = GetRealServerTime();

        lastLocalTime = DateTime.Now;
        Debug.Log("ReLoadTime");
    }

    public System.TimeSpan GetLocalTimeDiff()
    {
        DateTime now = DateTime.Now;
        return now - lastLocalTime;
    }

    public void Init()
    {
        isInit = true;
        OnInit.OnNext(Unit.Default);
    }

    public void SetUp()
    {
    }

    // 서버 시간 대신 PC 시계(docs/steam/PLAN.md 1-3). 예전처럼 UTC에 9시간을 더한 한국 시각을 돌려준다
    // (일일 초기화 등 날짜 경계가 KST 기준으로 짜여 있어 그대로 둔다).
    public DateTime GetRealServerTime()
    {
        return DateTime.UtcNow.AddHours(9);
    }

    public DateTime GetCurrentServerTime(UnityAction<DateTime> action = null)
    {
        // 오프라인은 로그인 대기가 없어 TimeChecker.Start보다 먼저 불릴 수 있다.
        BackEndManagerTimeChecker.Instance?.CheckTime();
        DateTime now = DateTime.Now;
        DateTime result = lastServerTime + (now - lastLocalTime);
        action?.Invoke(result);
        return result;
    }

    public string GetUserInDate()
    {
        return "";
    }

    public string GetNickName(string inDate)
    {
        return "";
    }
}

// 스팀판: 뒤끝 툴킷의 금칙어 필터를 대신한다. 혼자 하는 게임이라 거르지 않는다.
public class OfflineTextFilter
{
    public bool IsFilteredString(string text)
    {
        return false;
    }
}
