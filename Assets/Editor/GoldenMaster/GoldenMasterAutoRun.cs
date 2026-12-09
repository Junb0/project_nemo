using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 세 fixture로 Golden Master 검증을 자동으로 돌린다.
/// fixture마다 LoginScene부터 플레이 → 로비에서 메뉴 2 덤프와 세이브 왕복 검사 → 노멀 1-1 새로 시작 → 메뉴 4 덤프와 결과 처리 덤프(메뉴 8) → 플레이 종료.
/// 끝나면 baseline과 비교한 보고서를 GoldenMaster/dumps/autorun_*.txt로 남기고 fixture를 해제한다.
/// 플레이 진입 시 도메인 리로드가 일어나므로 진행 상태는 SessionState에 둔다.
/// </summary>
[InitializeOnLoad]
public static class GoldenMasterAutoRun
{
    private static readonly string[] FixtureNames = { "top_devil", "mid_2-3", "beginner_1-5" };

    private const string LOGIN_SCENE = "Assets/Scenes/LoginScene.unity";
    private const string LOBBY_SCENE = "LobbyScene_Lobby_back_back";
    private const string STAGE_SCENE = "StageTest";
    private const float PHASE_TIMEOUT = 240f;
    private const float LOBBY_SETTLE = 1f;

    private const string KEY_PHASE = "GoldenMaster.Auto.Phase";
    private const string KEY_INDEX = "GoldenMaster.Auto.Index";
    private const string KEY_DEADLINE = "GoldenMaster.Auto.Deadline";
    private const string KEY_SETTLE = "GoldenMaster.Auto.Settle";
    private const string KEY_LOG = "GoldenMaster.Auto.Log";
    private const string KEY_STAT_DUMP = "GoldenMaster.Auto.StatDump";
    private const string KEY_BATTLE_DUMP = "GoldenMaster.Auto.BattleDump";
    private const string KEY_ROUND_TRIP = "GoldenMaster.Auto.RoundTrip";
    private const string KEY_RESULT_DUMP = "GoldenMaster.Auto.ResultDump";
    private const string KEY_PREV_DECK = "GoldenMaster.Auto.PrevDeck";
    private const string KEY_STEAM = "GoldenMaster.Auto.Steam";

    // 스팀 모드 검증이면 baseline_steam/과 비교하고, 기준값 파일이 없으면 이번 덤프를 기준값으로 놓는다(docs/steam/PLAN.md 2-9).
    private static bool SteamRun => SessionState.GetBool(KEY_STEAM, false);

    private enum Phase { Idle, StartFixture, WaitLobby, WaitStage, WaitExit }

    private static string FixturesDirectory =>
        Path.Combine(Directory.GetParent(Application.dataPath).FullName, "GoldenMaster", "fixtures");

    private static string BaselineDirectory =>
        Path.Combine(Directory.GetParent(Application.dataPath).FullName, "GoldenMaster", SteamRun ? "baseline_steam" : "baseline");

    private static Phase CurrentPhase
    {
        get => (Phase)SessionState.GetInt(KEY_PHASE, 0);
        set => SessionState.SetInt(KEY_PHASE, (int)value);
    }

    static GoldenMasterAutoRun()
    {
        EditorApplication.update += Tick;
    }

    [MenuItem("Tools/Golden Master/5. 전체 자동 검증 (세 fixture)")]
    private static void Run() => Start(false);

    [MenuItem("Tools/Golden Master/6. 스팀 모드 자동 검증 (세 fixture)")]
    private static void RunSteam() => Start(true);

    [MenuItem("Tools/Golden Master/6. 스팀 모드 자동 검증 (세 fixture)", true)]
    private static bool RunSteamValidate() => CurrentPhase == Phase.Idle;

