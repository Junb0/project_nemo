using UnityEngine;

// 스팀판 개발용: 노멀 스테이지에 들어갈 때 웨이브 txt를 Resources/SteamRuns/<이름>.txt로 바꿔 끼운다.
// 에디터와 개발 빌드에서만 켜진다. 켜고 끄는 곳은 Tools > Dev > 1판 프로토타입(SteamRunPrototype.cs). docs/steam/PLAN.md 2-3.
public static class SteamDevRun
{
    public const string KEY = "steam_dev_run";

    public static string Current
    {
        get
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            string v = PlayerPrefs.GetString(KEY, "");
            return v.Length > 0 ? v : null;
#else
            return null;
#endif
        }
    }

    public static void Set(string runName)
    {
        if (string.IsNullOrEmpty(runName)) PlayerPrefs.DeleteKey(KEY);
        else PlayerPrefs.SetString(KEY, runName);
        PlayerPrefs.Save();
    }

    // 웨이브 txt를 읽는다. 개발용 판이 켜져 있고 노멀 스테이지면 그 판, 아니면 null(원래 경로로 읽는다).
    public static TextAsset LoadOverride()
    {
        string run = Current;
        if (run == null || NormalStageSystem.STAGE_TYPE != StageType.STAGE) return null;
        TextAsset t = Resources.Load<TextAsset>("SteamRuns/" + run);
        if (t == null) Debug.LogError("[SteamDevRun] 없는 판: " + run);
        else Debug.Log("[SteamDevRun] 웨이브 txt를 " + run + "로 바꿔 끼움");
        return t;
    }
}
