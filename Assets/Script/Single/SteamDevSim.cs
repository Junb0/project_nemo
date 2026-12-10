#if DEVELOPMENT_BUILD && !UNITY_EDITOR
using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

// 개발 빌드 난이도 측정(docs/steam/PLAN.md 3-1, BalanceTest/steam/sim.py가 여러 개를 동시에 띄운다). 판 하나를 자동 플레이하고 꺼진다.
// NemoBench.exe -batchmode -nographics -steamsim -simrun 3 -simsave <세이브 json> -simdeck 1001,1002,1003 -simhp 50 -simatk 5 -simout <폴더>
// 한 프레임의 게임 시간은 1/60초 그대로 두고 프레임만 최대한 빨리 돌린다(실제 게임과 같은 계산). 결과는 SteamMetrics 파일로 <폴더>에 남는다.
[DefaultExecutionOrder(10000)]
public class SteamDevSim : MonoBehaviour
{
    private const float GAME_LIMIT = 3600f; // 게임 시간 1시간이 넘으면 중단
    private static readonly string[] args = Environment.GetCommandLineArgs();
    private static bool On => args.Contains("-steamsim");
    private static string Arg(string name) { int i = Array.IndexOf(args, name); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }
    private static float ArgF(string name) => float.Parse(Arg(name), CultureInfo.InvariantCulture);

    public static string SavePath => On ? Arg("-simsave") : null;
    public static string MetricsDir => On ? Arg("-simout") : null;

    // 측정은 늘 소리 없이 돈다. 게임 설정이 음량을 다시 올릴 수 있어 LateUpdate에서도 계속 0으로 둔다.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Mute() { if (On) AudioListener.volume = 0; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (!On) return;
        Application.runInBackground = true;
        DontDestroyOnLoad(new GameObject("SteamDevSim", typeof(SteamDevSim)));
    }

    private bool inStage;
    private void LateUpdate()
    {
        AudioListener.volume = 0;
        SteamFixedStep.Suspended = true;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        Time.captureDeltaTime = inStage ? 1f / 60f : 0f;
    }

    private IEnumerator Start()
    {
        while (SteamLobby.Instance == null || !SteamLobby.Instance.IsReady) yield return null;
        yield return new WaitForSecondsRealtime(1);
        int no = int.Parse(Arg("-simrun"));
        var run = SteamCampaign.Get(no);
        if (Arg("-simhp") != null) run.enemyHp = ArgF("-simhp");
        if (Arg("-simatk") != null) run.enemyAttack = ArgF("-simatk");
        if (Arg("-simgrade") != null) SteamMission.SelectedGrade = int.Parse(Arg("-simgrade"));
        if (no > 100 || Arg("-simmode") != null) SteamLobby.Instance.ShowMode((SteamMission.Mode)Enum.Parse(typeof(SteamMission.Mode), Arg("-simmode"))); // 모드 판(SteamMission)
        else SteamLobby.Instance.ShowDeck(no);
        SteamLobby.Instance.SetDeckForTest(Arg("-simdeck").Split(',').Select(int.Parse));
        SteamLobby.Instance.Enter();
        while (StageBinder.normalStageSystem == null || AutoSystem.GetAutoIngameSystem() == null) yield return null;
        var stage = StageBinder.normalStageSystem;
        bool ended = false;
        stage.OnEndStageSubject.Subscribe(_ => ended = true);
        if (!AutoSystem.IsAuto()) AutoSystem.GetAutoIngameSystem().OnOffAuto();
        inStage = true;
        float start = Time.time, actAt = start; int act = -1;
        while (!ended && Time.time - start < GAME_LIMIT)
        {
            if (Time.timeScale > 0 && Time.timeScale != 1) Time.timeScale = 1;
            if (stage.ActIndex != act) { act = stage.ActIndex; actAt = Time.time; }
            var revive = FindFirstObjectByType<StageRevivePopup>();
            if (revive != null && revive.ReviveButton.gameObject.activeInHierarchy) revive.ReviveButton.onClick.Invoke();
            // 자동 선택이 누르지 않는 이벤트 단추가 오래 떠 있으면 첫 단추를 누른다(SteamRunPrototype과 같음)
            if (Time.time - actAt > 30 && Time.frameCount % 60 == 0)
            {
                var ui = GameObject.Find("EventUI");
                var b = ui == null ? null : ui.GetComponentsInChildren<Button>(false).FirstOrDefault(x => x.interactable);
                if (b != null) b.onClick.Invoke();
            }
            yield return null;
        }
        yield return null;
        Application.Quit(ended ? 0 : 3);
    }
}
#endif