    private static void Start(bool steam)
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Golden Master", "플레이를 멈춘 뒤 실행해 주세요.", "확인");
            return;
        }
        SessionState.SetInt(KEY_INDEX, 0);
        SessionState.SetString(KEY_LOG, "");
        SessionState.SetBool(KEY_STEAM, steam);
        SessionState.SetBool(SteamMode.EDITOR_OFF_KEY, !steam);
        SteamDevRun.Set(null); // 개발용 판(Tools > Dev > 1판 프로토타입)이 켜져 있으면 1-1 덤프가 바뀐다
        // 전투 덤프는 '현재 스테이지 덱'(PlayerPrefs)으로 들어간다. 기준값은 Stage_2로 떴으니 검증 동안 고정하고 끝나면 되돌린다.
        SessionState.SetInt(KEY_PREV_DECK, PlayerPrefs.GetInt(UserDeckDB.CURRENT_STAGE_DECK_TYPE_KEY, (int)UserDeckDB.DeckType.Stage_1));
        PlayerPrefs.SetInt(UserDeckDB.CURRENT_STAGE_DECK_TYPE_KEY, (int)UserDeckDB.DeckType.Stage_2);
        CurrentPhase = Phase.StartFixture;
        Debug.Log("[GoldenMaster] 전체 자동 검증 시작");
    }

    [MenuItem("Tools/Golden Master/5. 전체 자동 검증 (세 fixture)", true)]
    private static bool RunValidate() => CurrentPhase == Phase.Idle;

    [MenuItem("Tools/Golden Master/자동 검증 중단")]
    private static void Cancel() => Abort("사용자가 중단했습니다.");

    [MenuItem("Tools/Golden Master/자동 검증 중단", true)]
    private static bool CancelValidate() => CurrentPhase != Phase.Idle;

    private static void Tick()
    {
        Phase phase = CurrentPhase;
        if (phase == Phase.Idle) return;

        try
        {
            if (phase != Phase.StartFixture && EditorApplication.timeSinceStartup > SessionState.GetFloat(KEY_DEADLINE, float.MaxValue))
            {
                Abort($"{phase} 단계에서 시간 초과");
                return;
            }

            switch (phase)
            {
                case Phase.StartFixture: StartFixture(); break;
                case Phase.WaitLobby: WaitLobby(); break;
                case Phase.WaitStage: WaitStage(); break;
                case Phase.WaitExit: WaitExit(); break;
            }
        }
        catch (Exception e)
        {
            Abort(e.ToString());
        }
    }

    private static void StartFixture()
    {
        if (EditorApplication.isPlaying || EditorApplication.isCompiling) return;

        string fixture = FixtureNames[SessionState.GetInt(KEY_INDEX, 0)];
        GoldenMasterFixture.FixturePath = Path.Combine(FixturesDirectory, fixture + ".json").Replace('\\', '/');

        Scene active = SceneManager.GetActiveScene();
        if (active.path != LOGIN_SCENE)
        {
            if (active.isDirty) throw new InvalidOperationException($"저장 안 된 씬이 있습니다: {active.path}");
            EditorSceneManager.OpenScene(LOGIN_SCENE);
        }

        SessionState.SetString(KEY_STAT_DUMP, "");
        SessionState.SetString(KEY_BATTLE_DUMP, "");
        SessionState.SetString(KEY_RESULT_DUMP, "");
        SessionState.SetFloat(KEY_SETTLE, 0);
        SetPhase(Phase.WaitLobby);
        EditorApplication.EnterPlaymode();
    }

    private static void WaitLobby()
    {
        if (!EditorApplication.isPlaying) return;
        // 창에 포커스가 없어도 플레이가 진행되도록 (플레이를 멈추면 원래 값으로 돌아온다)
        Application.runInBackground = true;

        var quickWorldButton = UnityEngine.Object.FindFirstObjectByType<QuickWorldButton>();
        if (!SceneManager.GetSceneByName(LOBBY_SCENE).isLoaded || quickWorldButton == null) return;

        float settle = SessionState.GetFloat(KEY_SETTLE, 0);
        if (settle == 0)
        {
            SessionState.SetFloat(KEY_SETTLE, (float)EditorApplication.timeSinceStartup + LOBBY_SETTLE);
            return;
        }
        if (EditorApplication.timeSinceStartup < settle) return;

        SessionState.SetString(KEY_STAT_DUMP, GoldenMasterMenu.WriteNemoStatDump());
        string roundTripPath = GoldenMasterSaveRoundTrip.WriteReport(out int diffKeys, out int okKeys);
        GoldenMasterSaveRoundTrip.UpdateTypeMap();
        SessionState.SetString(KEY_ROUND_TRIP, $"세이브 왕복: 키 {okKeys + diffKeys}개, 차이 {diffKeys}개 ({Path.GetFileName(roundTripPath)})");

        if (quickWorldButton.IsHardMode) throw new InvalidOperationException("로비가 하드 모드라 노멀 1-1로 들어갈 수 없습니다.");
        quickWorldButton.SetStage(1, 1);
        quickWorldButton.OnClick();
        var stageInformation = UnityEngine.Object.FindFirstObjectByType<DisplayStageInformation>();
        if (stageInformation == null) throw new InvalidOperationException("스테이지 정보 팝업이 열리지 않았습니다.");
        stageInformation.OnPlayStage();
        if (NormalStageSystem.STAGE_KEY != "1-1") throw new InvalidOperationException($"1-1이 아니라 {NormalStageSystem.STAGE_KEY}로 들어갔습니다.");

        SetPhase(Phase.WaitStage);
    }

    private static void WaitStage()
    {
        if (!EditorApplication.isPlaying) return;
        if (!SceneManager.GetSceneByName(STAGE_SCENE).isLoaded) return;
        NamoDeckCreate deckCreate = GoldenMasterBattleDump.FindDeckCreate();
        if (deckCreate == null || deckCreate.DeckNamoList == null || deckCreate.DeckNamoList.Count == 0) return;

        SessionState.SetString(KEY_BATTLE_DUMP, GoldenMasterBattleDump.WriteBattleDump());
        SessionState.SetString(KEY_RESULT_DUMP, GoldenMasterResultDump.WriteResultDump());
        SetPhase(Phase.WaitExit);
        EditorApplication.ExitPlaymode();
    }

    private static void WaitExit()
    {
        if (EditorApplication.isPlaying) return;

        int index = SessionState.GetInt(KEY_INDEX, 0);
        string fixture = FixtureNames[index];
        AppendLog(CompareWithBaseline(fixture + ".json", SessionState.GetString(KEY_STAT_DUMP, ""), "메뉴 2"));
        AppendLog(CompareWithBaseline("battle_" + fixture + ".json", SessionState.GetString(KEY_BATTLE_DUMP, ""), "메뉴 4"));
        AppendLog(fixture + " " + SessionState.GetString(KEY_ROUND_TRIP, "세이브 왕복: 실행 안 됨, 차이 ?개"));
        AppendLog(CompareWithBaseline("result_" + fixture + ".json", SessionState.GetString(KEY_RESULT_DUMP, ""), "결과 처리"));

        if (index + 1 < FixtureNames.Length)
        {
            SessionState.SetInt(KEY_INDEX, index + 1);
            CurrentPhase = Phase.StartFixture;
            return;
        }
        Finish();
    }

    private static string CompareWithBaseline(string baselineName, string dumpPath, string label)
    {
        string baseline = Path.Combine(BaselineDirectory, baselineName);
        if (!File.Exists(baseline) && SteamRun && File.Exists(dumpPath))
        {
            Directory.CreateDirectory(BaselineDirectory);
            File.Copy(dumpPath, baseline);
            return $"{Path.GetFileNameWithoutExtension(baselineName)} {label}: 스팀 기준값 새로 뜸, 차이 0개 ({Path.GetFileName(dumpPath)})";
        }
        if (!File.Exists(baseline)) return $"{Path.GetFileNameWithoutExtension(baselineName)} {label}: 기준값 없음, 차이 ?개 ({Path.GetFileName(dumpPath)})";
        int diffCount = GoldenMasterMenu.CompareFiles(baseline, dumpPath, out int valueCount, out string report);
        string line = $"{Path.GetFileNameWithoutExtension(baselineName)} {label}: 값 {valueCount}개, 차이 {diffCount}개 ({Path.GetFileName(dumpPath)})";
        return diffCount == 0 ? line : line + "\n" + report;
    }

    private static void RestoreDeck()
    {
        PlayerPrefs.SetInt(UserDeckDB.CURRENT_STAGE_DECK_TYPE_KEY, SessionState.GetInt(KEY_PREV_DECK, (int)UserDeckDB.DeckType.Stage_2));
    }

    private static void Finish()
    {
        GoldenMasterFixture.FixturePath = "";
        RestoreDeck();
        CurrentPhase = Phase.Idle;
        SessionState.EraseBool(SteamMode.EDITOR_OFF_KEY);

        string log = SessionState.GetString(KEY_LOG, "");
        bool clean = log.Split('\n').Where(l => l.Contains("차이 ")).All(l => l.Contains("차이 0개"));
        string reportPath = WriteReport((clean ? "결과: 모두 차이 0" : "결과: 차이 있음") + (SteamRun ? " (스팀 모드, baseline_steam)" : "") + "\n" + log);
        if (clean) Debug.Log($"[GoldenMaster] 자동 검증 완료, 모두 차이 0. 보고서: {reportPath}\n{log}");
        else Debug.LogError($"[GoldenMaster] 자동 검증 완료, 차이 있음. 보고서: {reportPath}\n{log}");
    }

    private static void Abort(string reason)
    {
        CurrentPhase = Phase.Idle;
        GoldenMasterFixture.FixturePath = "";
        RestoreDeck();
        SessionState.EraseBool(SteamMode.EDITOR_OFF_KEY);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();

        string reportPath = WriteReport("결과: 중단\n사유: " + reason + "\n" + SessionState.GetString(KEY_LOG, ""));
        Debug.LogError($"[GoldenMaster] 자동 검증 중단: {reason}\n보고서: {reportPath}");
    }

    private static void SetPhase(Phase phase)
    {
        CurrentPhase = phase;
        SessionState.SetFloat(KEY_DEADLINE, (float)EditorApplication.timeSinceStartup + PHASE_TIMEOUT);
    }

    private static void AppendLog(string text)
    {
        SessionState.SetString(KEY_LOG, SessionState.GetString(KEY_LOG, "") + text + "\n");
    }

    private static string WriteReport(string text)
    {
        Directory.CreateDirectory(GoldenMasterMenu.OutputDirectory);
        string path = Path.Combine(GoldenMasterMenu.OutputDirectory, $"autorun_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
        File.WriteAllText(path, text, new UTF8Encoding(false));
        return path;
    }
}
