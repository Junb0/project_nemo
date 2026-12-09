using System;
using System.IO;
using System.Linq;
using UniRx;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 스팀판 캠페인 9판(Resources/SteamRuns/steam_run_N.txt)으로 들어가는 개발용 진입. docs/steam/PLAN.md 2-3, 2-6.
/// - "N판 켜기": 켜 두면 노멀 스테이지에 들어갈 때 웨이브 txt · 배경이 그 판으로 바뀐다. 로비에서 그 판의 월드(SteamCampaign.Runs의 enterWorld) 1스테이지를 고른다.
/// - "자동 플레이": fixture 세이브로 로비 → 그 판의 월드 1스테이지 입장 → 자동 전투 · 자동 선택으로 끝까지 돌리고 Temp/steam_runs.txt에 표를 쓴다.
///   셸: tools/editor_cmd.sh "run SteamRunPrototype.StartAutoPlayAll" (또는 StartAutoPlay1 ~ 9)
/// GM 자동 검증은 시작할 때 켜기를 끈다.
/// </summary>
[InitializeOnLoad]
public static class SteamRunPrototype
{
    private const string MENU = "Tools/Dev/스팀 캠페인/";
    private const string LOGIN_SCENE = "Assets/Scenes/LoginScene.unity";
    private const string LOBBY_SCENE = "LobbyScene_Lobby_back_back";
    private const string STAGE_SCENE = "StageTest";
    private const string FIXTURE = "top_devil"; // 1~4월드가 다 열린 세이브
    private const float TIME_SCALE = 4f;
    private const float TIMEOUT = 300f;

    private const string KEY_PHASE = "SteamRun.Phase";
    private const string KEY_DEADLINE = "SteamRun.Deadline";
    private const string KEY_SETTLE = "SteamRun.Settle";
    private const string KEY_QUEUE = "SteamRun.Queue";
    private const string KEY_TABLE = "SteamRun.Table";
    private const string KEY_LOG = "SteamRun.Log";
    private const string KEY_START = "SteamRun.StartTime";
    private const string KEY_SHOTS = "SteamRun.Shots";
    private const int MAX_SHOTS = 8;
    private static int shotWave = -1;
    private static int shotCount;
    private static bool rewardShot;
    private static double rewardSince = -1;
    private static double RewardVisibleFor()
    {
        if (GameObject.Find("PopupCard (1)") == null) { rewardSince = -1; return 0; }
        if (rewardSince < 0) rewardSince = EditorApplication.timeSinceStartup;
        return EditorApplication.timeSinceStartup - rewardSince;
    }

    private enum Phase { Idle, Start, WaitLobby, WaitStage, Playing, WaitExit }

    private static Phase CurrentPhase
    {
        get => (Phase)SessionState.GetInt(KEY_PHASE, 0);
        set => SessionState.SetInt(KEY_PHASE, (int)value);
    }

    private static bool ended;
    private static int lastAct = -1;
    private static double lastActTime;
    private static int errorCount;
    private static string firstError;

    static SteamRunPrototype()
    {
        EditorApplication.update += Tick;
    }

    private static string ReportPath => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Temp", "steam_runs.txt");

