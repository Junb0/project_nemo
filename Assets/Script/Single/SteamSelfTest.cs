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
// -selftest r1 ~ r6 : 판 중간 이어하기(SteamResume) 점검. 새 세이브로 r1부터 차례로 부른다. 앱을 강제 종료(Kill)해 가며 이어 한다.
// -selftest s0 · s1 : 화면 그림만 남긴다(0 한국어, 1 영어). -screen-width 1280 -screen-height 800으로 스팀 덱 크기를 본다.
// -selftest e : 시험 세이브를 엔딩 뒤로 만들고 9판 · 무한 · 보스 러시 · 일일 원정을 바로 져서 결과 창을 찍는다.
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
        if (Arg[0] == 'r') { yield return ResumeTest(); yield break; }
        if (Arg[0] == 's') { yield return Screens(Arg[1] - '0'); yield break; }
        if (Arg == "e") { yield return Endings(); yield break; }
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

    // ---------- 화면 그림 ----------
    private IEnumerator Screens(int language)
    {
        SteamText.Language = language;
        SteamSettings.DefaultSpeed = 2f;
        SteamResume.Clear();
        var lobby = SteamLobby.Instance;
        lobby.Rebuild();
        var panels = new (string name, Action open)[] { ("map", lobby.ShowMap), ("deck", () => lobby.ShowDeck(2)), ("lab", lobby.ShowLab), ("units", lobby.ShowUnits), ("codex", lobby.ShowCodex), ("settings", SteamSettings.Open) };
        foreach (var p in panels) { p.open(); yield return Snap(p.name); }
        SteamSettings.Close();
        lobby.ShowDeck(2);
        lobby.Enter();
        while (StageBinder.normalStageSystem == null || AutoSystem.GetAutoIngameSystem() == null) yield return null;
        var stage = StageBinder.normalStageSystem;
        ended = false;
        stage.OnEndStageSubject.Subscribe(_ => ended = true);
        yield return new WaitForSecondsRealtime(1);
        yield return Snap("gift");
        AutoSystem.GetAutoIngameSystem().OnOffAuto();
        var seen = new System.Collections.Generic.HashSet<string>();
        while (!ended)
        {
            string now = SteamMetrics.OpenOffer ?? (SteamMetrics.InFight ? "fight" : stage.ActIndex > 0 && stage.ActIndex <= stage.GetActCount() && stage.Waves[stage.ActIndex - 1] is EventWave ? "event" : null);
            if (now != null && now != "start_gift" && seen.Add(now))
            {
                yield return new WaitForSecondsRealtime(now == "fight" ? 4 : 0.8f);
                yield return Snap(now);
                if (now == "fight")
                {
                    var keys = FindFirstObjectByType<SteamHotkeys>();
                    keys.TogglePause(); yield return new WaitForSecondsRealtime(1); yield return Snap("pause"); keys.TogglePause();
                    // 부활 창은 지지 않으면 안 뜨므로 그림만 따로 띄운다
                    var agent = FindFirstObjectByType<PopupAgent>();
                    var popup = agent.PushPopup("Stage/StageRevivePopup").GetComponent<StageRevivePopup>();
                    popup.Init(); yield return new WaitForSecondsRealtime(1); yield return Snap("revive"); agent.ClosePopup();
                }
            }
            var revive = FindFirstObjectByType<StageRevivePopup>();
            if (revive != null && revive.ReviveButton.gameObject.activeInHierarchy) { if (seen.Add("revive")) yield return Snap("revive"); revive.ReviveButton.onClick.Invoke(); }
            yield return new WaitForSecondsRealtime(0.1f);
        }
        while (FindFirstObjectByType<StageResultPanel>() == null) yield return new WaitForSecondsRealtime(1);
        yield return new WaitForSecondsRealtime(2);
        yield return Snap("result");
        Application.Quit();
    }

    // ---------- 진 판 · 모드 결과 창 ----------
    private IEnumerator Endings()
    {
        SteamText.Language = 0;
        SteamSettings.DefaultSpeed = 2f;
        SteamResume.Clear();
        var db = DatabaseCenter.Get<SteamCampaignDB>();
        foreach (var r in SteamCampaign.Runs) if (!db.IsCleared(r.no)) db.Record(r.no, true, r.waves);
        SteamLobby.Instance.Rebuild();
        yield return Snap("lobby_ending");
        foreach (SteamMission.Mode mode in Enum.GetValues(typeof(SteamMission.Mode)))
        {
            var lobby = SteamLobby.Instance;
            if (mode == SteamMission.Mode.Campaign) { SteamMission.SelectedGrade = 1; lobby.ShowDeck(9); } else lobby.ShowMode(mode);
            var deck = (System.Collections.Generic.Dictionary<int, Vector2Int>)lobby.DeckPick;
            foreach (int id in deck.Keys.Skip(1).ToArray()) deck.Remove(id);
            lobby.Enter();
            while (StageBinder.normalStageSystem == null || AutoSystem.GetAutoIngameSystem() == null) yield return null;
            yield return new WaitForSecondsRealtime(2);
            if (!AutoSystem.IsAuto()) AutoSystem.GetAutoIngameSystem().OnOffAuto();
            StageResultPanel panel;
            while ((panel = FindFirstObjectByType<StageResultPanel>()) == null)
            {
                if (SteamMetrics.InFight) foreach (var n in StageBinder.namoDeckCreate.DeckNamoList.ToArray()) if (n.GetHp() > 0) n.SetDie(); // 다 싸우면 판마다 몇 분씩 걸린다
                var revive = FindFirstObjectByType<StageRevivePopup>();
                if (revive != null && revive.SkipButton.gameObject.activeInHierarchy) revive.SkipButton.onClick.Invoke();
                yield return new WaitForSecondsRealtime(0.5f);
            }
            yield return new WaitForSecondsRealtime(1);
            yield return Snap("result_" + mode);
            var end = SteamCampaign.LastEnd;
            Log($"{mode}: {end.runNo}판 등급 {end.grade}, 클리어 {end.cleared}, {end.wave} / {end.waves}, 훈장 {SteamMedals.RunEarned}");
            panel.OnLobby();
            while (SteamLobby.Instance == null || !SteamLobby.Instance.IsReady || !SteamLobby.Instance.IsShown) yield return null;
            yield return new WaitForSecondsRealtime(1);
        }
        Application.Quit();
    }

    private static IEnumerator Snap(string name)
    {
        yield return new WaitForSecondsRealtime(0.7f);
        Shot(Arg + "_" + name);
        yield return new WaitForSecondsRealtime(0.5f);
    }

    // ---------- 판 중간 이어하기 ----------
    private static string StateFile => Path.Combine(Dir, "selftest_state.txt");
    private bool ended;

    private IEnumerator ResumeTest()
    {
        SteamSettings.DefaultSpeed = 2f;
        var lobby = SteamLobby.Instance;
        var meta = DatabaseCenter.Get<SteamMetaDB>();
        Log($"이어하기 창 {lobby.ResumeShown}, 훈장 {meta.Medals}");
        switch (Arg)
        {
            case "r1": // 새 판 → 8웨이브에서 강제 종료
                lobby.ShowDeck(1); lobby.Enter();
                yield return Fight(stopAt: 7);
                Kill();
                break;
            case "r2": // 이어하기 → 판 끝까지. 그다음 유물 · 축복 · 속성을 잔뜩 넣은 새 판을 8웨이브에서 강제 종료
                lobby.Resume();
                yield return Fight(compare: true);
                Log($"판 끝: 1판 {(DatabaseCenter.Get<SteamCampaignDB>().IsCleared(1) ? "클리어" : "실패")}, 이 판 훈장 {SteamMedals.RunEarned} = 지급 {SteamMedals.Paid} = 보유 {meta.Medals}");
                yield return BackToLobby();
                Log($"판 끝난 뒤 이어하기 창 {SteamLobby.Instance.ResumeShown}");
                SteamLobby.Instance.ShowDeck(1); SteamLobby.Instance.Enter();
                yield return Fight(stopAt: 7, stress: true);
                Kill();
                break;
            case "r3": // 잔뜩 넣은 판 이어하기 → 다시 강제 종료
                lobby.Resume();
                yield return Fight(stopAt: 7, compare: true);
                Kill();
                break;
            case "r4": // 포기 → 새 판은 처음부터
                lobby.GiveUpResume();
                Log($"포기한 뒤 이어하기 창 {lobby.ResumeShown}, 저장 {(SteamResume.Saved == null ? "없음" : "남음")}");
                lobby.ShowDeck(1); lobby.Enter();
                yield return Fight(stopAt: 1);
                Log($"새 판: 유물 {Enumerable.Range(0, 5).Sum(p => NemoStageStatGetter.GetArtifactCount(p))}, 축복 {StageBinder.stageBlessingController.SelectBlendingList.Count}, 이 판 훈장 {SteamMedals.RunEarned}");
                Kill();
                break;
            case "r5": // 일일 원정(날짜 시드) → 5웨이브에서 강제 종료
                Log("저장 전에 끈 판은 이어하기 없음");
                lobby.ShowMode(SteamMission.Mode.Daily); lobby.Enter();
                yield return Fight(stopAt: 4, stress: true);
                Kill();
                break;
            case "r6":
                lobby.Resume();
                yield return Fight(stopAt: 4, compare: true);
                Log("종료");
                Application.Quit();
                break;
        }
    }

    /// <summary>자동 전투로 stopAt 웨이브를 시작하거나 판이 끝날 때까지. 저장하는 웨이브를 시작할 때마다 판 상태를 적어 두고, compare면 첫 웨이브에서 적어 둔 것과 견준다.</summary>
    private IEnumerator Fight(int stopAt = -1, bool compare = false, bool stress = false)
    {
        while (StageBinder.normalStageSystem == null || AutoSystem.GetAutoIngameSystem() == null) yield return null;
        var stage = StageBinder.normalStageSystem;
        ended = false;
        int now = -1;
        stage.OnEndStageSubject.Subscribe(_ => ended = true);
        stage.OnNextWaveSubject.Subscribe(_ =>
        {
            now = stage.ActIndex;
            string state = SteamResume.Describe(stage);
            if (compare)
            {
                string before = File.ReadAllText(StateFile);
                Log($"{now + 1}웨이브부터 이어짐, 끄기 전과 {(before == state ? "같음" : "다름")} ({state.Length}자)");
                if (before != state) Log("  전 " + before + "\n  후 " + state);
                compare = false;
            }
            if (now > 0 && now % SteamResume.EVERY == 0) File.WriteAllText(StateFile, state);
            if (stress && now == 1) { stress = false; Stress(); }
        }).AddTo(stage);
        while (!ended && (stopAt < 0 || now < stopAt))
        {
            if (!AutoSystem.IsAuto() && SteamTutorial.Showing == null) AutoSystem.GetAutoIngameSystem().OnOffAuto();
            var revive = FindFirstObjectByType<StageRevivePopup>();
            if (revive != null && revive.ReviveButton.gameObject.activeInHierarchy) revive.ReviveButton.onClick.Invoke();
            yield return new WaitForSecondsRealtime(0.5f);
        }
        Shot(Arg + "_stage");
        yield return new WaitForSecondsRealtime(2);
    }

    /// <summary>1회성 효과 · 구독 · 안에 숫자를 든 것까지 다 나오게 축복 · 속성 · 유물을 모두 넣는다.</summary>
    private static void Stress()
    {
        int units = NemoStageStatGetter.GetNemoCount();
        int[] artifacts = { 522, 541, 546, 548, 549, 560, 572, 576, 581, 587, 594, 597, 613, 614, 615, 616, 620 };
        for (int i = 0; i < artifacts.Length; i++) NemoStageStatGetter.AddArtifactTry(i % units, artifacts[i], (EnchantType)(i % 7));
        var blessings = StageBinder.stageBlessingController;
        Type[] last = { typeof(ThisIsButtonBless), typeof(ProliferatingCellBless) }; // 속성 레벨업을 막는 것, 다른 축복을 다 바꾸는 것
        foreach (int id in blessings.StageBlessingDic.Keys.Where(k => !last.Contains(blessings.StageBlessingDic[k].GetType())).ToArray()) blessings.UseBlessing(id);
        for (int t = 1; t <= 10; t++) StageBinder.stageTraitController.LevelUp(t);
        for (int i = 0; i < artifacts.Length; i++) NemoStageStatGetter.AddArtifactTry((i + 1) % units, artifacts[i], EnchantType.None);
        NemoOtherStat.AddStat(0, NamoStat.StatType.k_Poison, 3); // 이벤트가 주는 키워드(행동 기록에 없는 수치)
        NemoStageStatGetter.SetArtifactMax(0, 1, "selftest");
        foreach (int id in blessings.StageBlessingDic.Keys.Where(k => last.Contains(blessings.StageBlessingDic[k].GetType())).OrderBy(k => blessings.StageBlessingDic[k] is ProliferatingCellBless).ToArray()) blessings.UseBlessing(id);
        Log($"  잔뜩 넣음: 축복 {blessings.SelectBlendingList.Count}, 유물 {artifacts.Length * 2}");
    }

    private static void Kill()
    {
        Log("강제 종료");
        System.Diagnostics.Process.GetCurrentProcess().Kill();
    }

    private IEnumerator BackToLobby()
    {
        StageResultPanel panel = null;
        while (panel == null) { panel = FindFirstObjectByType<StageResultPanel>(); yield return new WaitForSecondsRealtime(1); }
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
