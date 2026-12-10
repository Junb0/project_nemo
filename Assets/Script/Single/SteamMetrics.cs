using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UniRx;
using UnityEngine;
using UnityEngine.SceneManagement;

// 스팀판 플레이테스트 지표(docs/steam/PLAN.md 2-13, 설계 문서 "플레이테스트 지표 이벤트" 15종).
// 이 PC의 persistentDataPath/metrics/ 아래 실행 1번에 JSONL 파일 하나를 쓴다. 어디로도 보내지 않는다.
// 모든 줄: event, player_id(무작위 설치 id), build, session_id, t(실행 뒤 실제 초), run_id(판 안에서만). 매 프레임 · 매 공격 단위 이벤트는 남기지 않는다.
public class SteamMetrics : MonoBehaviour
{
    private const string KEY_PLAYER = "steam_metrics_player";

    private static StreamWriter writer;
    private static string sessionId, playerId, build;
    private static float startedAt;
    private static bool quitting;

    public static string FilePath { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        ResetState();
        if (!SteamMode.Enabled) return;
        try
        {
            playerId = PlayerPrefs.GetString(KEY_PLAYER, "");
            if (playerId.Length == 0) PlayerPrefs.SetString(KEY_PLAYER, playerId = Guid.NewGuid().ToString("N"));
            sessionId = Guid.NewGuid().ToString("N").Substring(0, 12);
            build = Application.version;
            // 에디터에서 돌린 기록은 폴더를 나눠 테스터 기록과 섞이지 않게 한다.
            string dir = Path.Combine(Application.persistentDataPath, "metrics");
#if DEVELOPMENT_BUILD && !UNITY_EDITOR
            if (SteamDevSim.MetricsDir != null) dir = SteamDevSim.MetricsDir;
#endif
            if (Application.isEditor) { dir = Path.Combine(dir, "editor"); build += "-editor"; }
            Directory.CreateDirectory(dir);
            FilePath = Path.Combine(dir, $"{DateTime.Now:yyyyMMdd_HHmmss}_{sessionId}.jsonl");
            writer = new StreamWriter(FilePath, false, new System.Text.UTF8Encoding(false)) { AutoFlush = true }; // 강제 종료에도 남게 줄마다 쓴다
        }
        catch (Exception e) { writer = null; Debug.LogWarning("[SteamMetrics] 지표 파일을 못 열어 기록하지 않습니다: " + e.Message); return; }
        startedAt = Time.realtimeSinceStartup;
        DontDestroyOnLoad(new GameObject("SteamMetrics", typeof(SteamMetrics)));
        Application.quitting += OnQuit;
        Write("session_start", new { time = DateTimeOffset.Now.ToString("yyyy-MM-ddTHH:mm:sszzz"), os = SystemInfo.operatingSystem, cpu = SystemInfo.processorType, gpu = SystemInfo.graphicsDeviceName, screen_size = $"{Screen.width}x{Screen.height}" });
    }

    private static void ResetState()
    {
        Application.quitting -= OnQuit;
        writer?.Dispose();
        writer = null;
        quitting = false;
        stage = null; runId = null; runStartPending = false; waveOpen = false; offer = null; eventResults = null; deckSec = 0;
    }

    private static void OnQuit()
    {
        if (quitting) return;
        quitting = true;
        if (runId != null) Write("quit_mid_run", new { run = runNo, wave = Wave, screen = Screen_ });
        runId = null;
        Write("session_end", new { screen = Screen_, length = Round(Time.realtimeSinceStartup - startedAt) });
        writer?.Dispose();
        writer = null;
    }

    private static void Write(string name, object fields)
    {
        if (writer == null) return;
        try
        {
            FlushRunStart();
            var row = new Dictionary<string, object>
            {
                { "event", name }, { "player_id", playerId }, { "build", build }, { "session_id", sessionId },
                { "t", Round(Time.realtimeSinceStartup - startedAt) }, { "run_id", runId },
            };
            foreach (var p in fields.GetType().GetProperties()) row[p.Name] = p.GetValue(fields);
            writer.WriteLine(JsonConvert.SerializeObject(row));
        }
        catch (Exception e) { Debug.LogWarning($"[SteamMetrics] {name} 기록 실패: {e.Message}"); } // 지표 때문에 게임이 멈추지 않게
    }

    private static double Round(double v) => Math.Round(v, 1);

    /// <summary>지금 보는 화면(로비 패널 또는 판 안의 상태).</summary>
    private static string Screen_
    {
        get
        {
            if (runId != null || SceneManager.GetSceneByName("StageTest").isLoaded)
            {
                if (offer != null) return "stage:reward_" + offer.kind;
                return waveOpen ? "stage:" + WaveType(openWave) : "stage";
            }
            return SteamLobby.Instance != null ? "lobby:" + SteamLobby.Instance.CurrentPanel : SceneManager.GetActiveScene().name;
        }
    }