    // ── 켜기 ──
    private static void Toggle(int no) => SteamDevRun.Set(SteamDevRun.CurrentRunNo == no ? null : SteamCampaign.FileName(no));
    private static bool Check(int no) { Menu.SetChecked(MENU + no + "판 켜기", SteamDevRun.CurrentRunNo == no); return true; }
    [MenuItem(MENU + "1판 켜기", false, 1)] private static void T1() => Toggle(1);
    [MenuItem(MENU + "1판 켜기", true)] private static bool V1() => Check(1);
    [MenuItem(MENU + "2판 켜기", false, 2)] private static void T2() => Toggle(2);
    [MenuItem(MENU + "2판 켜기", true)] private static bool V2() => Check(2);
    [MenuItem(MENU + "3판 켜기", false, 3)] private static void T3() => Toggle(3);
    [MenuItem(MENU + "3판 켜기", true)] private static bool V3() => Check(3);
    [MenuItem(MENU + "4판 켜기", false, 4)] private static void T4() => Toggle(4);
    [MenuItem(MENU + "4판 켜기", true)] private static bool V4() => Check(4);
    [MenuItem(MENU + "5판 켜기", false, 5)] private static void T5() => Toggle(5);
    [MenuItem(MENU + "5판 켜기", true)] private static bool V5() => Check(5);
    [MenuItem(MENU + "6판 켜기", false, 6)] private static void T6() => Toggle(6);
    [MenuItem(MENU + "6판 켜기", true)] private static bool V6() => Check(6);
    [MenuItem(MENU + "7판 켜기", false, 7)] private static void T7() => Toggle(7);
    [MenuItem(MENU + "7판 켜기", true)] private static bool V7() => Check(7);
    [MenuItem(MENU + "8판 켜기", false, 8)] private static void T8() => Toggle(8);
    [MenuItem(MENU + "8판 켜기", true)] private static bool V8() => Check(8);
    [MenuItem(MENU + "9판 켜기", false, 9)] private static void T9() => Toggle(9);
    [MenuItem(MENU + "9판 켜기", true)] private static bool V9() => Check(9);
    [MenuItem(MENU + "끄기", false, 20)] private static void Off() => SteamDevRun.Set(null);

    // ── 자동 플레이 ──
    [MenuItem(MENU + "자동 플레이: 1~9판 전부 (fixture)", false, 40)]
    private static void AutoAllMenu() => Debug.Log(StartAutoPlayAll());

    public static string StartAutoPlayAll() => StartQueue(Enumerable.Range(1, SteamCampaign.Runs.Length).ToArray());
    public static string StartAutoPlay1() => StartQueue(1);
    public static string StartAutoPlay12() => StartQueue(1, 2);
    public static string StartAutoPlay2() => StartQueue(2);
    public static string StartAutoPlay3() => StartQueue(3);
    public static string StartAutoPlay4() => StartQueue(4);
    public static string StartAutoPlay5() => StartQueue(5);
    public static string StartAutoPlay6() => StartQueue(6);
    public static string StartAutoPlay7() => StartQueue(7);
    public static string StartAutoPlay8() => StartQueue(8);
    public static string StartAutoPlay9() => StartQueue(9);

    /// <summary>판 하나를 자동 플레이하며 전투 · 보스 웨이브 화면을 docs/steam/screens/runN_wW.png로 남긴다(게임 뷰는 1920×1080으로 맞춤).</summary>
    public static string StartScreens(int run)
    {
        SteamGameView.Landscape();
        string r = StartQueue(run);
        SessionState.SetBool(KEY_SHOTS, true);
        return r;
    }
    public static string StartScreens1() => StartScreens(1);
    public static string StartScreens9() => StartScreens(9);

    // 체력바 확인용: 켜진 체력바 수와 첫 번째의 유닛 기준 화면 오프셋.
    private static string HpBarProbe()
    {
        int n = 0, on = 0; string sample = "";
        foreach (var u in UnityEngine.Object.FindObjectsByType<SteamHpBarUpright>(FindObjectsSortMode.None))
        {
            n++;
            var bar = u.transform.GetChild(2);
            if (!bar.gameObject.activeInHierarchy) continue;
            on++;
            if (sample == "") sample = $" 예: 유닛 회전 {u.transform.eulerAngles.z:0} 바 오프셋 {(bar.position - u.transform.position)} 바 회전 {bar.eulerAngles.z:0} 크기 {bar.lossyScale}";
        }
        string canv = "";
        foreach (var c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay && c.gameObject.activeInHierarchy)
            {
                var sa = c.transform.Find("Safe Area") as RectTransform;
                canv += $" | {c.name} rect={((RectTransform)c.transform).rect.size} sf={c.scaleFactor:0.000}{(sa != null ? " safe=" + sa.rect.size + " a=" + sa.anchorMin + sa.anchorMax : "")}";
            }
        return $" (체력바 {on}/{n}{sample}){canv}";
    }

