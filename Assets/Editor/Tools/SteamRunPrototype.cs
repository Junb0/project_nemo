using System;
using System.IO;
using UniRx;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 스팀판 2-3: 1판 프로토타입(Resources/SteamRuns/steam_run_1.txt, 12웨이브)으로 들어가는 개발용 진입.
/// - "켜기/끄기": 켜 두면 노멀 스테이지에 들어갈 때 웨이브 txt가 이 판으로 바뀐다(손으로 플레이할 때).
/// - "자동 플레이": fixture(mid_2-3) 세이브로 로비 → 1-1 입장 → 자동 전투 · 자동 선택으로 끝까지 돌리고 Temp/steam_run_1.txt에 결과를 쓴다.
///   셸: tools/editor_cmd.sh "run SteamRunPrototype.StartAutoPlay" → 끝나면 Temp/steam_run_1.txt 첫 줄.
/// GM 자동 검증은 시작할 때 이 켜기를 끈다.
/// </summary>
[InitializeOnLoad]
public static class SteamRunPrototype
{
    private const string RUN = "steam_run_1";
    private const string MENU_TOGGLE = "Tools/Dev/1판 프로토타입 켜기 (12웨이브)";
    private const string LOGIN_SCENE = "Assets/Scenes/LoginScene.unity";
    private const string LOBBY_SCENE = "LobbyScene_Lobby_back_back";
    private const string STAGE_SCENE = "StageTest";
    private const string FIXTURE = "mid_2-3";
    private const float TIME_SCALE = 4f;
    private const float TIMEOUT = 1200f;

    private const string KEY_PHASE = "SteamRun.Phase";
    private const string KEY_DEADLINE = "SteamRun.Deadline";
    private const string KEY_SETTLE = "SteamRun.Settle";
    private const string KEY_LOG = "SteamRun.Log";
    private const string KEY_RESULT = "SteamRun.Result";

    private enum Phase { Idle, Start, WaitLobby, WaitStage, Playing, WaitExit }

    private static Phase CurrentPhase
    {
        get => (Phase)SessionState.GetInt(KEY_PHASE, 0);
        set => SessionState.SetInt(KEY_PHASE, (int)value);
    }

    private static bool ended;
    private static int lastAct = -1;

    static SteamRunPrototype()
    {
        EditorApplication.update += Tick;
    }

    private static string ReportPath => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Temp", RUN + ".txt");

    [MenuItem(MENU_TOGGLE)]
    private static void Toggle() => SteamDevRun.Set(SteamDevRun.Current == RUN ? null : RUN);

    [MenuItem(MENU_TOGGLE, true)]
    private static bool ToggleValidate()
    {
        Menu.SetChecked(MENU_TOGGLE, SteamDevRun.Current == RUN);
        return true;
    }

    [MenuItem("Tools/Dev/1판 프로토타입 자동 플레이 (fixture)")]
    private static void AutoPlayMenu() => Debug.Log(StartAutoPlay());

    public static string StartAutoPlay()
    {
        if (EditorApplication.isPlaying) return "error: 플레이 중";
        if (CurrentPhase != Phase.Idle) return "error: 이미 도는 중";
        SessionState.SetString(KEY_LOG, "");
        SessionState.SetString(KEY_RESULT, "");
        File.WriteAllText(ReportPath, "결과: 도는 중\n");
        CurrentPhase = Phase.Start;
        return "started (결과는 Temp/" + RUN + ".txt)";
    }

    private static void Log(string line)
    {
        SessionState.SetString(KEY_LOG, SessionState.GetString(KEY_LOG, "") + line + "\n");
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
                Finish("결과: 시간 초과 (" + phase + ")");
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
            Finish("결과: 오류\n" + e);
        }
    }

    private static void StartPlay()
    {
        if (EditorApplication.isPlaying || EditorApplication.isCompiling) return;
        SteamDevRun.Set(RUN);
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

        if (quick.IsHardMode) throw new InvalidOperationException("로비가 하드 모드입니다.");
        quick.SetStage(1, 1);
        quick.OnClick();
        var info = UnityEngine.Object.FindFirstObjectByType<DisplayStageInformation>();
        if (info == null) throw new InvalidOperationException("스테이지 정보 팝업이 열리지 않았습니다.");
        info.OnPlayStage();
        SetPhase(Phase.WaitStage);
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
        stage.OnEndStageSubject.Subscribe(_ => ended = true);
        if (!AutoSystem.IsAuto()) auto.OnOffAuto();
        Log($"입장: {NormalStageSystem.STAGE_KEY}, 웨이브 {stage.GetActCount()}개, 곡선 분모 {StageWaveEnemySpawn.CurveDenominator}");
        SetPhase(Phase.Playing);
    }

    private static void Playing()
    {
        if (!EditorApplication.isPlaying) { Finish("결과: 플레이가 중간에 멈춤"); return; }
        Time.timeScale = TIME_SCALE;
        var stage = StageBinder.normalStageSystem;
        if (stage == null) return;
        if (stage.ActIndex != lastAct)
        {
            lastAct = stage.ActIndex;
            var waves = StageBinder.normalStageSystem.Waves;
            string type = waves != null && lastAct < waves.Length ? waves[lastAct].GetType().Name : "-";
            Log($"웨이브 {lastAct + 1} {type} 시작 ({EditorApplication.timeSinceStartup:F0}s)");
        }
        if (!ended) return;

        bool cleared = stage.ActIndex >= stage.GetActCount();
        int artifacts = 0;
        for (int i = 0; i < 5; i++) { try { artifacts += NemoStageStatGetter.GetArtifactList(i).Count; } catch { } }
        Log($"끝: 유물 {artifacts}개 (덱 전체)");
        SessionState.SetString(KEY_RESULT, cleared ? $"결과: 클리어 ({stage.GetActCount()}웨이브)" : $"결과: 실패 (웨이브 {stage.ActIndex}/{stage.GetActCount()})");
        Time.timeScale = 1f;
        SetPhase(Phase.WaitExit);
        EditorApplication.ExitPlaymode();
    }

    private static void WaitExit()
    {
        if (EditorApplication.isPlaying) return;
        Finish(SessionState.GetString(KEY_RESULT, "결과: ?"));
    }

    private static void Finish(string result)
    {
        CurrentPhase = Phase.Idle;
        GoldenMasterFixture.FixturePath = "";
        SteamDevRun.Set(null);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
        File.WriteAllText(ReportPath, result + "\n" + SessionState.GetString(KEY_LOG, ""));
        Debug.Log("[SteamRun] " + result);
    }
}