    // ---------- 덱 편성 시간 ----------
    private static double deckSec; // 지난 판 뒤로 덱 화면에 머문 시간
    private float lastTick;
    private void Update()
    {
        float now = Time.realtimeSinceStartup;
        if (SteamLobby.Instance != null && SteamLobby.Instance.IsReady && SteamLobby.Instance.CurrentPanel == "deck" && runId == null) deckSec += now - lastTick;
        lastTick = now;
        if (runStartPending) FlushRunStart();
    }

    // ---------- 판 ----------
    private static NormalStageSystem stage;
    private static string runId;
    private static int runNo;
    private static bool runStartPending;
    private static float runAt;

    /// <summary>캠페인 판 시작(SteamCampaign.OnStageStart).</summary>
    public static void BeginRun(NormalStageSystem s, int no)
    {
        stage = s; runNo = no; runId = Guid.NewGuid().ToString("N").Substring(0, 12);
        runAt = Time.realtimeSinceStartup;
        runStartPending = true; // 덱은 바로 뒤(NamoDeckCreate.SpawnDeck)에 정해져서 다음 프레임이나 첫 이벤트 때 쓴다
        waveOpen = false; offer = null;
        s.OnStartWaveFrontSubject.Subscribe(_ => { EndWave("clear"); OpenWave(); }).AddTo(s);
        s.OnNextWaveSubject.Subscribe(_ => { if (!waveOpen) OpenWave(); }).AddTo(s); // 첫 웨이브는 위 신호 없이 바로 시작한다
    }

    private static void FlushRunStart()
    {
        if (!runStartPending) return;
        runStartPending = false;
        var db = DatabaseCenter.Get<UserDeckDB>();
        var pos = db.GetDeckData(db.GetCurrentStageDeckType()).nemoPosition;
        Write("run_start", new
        {
            run = runNo,
            mode = SteamMission.Current.ToString(),
            grade = SteamMission.Grade,
            start_wave = stage.ActIndex + 1,
            deck = SteamCampaign.LastRunDeck.Select(id => new { id, x = pos.TryGetValue(id, out var p) ? p.x : -1, y = pos.TryGetValue(id, out var q) ? q.y : -1, mastery = SteamMeta.Mastery(id) }).ToArray(),
            seed = StageSeedSystem.GetSeed(),
            deck_sec = Round(deckSec),
            speed = StageTimeManager.speed,
        });
        deckSec = 0;
    }

    /// <summary>판 끝. result: clear · wipe · giveup.</summary>
    public static void EndRun(string result)
    {
        if (runId == null) return;
        EndWave(result);
        offer = null;
        var artifacts = new List<object>();
        for (int i = 0; i < SteamCampaign.LastRunDeck.Count && i < NemoStageStatGetter.GetNemoCount(); i++)
            artifacts.Add(new { unit = SteamCampaign.LastRunDeck[i], ids = NemoStageStatGetter.GetArtifactList(i).Select(a => a.id).ToArray() });
        Write("run_end", new
        {
            run = runNo, result, wave = Math.Min(stage.ActIndex, stage.GetActCount()), waves = stage.GetActCount(),
            sec = Round(Time.realtimeSinceStartup - runAt),
            traits = StageBinder.stageTraitController.GetLevels().Where(l => l.Value > 0).ToDictionary(l => l.Key.ToString(), l => l.Value),
            artifacts, blessings = StageBinder.stageBlessingController.SelectBlendingList.ToArray(),
            medals = SteamMedals.RunEarned, auto = AutoSystem.IsAuto(),
        });
        runId = null;
    }

    // ---------- 웨이브 ----------
    private static bool waveOpen;
    private static int openWave; // 0부터
    private static float waveReal, waveGame;
    private static int Wave => waveOpen ? openWave + 1 : stage != null ? Math.Min(stage.ActIndex + 1, stage.GetActCount()) : 0;

    private static string WaveType(int index)
    {
        var waves = stage.Waves;
        if (index < 0 || index >= waves.Length) return "none";
        return waves[index].GetType().Name.Replace("Wave", "").ToLowerInvariant(); // battle · boss · event · reward
    }

    /// <summary>전투 · 보스 웨이브가 도는 중인가.</summary>
    public static bool InFight => runId != null && waveOpen && (WaveType(openWave) == "battle" || WaveType(openWave) == "boss");

    private static void OpenWave()
    {
        if (runId == null || stage.ActIndex >= stage.GetActCount()) return;
        waveOpen = true; openWave = stage.ActIndex;
        waveReal = Time.realtimeSinceStartup; waveGame = Time.time;
    }

