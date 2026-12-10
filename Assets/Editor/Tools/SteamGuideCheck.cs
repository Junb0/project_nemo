using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>첫 판 안내 확인(docs/steam/PLAN.md 3-2): 새 세이브로 로비 → 덱 → 1판을 돌며 안내 말풍선마다 그림을 찍고 넘긴다.
/// tools/editor_cmd.sh "run SteamGuideCheck.Start" (영어는 StartEnglish). 결과 Temp/steam_guides.txt, 그림 Temp/guide_*.png. fixture라 세이브는 안 쓴다.</summary>
[InitializeOnLoad]
public static class SteamGuideCheck
{
    private const string KEY = "SteamGuide.On", KEY_LANG = "SteamGuide.Lang";
    private static string Root => Directory.GetParent(Application.dataPath).FullName;
    private static string Report => Path.Combine(Root, "Temp", "steam_guides.txt");

    private static string line = "";
    private static double lineAt, idleAt, startAt, shotAt, panelAt;
    private static bool shot, entered, stageSeen;

    static SteamGuideCheck() => EditorApplication.update += Tick;

    public static string Start() => Begin(0);
    public static string StartEnglish() => Begin(1);

    private static string Begin(int language)
    {
        if (EditorApplication.isPlaying) return "error: 플레이 중";
        SteamGameView.Landscape();
        SessionState.SetBool(KEY, true);
        SessionState.SetInt(KEY_LANG, language);
        File.WriteAllText(Report, "도는 중\n");
        GoldenMasterFixture.FixturePath = Path.Combine(Root, "GoldenMaster/steam_fixtures/new_save.json").Replace((char)92, (char)47);
        SteamDevRun.Set(null);
        EditorSceneManager.OpenScene("Assets/Scenes/LoginScene.unity");
        EditorApplication.EnterPlaymode();
        return "started";
    }

    private static void Log(string s) => File.AppendAllText(Report, s + "\n");

    private static void Tick()
    {
        if (!SessionState.GetBool(KEY, false) || !EditorApplication.isPlaying) return;
        double now = EditorApplication.timeSinceStartup;
        if (startAt == 0) { startAt = idleAt = now; Application.runInBackground = true; }
        if (now - startAt > 420) { Finish("시간 초과"); return; }
        if (SteamLobby.Instance != null && !SteamLobby.Instance.IsReady) return;
        if (SteamText.Language != SessionState.GetInt(KEY_LANG, 0)) { SteamText.Language = SessionState.GetInt(KEY_LANG, 0); SteamLobby.Instance?.Rebuild(); }

        string cur = SteamTutorial.Showing;
        if (cur != null)
        {
            idleAt = now;
            var msg = Object.FindFirstObjectByType<TutorialMessage>();
            if (msg == null) return;
            string key = SteamTutorial.ShowingLine;
            if (key != line) { line = key; lineAt = now; shot = false; return; }
            if (!shot && now - lineAt > 3) { ScreenCapture.CaptureScreenshot(Path.Combine(Root, "Temp", $"guide_{SteamText.Languages[SteamText.Language]}_{key}.png")); Log("안내 " + key); shot = true; shotAt = now; }
            else if (shot && now - shotAt > 0.5) { msg.OnClickNextButton(); if (cur == "lab" && SteamTutorial.Showing == null) Finish("끝"); lineAt = now; shot = false; }
            return;
        }
        if (SteamLobby.Instance != null && SteamLobby.Instance.IsShown)
        {
            if (stageSeen) return; // 판이 끝나고 돌아옴: lab 안내를 기다린다
            if (SteamLobby.Instance.CurrentPanel != "deck") { SteamLobby.Instance.ShowDeck(1); idleAt = now; }
            else if (!entered && now - idleAt > 2.5) { entered = true; idleAt = now; SteamLobby.Instance.Enter(); }
            return;
        }
        var auto = AutoSystem.GetAutoIngameSystem();
        if (auto == null) return;
        if (!stageSeen) { stageSeen = true; idleAt = now; }
        Time.timeScale = 2f;
        // 안내가 없는 채로 2.5초가 지나면 자동을 잠깐 켜서 선택을 넘긴다
        if (!AutoSystem.IsAuto() && now - idleAt > 2.5) { auto.OnOffAuto(); idleAt = now; }
        else if (AutoSystem.IsAuto() && now - idleAt > 1.5) { auto.OnOffAuto(); idleAt = now; }
        var panel = Object.FindFirstObjectByType<StageResultPanel>();
        if (panel != null && panel.gameObject.activeInHierarchy && now - panelAt > 4)
        {
            if (AutoSystem.IsAuto()) auto.OnOffAuto();
            Time.timeScale = 1f;
            Log("판 끝 → 로비");
            panelAt = now;
            panel.OnLobby();
        }
    }

    private static void Finish(string result)
    {
        Log($"업적 {SteamAchievements.All.Count}개 중 이 세이브로 열리는 것: {string.Join(", ", SteamAchievements.Earned())}");
        Log("결과: " + result);
        SessionState.SetBool(KEY, false);
        SteamText.Language = 0;
        GoldenMasterFixture.FixturePath = "";
        EditorApplication.ExitPlaymode();
    }
}