    private static string StartQueue(params int[] runs)
    {
        SessionState.SetBool(KEY_SHOTS, false);
        if (EditorApplication.isPlaying) return "error: 플레이 중";
        if (CurrentPhase != Phase.Idle) return "error: 이미 도는 중";
        SessionState.SetString(KEY_QUEUE, string.Join(",", runs));
        SessionState.SetString(KEY_TABLE, "");
        SessionState.SetString(KEY_LOG, "");
        File.WriteAllText(ReportPath, "결과: 도는 중\n");
        CurrentPhase = Phase.Start;
        return "started (결과는 Temp/steam_runs.txt)";
    }

    private static int CurrentRun
    {
        get
        {
            string q = SessionState.GetString(KEY_QUEUE, "");
            return q.Length == 0 ? 0 : int.Parse(q.Split(',')[0]);
        }
    }

    private static void PopRun()
    {
        var q = SessionState.GetString(KEY_QUEUE, "").Split(',').Skip(1);
        SessionState.SetString(KEY_QUEUE, string.Join(",", q));
    }

    private static void Log(string line) => SessionState.SetString(KEY_LOG, SessionState.GetString(KEY_LOG, "") + line + "\n");

    private static void Row(string result)
    {
        SessionState.SetString(KEY_TABLE, SessionState.GetString(KEY_TABLE, "") + result + "\n");
    }

    private static void SetPhase(Phase phase)
    {
        CurrentPhase = phase;
        SessionState.SetFloat(KEY_DEADLINE, (float)EditorApplication.timeSinceStartup + TIMEOUT);
    }

    private static void Tick()
    {
        Phase phase = CurrentPhase;
        if (phase == Phase.Idle) return;
        try
        {
            if (phase != Phase.Start && EditorApplication.timeSinceStartup > SessionState.GetFloat(KEY_DEADLINE, float.MaxValue))
            {
                if (phase == Phase.Playing && EditorApplication.isPlaying) DumpStuck();
                EndRun($"| {CurrentRun} | 시간 초과 ({phase}) | 웨이브 {lastAct + 1} | - | {errorCount} ({firstError}) | - |");
                return;
            }
            switch (phase)
            {
                case Phase.Start: StartPlay(); break;
                case Phase.WaitLobby: WaitLobby(); break;
                case Phase.WaitStage: WaitStage(); break;
                case Phase.Playing: Playing(); break;
                case Phase.WaitExit: WaitExit(); break;
            }
        }
        catch (Exception e)
        {
            Log($"{CurrentRun}판 오류: {e}");
            EndRun($"| {CurrentRun} | 오류: {e.GetType().Name} {e.Message} | - | - | - |");
        }
    }