    /// <summary>웨이브 끝. 유닛은 웨이브마다 다시 소환되므로 피해 합계가 그대로 이 웨이브의 피해다.</summary>
    public static void EndWave(string result)
    {
        if (runId == null || !waveOpen) return;
        waveOpen = false;
        var deck = StageBinder.namoDeckCreate.DeckNamoList;
        float hp = 0, max = 0; int dead = 0;
        var damage = new Dictionary<string, long>();
        for (int i = 0; i < deck.Count; i++)
        {
            // 죽은 유닛은 오브젝트가 사라졌을 수 있지만 값은 남아 있다.
            float h = Mathf.Max(0, deck[i].GetHp());
            hp += h; max += deck[i].GetHpm();
            if (h <= 0) dead++;
            if (i < SteamCampaign.LastRunDeck.Count) damage[SteamCampaign.LastRunDeck[i].ToString()] = (long)deck[i].GetDamageScore();
        }
        string type = WaveType(openWave);
        bool fight = type == "battle" || type == "boss";
        Write("wave_end", new
        {
            run = runNo, wave = openWave + 1, type, result,
            sec = Round(Time.realtimeSinceStartup - waveReal), game_sec = Round(Time.time - waveGame),
            hp_percent = fight && max > 0 ? Round(hp / max * 100) : (double?)null, deaths = fight ? dead : (int?)null, damage = fight ? damage : null,
            speed = StageTimeManager.speed, auto = AutoSystem.IsAuto(),
        });
    }

    public static void Revive()
    {
        if (runId != null) Write("revive_used", new { run = runNo, wave = stage.ActIndex });
    }

    // ---------- 보상 ----------
    private class Offer { public string kind; public int[] ids; public float at; public int rerolls; }
    private static Offer offer;
    /// <summary>지금 떠 있는 보상 종류(artifact · trait · blessing · start_gift), 없으면 null.</summary>
    public static string OpenOffer => offer?.kind;

    /// <summary>보상 후보를 보여 줄 때. 같은 종류가 아직 안 골라진 채 또 오면 새로고침이다. kinds는 후보마다 종류가 다를 때(출발 선물)만 쓴다.</summary>
    public static void OfferReward(string kind, int[] ids, string[] kinds = null)
    {
        if (runId == null || ids.Length == 0) return;
        bool reroll = offer != null && offer.kind == kind;
        offer = new Offer { kind = kind, ids = ids, at = reroll ? offer.at : Time.realtimeSinceStartup, rerolls = reroll ? offer.rerolls + 1 : 0 };
        Write("reward_offer", new { run = runNo, wave = Wave, kind, ids, kinds, reroll });
    }

    /// <summary>고른 보상. id 0은 받지 않음. slot은 유물을 받은 덱 칸(없으면 -1).</summary>
    public static void PickReward(int id, int slot = -1)
    {
        if (runId == null || offer == null) return;
        var o = offer; offer = null;
        int? unit = slot >= 0 && slot < SteamCampaign.LastRunDeck.Count ? SteamCampaign.LastRunDeck[slot] : (int?)null;
        Write("reward_pick", new { run = runNo, wave = Wave, kind = o.kind, id, unit, sec = Round(Time.realtimeSinceStartup - o.at), rerolls = o.rerolls, auto = AutoSystem.IsAuto() });
    }

    // ---------- 이벤트 ----------
    private static List<IResultObj> eventResults;
    public static void BeginEvent() => eventResults = null;
    /// <summary>결과 창에 뜬 효과 목록(StageEventResultUI.Init).</summary>
    public static void EventResult(List<IResultObj> results) => eventResults = results;

    /// <summary>이벤트가 끝났을 때. 체력은 웨이브마다 가득 차므로 "잃은 체력"은 최대 체력 % 감소를 덱 전체로 평균한 값이다.</summary>
    public static void EndEvent(StageEvent e, StageEventResult result)
    {
        if (runId == null) return;
        var effects = new List<object>();
        float hpLost = 0; int units = Math.Max(1, SteamCampaign.LastRunDeck.Count);
        foreach (var r in eventResults ?? new List<IResultObj>())
        {
            if (r is StageResultNemo.NemoData n)
            {
                float v = n.plus ? n.value : -n.value;
                effects.Add(new { stat = n.type.ToString(), value = v, unit = n.isAll ? (int?)null : n.id });
                if (!n.plus && (n.type == StatType.Hp || n.type == StatType.FinalHp)) hpLost += n.isAll ? n.value : n.value / units;
            }
            else if (r is StageResultArtifact.ArtifactData a) effects.Add(new { artifact = a.id, a.grade });
            else effects.Add(new { other = r.GetType().Name });
        }
        Write("event_choice", new { run = runNo, wave = Wave, event_id = e?.id, name = e?.name, choice = result.id, success = result.isSuccess,
            max_hp_lost_percent = Round(hpLost), effects, auto = AutoSystem.IsAuto() });
        eventResults = null;
    }

    // ---------- 그 밖 ----------
    public static void MetaSpend(int node, int level, int cost, int left) => Write("meta_spend", new { node, level, cost, medals_left = left });
    /// <summary>kind: unit · region · artifact.</summary>
    public static void Unlock(string kind, object id) => Write("unlock", new { kind, id });
    public static void Speed(float speed) { if (runId != null) Write("speed_change", new { run = runNo, wave = Wave, speed }); }
    public static void Pause() { if (runId != null) Write("pause", new { run = runNo, wave = Wave, speed = StageTimeManager.speed }); }
    public static void TutorialStep(object step) => Write("tutorial_step", new { step });
}
