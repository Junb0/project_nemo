using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;

// 영어로 자동 플레이하면서 화면에 남은 한국어와 넘치는 글자를 모은다(docs/steam/PLAN.md 4-7).
// tools/editor_cmd.sh "run SteamEnglishCheck.Start" → 끝나면 Temp/english/left.txt, 그림은 Temp/english/*.png. 언어 설정은 끝나고 되돌린다.
[InitializeOnLoad]
public static class SteamEnglishCheck
{
    private const string KEY_ON = "SteamEnglish.On", KEY_BACK = "SteamEnglish.Back", KEY_LEFT = "SteamEnglish.Left";
    private const int MAX_SHOTS = 40;
    private static double next, popupSince;
    private static string lastPopup = "";
    private static int shots;
    private static readonly HashSet<string> seen = new HashSet<string>();

    static SteamEnglishCheck() => EditorApplication.update += Tick;

    private static string Dir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Temp", "english");

    public static string Start() => Begin(SteamRunPrototype.StartAutoPlay3());
    public static string StartSpace() => Begin(SteamRunPrototype.StartAutoPlay7());
    /// <summary>새 세이브로 로비 → 첫 판(안내 글 · 출발 선물)부터.</summary>
    public static string StartMenu() => Begin(SteamRunPrototype.StartMenuFlow1());

    private static string Begin(string started)
    {
        if (started.StartsWith("error")) return started;
        Directory.CreateDirectory(Dir);
        SteamGameView.Landscape();
        SessionState.SetInt(KEY_BACK, SteamText.Language);
        SessionState.SetString(KEY_LEFT, "");
        SteamText.Language = 1;
        SessionState.SetBool(KEY_ON, true);
        shots = 0;
        File.WriteAllText(Path.Combine(Dir, "left.txt"), "도는 중\n");
        return started;
    }

    private static void Tick()
    {
        if (!SessionState.GetBool(KEY_ON, false)) return;
        if (SessionState.GetInt("SteamRun.Phase", 0) == 0)
        {
            SessionState.SetBool(KEY_ON, false);
            SteamText.Language = SessionState.GetInt(KEY_BACK, 0);
            File.WriteAllText(Path.Combine(Dir, "left.txt"), "끝\n" + SessionState.GetString(KEY_LEFT, ""));
            return;
        }
        if (!EditorApplication.isPlaying || EditorApplication.timeSinceStartup < next) return;
        next = EditorApplication.timeSinceStartup + 0.25;
        var sb = new StringBuilder();
        foreach (var t in Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None))
        {
            string s = t.text;
            if (!t.enabled || string.IsNullOrWhiteSpace(s) || t.color.a < 0.05f) continue;
            bool ko = s.Any(c => c >= '가' && c <= '힣');
            bool over = !ko && t.isTextOverflowing && t is TextMeshProUGUI && s.Length > 3;
            if (!ko && !over) continue;
            string where = t.transform.parent != null && t.transform.parent.parent != null ? t.transform.parent.parent.name + "/" + t.transform.parent.name + "/" + t.name : t.name;
            string line = (ko ? "한국어" : "넘침") + "\t" + where + "\t" + s.Replace("\n", "|");
            if (seen.Add(line)) sb.AppendLine(line);
        }
        if (sb.Length > 0) SessionState.SetString(KEY_LEFT, SessionState.GetString(KEY_LEFT, "") + sb);

        // 새 창이 뜨고 0.5초 뒤 한 장. 자동 선택이 빨라 창이 떠 있는 동안은 게임을 느리게 한다.
        var ui = GameObject.Find("EventUI") ?? GameObject.Find("PopupCard (1)");
        string now = ui == null ? "" : ui.name + Object.FindObjectsByType<StageEventObjUI>(FindObjectsSortMode.None).FirstOrDefault()?.name + StageBinder.normalStageSystem?.ActIndex;
        if (now != lastPopup) { lastPopup = now; popupSince = now == "" ? 0 : EditorApplication.timeSinceStartup; }
        if (popupSince > 0 && EditorApplication.timeSinceStartup - popupSince > 0.5 && shots < MAX_SHOTS)
        {
            popupSince = 0;
            ScreenCapture.CaptureScreenshot(Path.Combine(Dir, $"{shots++:00}.png"));
        }
    }
}
