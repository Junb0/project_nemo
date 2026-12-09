using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 차원 콜로세움 테스트.
/// - 테스트 입장: fixture로 플레이해서 로비에 들어간 뒤 실행(길드레이드 버튼과 같은 입장 방식).
/// - 자동 측정: 세 fixture(top_devil, mid_2-3, beginner_1-5)로 한 판씩 돌려 BalanceTest/results/colosseum.txt에
///   점수·격파 수·바퀴·생존 아군 수를 남긴다. 콜로세움은 결과 화면만 띄우고 진행·랭킹 저장을 하지 않는다.
/// </summary>
[InitializeOnLoad]
public static class ColosseumTestMenu
{
    private static readonly string[] Fixtures = { "top_devil", "mid_2-3", "beginner_1-5" };
    private const string KEY_PHASE = "Colosseum.Auto.Phase";
    private const string KEY_INDEX = "Colosseum.Auto.Index";
    private const string KEY_SETTLE = "Colosseum.Auto.Settle";
    private const string KEY_END = "Colosseum.Auto.End";
    private enum Phase { Idle, Start, WaitLobby, WaitFinish, WaitExit }

    private static bool subscribed;

    static ColosseumTestMenu()
    {
        EditorApplication.update += Tick;
    }

    private static Phase Current
    {
        get => (Phase)SessionState.GetInt(KEY_PHASE, 0);
        set => SessionState.SetInt(KEY_PHASE, (int)value);
    }

    private static string ResultPath => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "BalanceTest", "results", "colosseum.txt");

    [MenuItem("Tools/Colosseum/테스트 입장 (플레이 중 로비에서)")]
    public static void Enter()
    {
        if (!Application.isPlaying)
        {
            Debug.LogError("[Colosseum] 플레이 중 로비에서 실행해 주세요.");
            return;
        }
        var loading = Object.FindFirstObjectByType<SceneLoadingSystem>();
        if (loading == null)
        {
            Debug.LogError("[Colosseum] SceneLoadingSystem을 찾지 못했습니다. 로비에서 실행해 주세요.");
            return;
        }
        ColosseumMainPopup.StartStage(loading);
        Debug.Log("[Colosseum] 테스트 입장");
    }

    [MenuItem("Tools/Colosseum/자동 측정 (중간 세이브만)")]
    public static void RunMid() { RunAutoFrom(1, 2); }

    [MenuItem("Tools/Colosseum/자동 측정 (세 fixture)")]
    public static void RunAuto() { RunAutoFrom(0, Fixtures.Length); }

    private static void RunAutoFrom(int first, int end)
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[Colosseum] 플레이를 멈춘 뒤 실행해 주세요.");
            return;
        }
        Directory.CreateDirectory(Path.GetDirectoryName(ResultPath));
        File.AppendAllText(ResultPath, $"--- {System.DateTime.Now:yyyy-MM-dd HH:mm} 제한 {ColosseumConfig.TIME_LIMIT}초, 체력 {ColosseumConfig.BASE_HP}×{ColosseumConfig.HP_GROWTH}, 공격 {ColosseumConfig.BASE_ATTACK}×{ColosseumConfig.ATTACK_GROWTH}\n");
        SessionState.SetInt(KEY_INDEX, first);
        SessionState.SetInt(KEY_END, end);
        Current = Phase.Start;
    }

    [MenuItem("Tools/Colosseum/자동 측정 중단")]
    public static void Cancel()
    {
        Current = Phase.Idle;
        GoldenMasterFixture.FixturePath = "";
    }

    private static void Tick()
    {
        switch (Current)
        {
            case Phase.Start:
                if (EditorApplication.isPlaying || EditorApplication.isCompiling) return;
                GoldenMasterFixture.FixturePath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "GoldenMaster", "fixtures", Fixtures[SessionState.GetInt(KEY_INDEX, 0)] + ".json").Replace('\\', '/');
                if (SceneManager.GetActiveScene().path != "Assets/Scenes/LoginScene.unity") EditorSceneManager.OpenScene("Assets/Scenes/LoginScene.unity");
                SessionState.SetFloat(KEY_SETTLE, 0);
                subscribed = false;
                Current = Phase.WaitLobby;
                EditorApplication.EnterPlaymode();
                break;

            case Phase.WaitLobby:
                if (!EditorApplication.isPlaying) return;
                Application.runInBackground = true;
                if (!SceneManager.GetSceneByName("LobbyScene_Lobby_back_back").isLoaded || Object.FindFirstObjectByType<SceneLoadingSystem>() == null) return;
                float settle = SessionState.GetFloat(KEY_SETTLE, 0);
                if (settle == 0) { SessionState.SetFloat(KEY_SETTLE, (float)EditorApplication.timeSinceStartup + 2f); return; }
                if (EditorApplication.timeSinceStartup < settle) return;
                if (!subscribed)
                {
                    StageColosseumScoreSystem.OnFinished += Record;
                    subscribed = true;
                }
                Enter();
                Current = Phase.WaitFinish;
                break;

            case Phase.WaitFinish:
                if (!EditorApplication.isPlaying) { Current = Phase.Idle; return; }
                Application.runInBackground = true;
                break;

            case Phase.WaitExit:
                if (EditorApplication.isPlaying) return;
                int next = SessionState.GetInt(KEY_INDEX, 0) + 1;
                if (next < SessionState.GetInt(KEY_END, Fixtures.Length))
                {
                    SessionState.SetInt(KEY_INDEX, next);
                    Current = Phase.Start;
                }
                else
                {
                    Current = Phase.Idle;
                    GoldenMasterFixture.FixturePath = "";
                    File.AppendAllText(ResultPath, "완료\n");
                    Debug.Log("[Colosseum] 자동 측정 완료: " + ResultPath);
                }
                break;
        }
    }

    private static void Record(int score, int kills, int lap, int alive)
    {
        StageColosseumScoreSystem.OnFinished -= Record;
        var system = Object.FindFirstObjectByType<StageColosseumScoreSystem>(FindObjectsInactive.Include);
        string killLog = system != null ? system.KillLog : "";
        string fixture = Fixtures[SessionState.GetInt(KEY_INDEX, 0)];
        File.AppendAllText(ResultPath, $"{fixture}: 점수 {score}, 격파 {kills}, 바퀴 {lap}, 생존 {alive}/{StageBinder.namoDeckCreate.DeckNamoList.Count}, 종료 {StageColosseumScoreSystem.LastEndReason}\n    {killLog}\n");
        Current = Phase.WaitExit;
        EditorApplication.ExitPlaymode();
    }
}
