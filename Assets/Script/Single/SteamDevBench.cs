#if DEVELOPMENT_BUILD && !UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UniRx;
using UnityEngine;

// 개발 빌드 확인용: `-steambench`로 켜면 새 세이브로 로비 → 1판 자동 플레이를 하며 웨이브마다 배속을 바꿔 실제 속도를 재고 꺼진다.
// 결과는 persistentDataPath/steam_bench.txt. 만드는 곳은 Tools/Steam/확인용 개발 빌드(SteamBuildSettings.BuildBench).
public class SteamDevBench : MonoBehaviour
{
    private static string Path_ => Path.Combine(Application.persistentDataPath, "steam_bench.txt");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (!Environment.GetCommandLineArgs().Contains("-steambench")) return;
        Application.runInBackground = true;
        File.WriteAllText(Path_, $"시작 {SystemInfo.processorType} / {SystemInfo.graphicsDeviceName} / {Screen.width}x{Screen.height} {Screen.fullScreenMode}\n");
        DontDestroyOnLoad(new GameObject("SteamDevBench", typeof(SteamDevBench)));
    }

    // 확인용 실행은 소리 없이
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Mute() { if (Environment.GetCommandLineArgs().Contains("-steambench")) AudioListener.volume = 0; }
    private void LateUpdate() => AudioListener.volume = 0;

    private static void Log(string s) => File.AppendAllText(Path_, s + "\n");

    private IEnumerator Start()
    {
        while (SteamLobby.Instance == null || !SteamLobby.Instance.IsReady) yield return null;
        yield return new WaitForSecondsRealtime(2);
        SteamLobby.Instance.ShowDeck(1);
        SteamLobby.Instance.Enter();
        while (StageBinder.normalStageSystem == null || AutoSystem.GetAutoIngameSystem() == null) yield return null;
        var stage = StageBinder.normalStageSystem;
        bool ended = false;
        stage.OnEndStageSubject.Subscribe(_ => ended = true);
        yield return new WaitForSecondsRealtime(1);
        if (!AutoSystem.IsAuto()) AutoSystem.GetAutoIngameSystem().OnOffAuto();
        var keys = FindFirstObjectByType<SteamHotkeys>();
        int speed = 0;
        float limit = Time.realtimeSinceStartup + 600;
        while (!ended && Time.realtimeSinceStartup < limit)
        {
            keys.Speed(speed);
            yield return null;
            int act = stage.ActIndex;
            // Stopwatch: captureDeltaTime이 걸려 있으면 Unity 시간이 실제 시간과 다를 수 있다
            var sw = System.Diagnostics.Stopwatch.StartNew();
            float game = Time.time; int frames = Time.frameCount; double worst = 0, last = 0;
            while (!ended && sw.Elapsed.TotalSeconds < 5)
            {
                yield return null;
                double now = sw.Elapsed.TotalSeconds;
                worst = Math.Max(worst, now - last); last = now;
            }
            double real = sw.Elapsed.TotalSeconds;
            int n = Time.frameCount - frames;
            Log($"웨이브 {act + 1} 목표 x{SteamSettings.Speeds[speed]}: 실제 x{(Time.time - game) / real:0.00}, {n / real:0}프레임/초, 프레임당 게임 {(Time.time - game) / n * 1000:0.00}ms, 가장 긴 프레임 {worst * 1000:0}ms, vSync {QualitySettings.vSyncCount}, target {Application.targetFrameRate}");
            speed = (speed + 1) % 3;
        }
        Log(ended ? $"끝: 웨이브 {stage.ActIndex}" : "시간 초과");
        Application.Quit();
    }
}
#endif
