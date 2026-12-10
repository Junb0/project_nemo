using UnityEngine;

/// <summary>
/// 신규 유저 퍼널·리텐션 분석 이벤트를 부르는 자리. 모바일판은 Firebase Analytics로 보냈다(이벤트 목록 docs/ANALYTICS.md).
/// 스팀판은 Firebase를 지웠고 아무것도 보내지 않는다(docs/steam/PLAN.md 1-4, 1-6). 플레이테스트 지표는 SteamMetrics가 로컬 파일로 남기고, 여기서는 tutorial_step만 넘긴다.
/// </summary>
public static class AnalyticsLog
{
    /// <summary>이벤트 파라미터(이름, 값). 예전 AnalyticsLog.Parameter 자리.</summary>
    public readonly struct Parameter
    {
        public readonly string Name;
        public readonly object Value;
        public Parameter(string name, string value) { Name = name; Value = value; }
        public Parameter(string name, long value) { Name = name; Value = value; }
        public Parameter(string name, double value) { Name = name; Value = value; }
    }

    public static void SetReady() { }

    public static void Event(string name, params Parameter[] parameters)
    {
        if (name == "tutorial_step" && parameters.Length > 0) SteamMetrics.TutorialStep(parameters[0].Value);
    }

    public static void UserProperty(string name, string value) { }

    public static void StageStart() { }

    /// <summary>스테이지 종료. eventName은 stage_clear 또는 stage_fail. wave는 진행한 웨이브 수.</summary>
    public static void StageEnd(string eventName, int wave) { }
}
