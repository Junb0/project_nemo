using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>엔딩 뒤 로비 확인(docs/steam/PLAN.md 4장): 9판을 다 깬 fixture로 지도(등급 · 모드) · 덱 · 유닛 화면을 찍는다.
/// tools/editor_cmd.sh "run SteamEndingCheck.Start". 그림 Temp/ending_*.png, 결과 Temp/steam_ending.txt. 세이브는 안 쓴다.</summary>
[InitializeOnLoad]
public static class SteamEndingCheck
{
    private const string KEY = "SteamEnding.On";
    private static string Root => Directory.GetParent(Application.dataPath).FullName;
    private static int step;
    private static double at, startAt;

    static SteamEndingCheck() => EditorApplication.update += Tick;

    public static string Start()
    {
        if (EditorApplication.isPlaying) return "error: 플레이 중";
        SteamGameView.Landscape();
        SessionState.SetBool(KEY, true);
        GoldenMasterFixture.FixturePath = Path.Combine(Root, "GoldenMaster/steam_fixtures/ending_save.json").Replace((char)92, (char)47);
        SteamDevRun.Set(null);
        EditorSceneManager.OpenScene("Assets/Scenes/LoginScene.unity");
        EditorApplication.EnterPlaymode();
        return "started";
    }

    private static readonly (string name, System.Action<SteamLobby> act)[] shots =
    {
        ("map0", l => l.ShowMap()),
        ("map5", l => { SteamMission.SelectedGrade = 5; l.ShowMap(); }),
        ("deck_boss", l => l.ShowMode(SteamMission.Mode.BossRush)),
        ("deck_daily", l => l.ShowMode(SteamMission.Mode.Daily)),
        ("units", l => l.ShowUnits()),
        ("map_en", l => { SteamText.Language = 1; l.Rebuild(); l.ShowMap(); }),
        ("units_en", l => l.ShowUnits()),
    };

    private static void Tick()
    {
        if (!SessionState.GetBool(KEY, false) || !EditorApplication.isPlaying) return;
        double now = EditorApplication.timeSinceStartup;
        if (startAt == 0) { startAt = now; Application.runInBackground = true; }
        if (now - startAt > 120) { Finish("시간 초과"); return; }
        var lobby = SteamLobby.Instance;
        if (lobby == null || !lobby.IsReady || !lobby.IsShown) return;
        if (at == 0) { at = now + 2; return; }
        if (now < at) return;
        at = now + 1.2;
        if (step > 0 && step % 2 == 1) ScreenCapture.CaptureScreenshot(Path.Combine(Root, "Temp", $"ending_{shots[step / 2].name}.png"));
        else if (step / 2 >= shots.Length) { Finish("끝"); return; }
        else shots[step / 2].act(lobby);
        step++;
    }

    private static void Finish(string result)
    {
        var earned = new List<string>(SteamAchievements.Earned());
        File.WriteAllText(Path.Combine(Root, "Temp", "steam_ending.txt"), $"결과: {result}\n열린 유닛 {SteamCampaign.UnlockedUnits(DatabaseCenter.Get<SteamCampaignDB>()).Count()}\n업적: {string.Join(", ", earned)}\n로그 파일: {SteamLog.Dir}\n");
        SessionState.SetBool(KEY, false);
        SteamText.Language = 0;
        GoldenMasterFixture.FixturePath = "";
        EditorApplication.ExitPlaymode();
    }
}
