#if STEAM_SELFTEST && !UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UniRx;
using UnityEngine;

// 출시형 빌드 자동 점검(docs/steam/PLAN.md 4-6). SteamBuildSettings.BuildReleaseTest로 만든 빌드에만 들어간다.
// NemoReleaseTest.exe -mute -selftest 1 : 새 세이브 → 1판 → 로비 → 설정 변경 → 종료
// NemoReleaseTest.exe -mute -selftest 2 : 다시 켜서 진행 · 설정이 남았는지 보고 다음 판에 들어간 뒤 종료
// 결과는 persistentDataPath/selftest.txt. 1번은 화면 그림도 남긴다.
public class SteamSelfTest : MonoBehaviour
{
    private static string Arg { get { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-selftest"); return i < 0 ? null : a[i + 1]; } }
    private static string Dir => Application.persistentDataPath;
    private static void Log(string s) => File.AppendAllText(Path.Combine(Dir, "selftest.txt"), s + "\n");
    private static void Shot(string name) => ScreenCapture.CaptureScreenshot(Path.Combine(Dir, "selftest_" + name + ".png"));
    private static double SinceLaunch => (DateTime.Now - System.Diagnostics.Process.GetCurrentProcess().StartTime).TotalSeconds;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (Arg == null) return;
        Application.runInBackground = true;
        Log($"--- {Arg}회차, 첫 화면까지 {SinceLaunch:0.0}초, 개발 빌드 {Debug.isDebugBuild}, {Screen.width}x{Screen.height} {Screen.fullScreenMode}");
        Application.logMessageReceived += (m, st, t) => { if (t == LogType.Exception || t == LogType.Error) Log($"  [{t}] {m.Split((char)10)[0]}"); };
        DontDestroyOnLoad(new GameObject("SteamSelfTest", typeof(SteamSelfTest)));
    }

    private IEnumerator Start()
    {
        StartCoroutine(Limit());
        StartCoroutine(SkipGuides());
        while (SteamLobby.Instance == null || !SteamLobby.Instance.IsReady) yield return null;
        Log($"로비까지 {SinceLaunch:0.0}초");
        yield return new WaitForSecondsRealtime(2);
        Shot(Arg + "_lobby");
        yield return new WaitForSecondsRealtime(1);
        var db = DatabaseCenter.Get<SteamCampaignDB>();
        Log($"판 1 깸 {db.IsCleared(1)}, 판 2 열림 {db.IsOpen(2)}, 훈장 {DatabaseCenter.Get<SteamMetaDB>().Medals}, 언어 {SteamText.Languages[SteamText.Language]}, 전체 음량 {SteamSettings.Master}, 기본 배속 {SteamSettings.DefaultSpeed}, 흔들림 {SteamSettings.Shake}, 실제 소리 {AudioListener.volume}");
        if (Arg == "2")
        {
            yield return Play(2, false);
            Log("이어하기: 2판에 들어감, 배속 " + StageTimeManager.speed);
        }
        else
        {
            for (int i = 1; i <= 5 && !db.IsCleared(1); i++)
            {
                yield return Play(1, true);
                Log($"1판 {i}번째: {(db.IsCleared(1) ? "클리어" : "실패")}, 훈장 {DatabaseCenter.Get<SteamMetaDB>().Medals}");
            }
            Shot("1_lobby_after");
            yield return new WaitForSecondsRealtime(1);
            SteamSettings.Open();
            SteamText.Language = 1;
            SteamSettings.Master = 0.35f;
            SteamSettings.DefaultSpeed = 2f;
            SteamSettings.Shake = false;
            yield return new WaitForSecondsRealtime(1);
            Shot("1_settings");
            yield return new WaitForSecondsRealtime(1);
            SteamSettings.Close();
            Log("설정 바꿈: en, 0.35, 2, 흔들림 끔");
        }
        yield return new WaitForSecondsRealtime(1);
        Log("종료");
        Application.Quit();
    }

    private IEnumerator Play(int no, bool toEnd)
    {
        SteamLobby.Instance.ShowDeck(no);
        yield return new WaitForSecondsRealtime(1);
        SteamLobby.Instance.Enter();
        while (StageBinder.normalStageSystem == null || AutoSystem.GetAutoIngameSystem() == null) yield return null;
        bool ended = false;
        StageBinder.normalStageSystem.OnEndStageSubject.Subscribe(_ => ended = true);
        yield return new WaitForSecondsRealtime(4);
        Shot(Arg + "_stage");
        if (!toEnd) yield break;
        while (!ended)
        {
            if (!AutoSystem.IsAuto() && SteamTutorial.Showing == null) AutoSystem.GetAutoIngameSystem().OnOffAuto();
            var revive = FindFirstObjectByType<StageRevivePopup>();
            if (revive != null && revive.ReviveButton.gameObject.activeInHierarchy) revive.ReviveButton.onClick.Invoke();
            yield return new WaitForSecondsRealtime(0.5f);
        }
        StageResultPanel panel = null;
        while (panel == null) { panel = FindFirstObjectByType<StageResultPanel>(); yield return new WaitForSecondsRealtime(1); }
        Shot("1_result");
        yield return new WaitForSecondsRealtime(2);
        panel.OnLobby();
        while (SteamLobby.Instance == null || !SteamLobby.Instance.IsReady || !SteamLobby.Instance.IsShown) yield return null;
        yield return new WaitForSecondsRealtime(2);
    }

    private IEnumerator SkipGuides()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(0.5f);
            if (SteamTutorial.Showing != null) FindFirstObjectByType<TutorialMessage>()?.OnClickNextButton();
        }
    }

    private IEnumerator Limit()
    {
        yield return new WaitForSecondsRealtime(1500);
        Log("시간 초과");
        Application.Quit(3);
    }
}
#endif