    private static void StartPlay()
    {
        if (EditorApplication.isPlaying || EditorApplication.isCompiling) return;
        int no = CurrentRun;
        if (no == 0) { Finish(); return; }
        SteamDevRun.Set(SteamCampaign.FileName(no));
        GoldenMasterFixture.FixturePath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "GoldenMaster", "fixtures", FIXTURE + ".json").Replace('\\', '/');
        Scene active = SceneManager.GetActiveScene();
        if (active.path != LOGIN_SCENE)
        {
            if (active.isDirty) throw new InvalidOperationException("저장 안 된 씬이 있습니다: " + active.path);
            EditorSceneManager.OpenScene(LOGIN_SCENE);
        }
        SessionState.SetFloat(KEY_SETTLE, 0);
        SetPhase(Phase.WaitLobby);
        EditorApplication.EnterPlaymode();
    }

    private static void WaitLobby()
    {
        if (!EditorApplication.isPlaying) return;
        Application.runInBackground = true;
        var quick = UnityEngine.Object.FindFirstObjectByType<QuickWorldButton>();
        if (!SceneManager.GetSceneByName(LOBBY_SCENE).isLoaded || quick == null) return;
        float settle = SessionState.GetFloat(KEY_SETTLE, 0);
        if (settle == 0) { SessionState.SetFloat(KEY_SETTLE, (float)EditorApplication.timeSinceStartup + 1f); return; }
        if (EditorApplication.timeSinceStartup < settle) return;

        var run = SteamCampaign.Get(CurrentRun);
        if (quick.IsHardMode) throw new InvalidOperationException("로비가 하드 모드입니다.");
        quick.SetStage(run.enterWorld, 1);
        quick.OnClick();
        var info = UnityEngine.Object.FindFirstObjectByType<DisplayStageInformation>();
        if (info == null) throw new InvalidOperationException("스테이지 정보 팝업이 열리지 않았습니다.");
        info.OnPlayStage();
        SetPhase(Phase.WaitStage);
    }

    private static void OnLog(string condition, string stackTrace, LogType type)
    {
        if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
        errorCount++;
        if (firstError == null) firstError = condition.Split('\n')[0];
    }

    private static void WaitStage()
    {
        if (!EditorApplication.isPlaying) return;
        if (!SceneManager.GetSceneByName(STAGE_SCENE).isLoaded) return;
        var stage = StageBinder.normalStageSystem;
        if (stage == null || stage.GetActCount() == 0) return;
        var auto = AutoSystem.GetAutoIngameSystem();
        if (auto == null) return;

        ended = false;
        lastAct = -1;
        errorCount = 0;
        firstError = null;
        Application.logMessageReceived -= OnLog;
        Application.logMessageReceived += OnLog;
        stage.OnEndStageSubject.Subscribe(_ => ended = true);
        if (!AutoSystem.IsAuto()) auto.OnOffAuto();
        SessionState.SetFloat(KEY_START, (float)EditorApplication.timeSinceStartup);
        shotWave = -1;
        shotCount = 0;
        rewardShot = false;
        Log($"{CurrentRun}판 입장: {NormalStageSystem.STAGE_KEY}, 웨이브 {stage.GetActCount()}개, 곡선 분모 {StageWaveEnemySpawn.CurveDenominator}, 속성 {string.Join("/", stage.GetTraitList())}");
        SetPhase(Phase.Playing);
    }

    private static void Playing()
    {
        if (!EditorApplication.isPlaying) { EndRun($"| {CurrentRun} | 플레이가 중간에 멈춤 | - | - | - |"); return; }
        Time.timeScale = SessionState.GetBool(KEY_SHOTS, false) ? 1f : TIME_SCALE;
        var stage = StageBinder.normalStageSystem;
        if (stage == null) return;
        if (stage.ActIndex != lastAct)
        {
            lastAct = stage.ActIndex;
            lastActTime = EditorApplication.timeSinceStartup;
            var waves = stage.Waves;
            string type = waves != null && lastAct < waves.Length ? waves[lastAct].GetType().Name : "-";
            Log($"  웨이브 {lastAct + 1} {type} ({EditorApplication.timeSinceStartup - SessionState.GetFloat(KEY_START, 0):F0}s)");
        }
        if (SessionState.GetBool(KEY_SHOTS, false) && !rewardShot && RewardVisibleFor() > 0.8)
        {
            string dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "docs", "steam", "screens");
            Directory.CreateDirectory(dir);
            ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"run{CurrentRun}_reward.png"));
            Log($"  화면: run{CurrentRun}_reward.png");
            rewardShot = true;
        }
        if (SessionState.GetBool(KEY_SHOTS, false) && shotCount < MAX_SHOTS && shotWave != lastAct && EditorApplication.timeSinceStartup - lastActTime > 0.8)
        {
            var w = stage.Waves;
            if (w != null && lastAct >= 0 && lastAct < w.Length && (w[lastAct] is BattleWave || w[lastAct] is BossWave))
            {
                string dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "docs", "steam", "screens");
                Directory.CreateDirectory(dir);
                ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"run{CurrentRun}_w{lastAct + 1}.png"));
                Log($"  화면: run{CurrentRun}_w{lastAct + 1}.png{HpBarProbe()}");
                shotCount++;
            }
            shotWave = lastAct;
        }
        if (!ended)
        {
            // 덱이 전멸하면 부활 창(광고 부활)이 입력을 기다린다. 자동 플레이에서는 포기를 눌러 패배로 끝낸다.
            var revive = UnityEngine.Object.FindFirstObjectByType<StageRevivePopup>();
            if (revive != null && revive.SkipButton != null && revive.SkipButton.gameObject.activeInHierarchy)
            {
                Log($"  덱 전멸 (웨이브 {lastAct + 1}) → 포기");
                revive.SkipButton.onClick.Invoke();
                return;
            }
            // 자동 선택이 누르지 않는 이벤트 버튼(예: 40 사건의 지평선의 "여기까지 한다")이 30초 넘게 떠 있으면 첫 버튼을 누른다.
            if (EditorApplication.timeSinceStartup - lastActTime > 30)
            {
                var eventUi = GameObject.Find("EventUI");
                var button = eventUi == null ? null : eventUi.GetComponentsInChildren<UnityEngine.UI.Button>(false).FirstOrDefault(b => b.interactable);
                if (button != null)
                {
                    Log($"  웨이브 {lastAct + 1}: 자동이 안 누르는 이벤트 버튼 '{button.name}' 누름");
                    button.onClick.Invoke();
                    lastActTime = EditorApplication.timeSinceStartup;
                }
            }
            return;
        }

        bool cleared = stage.ActIndex >= stage.GetActCount();
        float seconds = (float)EditorApplication.timeSinceStartup - SessionState.GetFloat(KEY_START, 0);
        string result = cleared ? "클리어" : $"실패 (웨이브 {stage.ActIndex}/{stage.GetActCount()})";
        string err = errorCount == 0 ? "0" : $"{errorCount} ({firstError})";
        var rec = DatabaseCenter.Get<SteamCampaignDB>().GetRecord(CurrentRun);
        Row($"| {CurrentRun} | {result} | {stage.GetActCount()} | {seconds:F0}초 (×{TIME_SCALE}) | {err} | 기록 {(rec == null ? "없음" : $"시도 {rec.tries} · 클리어 {rec.clears}")} | +{SteamMedals.RunEarned} (보유 {DatabaseCenter.Get<SteamMetaDB>().Medals}) | {string.Join(" ", SteamCampaign.LastRunDeck.Select(id => $"{id}({DatabaseCenter.Get<SteamMetaDB>().GetUnitRuns(id)}판·숙련{SteamMeta.Mastery(id)})"))} |");
        Application.logMessageReceived -= OnLog;
        Time.timeScale = 1f;
        SetPhase(Phase.WaitExit);
        EditorApplication.ExitPlaymode();
    }

    // 멈춘 판: 켜져 있는 팝업 · 선택 창 이름과 화면을 남긴다(Temp/steam_run_N_stuck.png).
    private static void DumpStuck()
    {
        var names = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)
            .SelectMany(c => c.GetComponentsInChildren<Transform>(false))
            .Where(t => t.parent != null && (t.name.StartsWith("Popup") || t.name.Contains("Select") || t.name.Contains("Event") || t.name.Contains("Reward") || t.name.Contains("Revive")))
            .Select(t => t.parent.name + "/" + t.name).Distinct().Take(40);
        Log($"  멈춤 {CurrentRun}판 웨이브 {lastAct + 1}, state={StageBinder.normalStageSystem?.GetType().GetField("state", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(StageBinder.normalStageSystem)}, 켜진 UI: " + string.Join(", ", names));
        ScreenCapture.CaptureScreenshot(Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Temp", $"steam_run_{CurrentRun}_stuck.png"));
    }

    private static void WaitExit()
    {
        if (EditorApplication.isPlaying) return;
        PopRun();
        CurrentPhase = Phase.Start;
    }

    private static void EndRun(string row)
    {
        Row(row);
        Application.logMessageReceived -= OnLog;
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
        SetPhase(Phase.WaitExit);
    }

    private static void Finish()
    {
        CurrentPhase = Phase.Idle;
        GoldenMasterFixture.FixturePath = "";
        SteamDevRun.Set(null);
        string table = "| 판 | 결과 | 웨이브 | 걸린 시간 | 에러 로그 | 세이브 기록 | 훈장 | 나간 덱(판 수 · 숙련) |\n|---|---|---|---|---|---|---|---|\n" + SessionState.GetString(KEY_TABLE, "");
        File.WriteAllText(ReportPath, "결과: 끝\n" + table + "\n" + SessionState.GetString(KEY_LOG, ""));
        Debug.Log("[SteamRun] 끝\n" + table);
    }
}
