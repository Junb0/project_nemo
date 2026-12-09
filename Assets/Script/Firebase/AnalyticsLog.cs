using System;
using System.Collections.Generic;
using Firebase.Analytics;
using UnityEngine;

/// <summary>
/// 신규 유저 퍼널·리텐션 분석용 Firebase Analytics 이벤트. 이벤트 이름과 의미는 docs/ANALYTICS.md.
/// 에디터에서는 보내지 않고 로그만 남긴다(테스트·Golden Master 데이터가 섞이지 않게).
/// Firebase 준비(CrashlyticsInit) 전 이벤트는 모아 두었다가 준비되면 보낸다. 전송 오류는 게임에 영향이 없게 삼킨다.
/// </summary>
public static class AnalyticsLog
{
    private const int MAX_PENDING = 200;
    private static readonly object locker = new object();
    private static readonly List<KeyValuePair<string, Parameter[]>> pending = new List<KeyValuePair<string, Parameter[]>>();
    private static bool ready;
    private static float stageStartTime;

    // 스팀판은 분석 이벤트를 보내지 않는다(docs/steam/PLAN.md 1-4). 로그만 남긴다. Firebase SDK를 지울 때(1-6) 이 클래스를 정리한다.
    private static bool Send => false;

    /// <summary>Firebase 의존성 확인이 끝나면 부른다. 모아 둔 이벤트를 보낸다.</summary>
    public static void SetReady()
    {
        List<KeyValuePair<string, Parameter[]>> flush;
        lock (locker)
        {
            ready = true;
            flush = new List<KeyValuePair<string, Parameter[]>>(pending);
            pending.Clear();
        }
        foreach (var e in flush) Post(e.Key, e.Value);
    }

    public static void Event(string name, params Parameter[] parameters)
    {
        if (!Send)
        {
            Debug.Log("[Analytics] " + name);
            return;
        }
        lock (locker)
        {
            if (!ready)
            {
                if (pending.Count < MAX_PENDING) pending.Add(new KeyValuePair<string, Parameter[]>(name, parameters));
                return;
            }
        }
        Post(name, parameters);
    }

    public static void UserProperty(string name, string value)
    {
        if (!Send) return;
        try { FirebaseAnalytics.SetUserProperty(name, value); }
        catch (Exception e) { Debug.LogWarning("[Analytics] " + e.Message); }
    }

    private static void Post(string name, Parameter[] parameters)
    {
        try
        {
            if (parameters == null || parameters.Length == 0) FirebaseAnalytics.LogEvent(name);
            else FirebaseAnalytics.LogEvent(name, parameters);
        }
        catch (Exception e)
        {
            Debug.LogWarning("[Analytics] " + name + " " + e.Message);
        }
    }

    // ---------- 자주 쓰는 이벤트 ----------

    private static Parameter[] StageParams()
    {
        return new[]
        {
            new Parameter("mode", NormalStageSystem.STAGE_TYPE.ToString()),
            new Parameter("stage", NormalStageSystem.STAGE_KEY ?? ""),
            new Parameter("hard", NormalStageSystem.stageInfo != null && NormalStageSystem.stageInfo.isHardMode ? 1L : 0L),
        };
    }

    public static void StageStart()
    {
        stageStartTime = Time.realtimeSinceStartup;
        Event("stage_start", StageParams());
    }

    /// <summary>스테이지 종료. eventName은 stage_clear 또는 stage_fail. wave는 진행한 웨이브 수.</summary>
    public static void StageEnd(string eventName, int wave)
    {
        var parameters = new List<Parameter>(StageParams())
        {
            new Parameter("wave", (long)wave),
            new Parameter("duration_sec", (long)Mathf.Max(0, Time.realtimeSinceStartup - stageStartTime)),
        };
        Event(eventName, parameters.ToArray());
    }
}
