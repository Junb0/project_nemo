using System;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;

// 엔딩(9판 클리어) 뒤에 열리는 것들(docs/steam/PLAN.md 4장, 설계 "재플레이 요소").
// 원정 등급 1~10: 캠페인 판을 규칙이 하나씩 쌓인 채로 다시 한다. 모드 3가지: 끝없는 원정 · 보스 러시 · 일일 원정.
// 전투 · 이벤트 코드는 아래 함수들을 부르기만 하고, 스팀 캠페인 판이 아니면(모바일 · GM fixture) 모두 아무 일도 하지 않는 값을 준다.
public static class SteamMission
{
    public enum Mode { Campaign, Endless, BossRush, Daily }

    public const int MAX_GRADE = 10, ENDLESS_RUN = 101, BOSS_RUSH_RUN = 102;
    private const int ENDLESS_LOOPS = 20; // 20웨이브 × 21번. 체력이 지수로 늘어 끝까지 갈 수 없다

    /// <summary>로비에서 고른 모드와 등급. 등급은 캠페인 판에만 붙는다.</summary>
    public static Mode Selected = Mode.Campaign;
    public static int SelectedGrade;

    private static bool InRun => SteamMode.Enabled && SteamDevRun.CurrentRunNo > 0 && NormalStageSystem.STAGE_TYPE == StageType.STAGE;
    public static Mode Current => InRun ? Selected : Mode.Campaign;
    public static int Grade => InRun && Selected == Mode.Campaign ? SelectedGrade : 0;

    public static bool IsEnding => DatabaseCenter.Get<SteamCampaignDB>().IsCleared(SteamCampaign.Runs.Length);
    /// <summary>고를 수 있는 가장 높은 등급(깬 등급 + 1). 엔딩 전이면 0.</summary>
    public static int OpenGrade => IsEnding ? Math.Min(MAX_GRADE, DatabaseCenter.Get<SteamMetaDB>().BestGrade + 1) : 0;

    // 모드 전용 판. 판 번호는 100번대라 캠페인 기록 · 해금과 섞이지 않는다.
    private static readonly SteamCampaign.Run[] modeRuns =
    {
        new SteamCampaign.Run { no = ENDLESS_RUN, region = "끝없는 원정", waves = 20, enterWorld = 4, themeKey = "Inf", finalBosses = new[] { 2015 }, unlockUnits = new int[0], deckSlots = 5, enemyHp = 9800, enemyAttack = 345 },
        new SteamCampaign.Run { no = BOSS_RUSH_RUN, region = "보스 러시", waves = 33, enterWorld = 4, themeKey = "4", finalBosses = new[] { 2009 }, unlockUnits = new int[0], deckSlots = 5, enemyHp = 9800, enemyAttack = 345 },
    };
    public static SteamCampaign.Run ModeRun(int no) => modeRuns.FirstOrDefault(r => r.no == no);

    // ---------- 일일 원정 ----------
    /// <summary>오늘 날짜(UTC, 온 세상이 같은 판). 예: 20261210.</summary>
    public static int Today { get { var d = DateTime.UtcNow; return d.Year * 10000 + d.Month * 100 + d.Day; } }
    public static int DailyRun => 5 + (int)(DateTime.UtcNow.Date - new DateTime(2026, 1, 1)).TotalDays % 5; // 5~9판
    private static int dailySeed;

    public static int RunNo(Mode mode) => mode == Mode.Endless ? ENDLESS_RUN : mode == Mode.BossRush ? BOSS_RUSH_RUN : DailyRun;

    /// <summary>판 시드를 정한 바로 뒤(NormalStageSystem). 일일 원정은 날짜가 시드다.</summary>
    public static void ApplySeed()
    {
        dailySeed = 0;
        if (Current != Mode.Daily) return;
        dailySeed = SteamResume.Pending ? SteamResume.Saved.initSeed : Today; // 날이 바뀐 뒤 이어 해도 그날 판
        StageSeedSystem.SetSeed(dailySeed, 0);
    }

    // ---------- 원정 등급 규칙(누적) ----------
    public static float EnemyHp => 1f + (Grade >= 1 ? 0.15f : 0f) + (Grade >= 9 ? 0.30f : 0f);
    public static float EnemyAttack => Grade >= 3 ? 1.15f : 1f;
    public static float BossHp => Grade >= 5 ? 1.3f : 1f;
    public static bool NoRevive => Grade >= 4;
    public static int RerollPenalty => Grade >= 6 ? 1 : 0;
    public static int EventPenalty => Grade >= 7 ? 10 : 0;
    /// <summary>등급 5부터 하드 배경(초원 · 사막 · 설원만 그림이 있다).</summary>
    public static string Theme(string key) => Grade >= 5 && (key == "1" || key == "2" || key == "3") ? key + "h" : key;

    /// <summary>등급 2부터 보상 선택지가 하나 준다. 마지막 보상 웨이브와 이벤트가 주는 보상은 그대로.</summary>
    public static int[] Choices(int[] ids)
    {
        if (Grade < 2 || ids.Length < 2) return ids;
        var waves = StageBinder.normalStageSystem.Waves;
        if (wave >= waves.Length || !(waves[wave] is RewardWave) || !waves.Skip(wave + 1).Any(w => w is RewardWave)) return ids;
        return ids.Take(ids.Length - 1).ToArray();
    }

    private static readonly int[] eliteUnits = { 1041, 1042, 1043, 1044, 1046, 1048 };
    private const int ELITE_PER_WAVE = 4;
    private const float PARTNER_HP = 0.5f, PARTNER_ATTACK = 0.5f;
    private static int partnerBoss;

    /// <summary>웨이브 txt를 다 읽은 뒤(StageStepInfoDatabase). 엘리트 · 짝 보스를 정하고, 끝없는 원정이면 웨이브를 잇는다.</summary>
    public static void Prepare(StageFlow flow)
    {
        partnerBoss = 0;
        if (!InRun) return;
        if (Current == Mode.Endless) Repeat(flow);
        if (Grade >= 8)
        {
            // 전투 웨이브 중 가운데 것과 마지막 것
            var battles = flow.waves.OfType<BattleWave>().ToList();
            foreach (var b in new[] { battles[battles.Count / 2 - (battles.Count > 1 && battles.Count / 2 == battles.Count - 1 ? 1 : 0)], battles[battles.Count - 1] }.Distinct())
            {
                int step = Math.Max(1, b.enemyIDs.Count / ELITE_PER_WAVE);
                for (int i = 0, n = 0; i < b.enemyIDs.Count && n < ELITE_PER_WAVE; i += step, n++)
                {
                    var d = b.enemyIDs[i];
                    d.id = eliteUnits[StageSeedSystem.RandomInt(0, eliteUnits.Length)];
                    d.size = 1.2f;
                    d.elite = true;
                    b.enemyIDs[i] = d;
                }
            }
        }
        if (Grade >= 10)
        {
            string theme = SteamCampaign.Get(SteamDevRun.CurrentRunNo).themeKey;
            var others = SteamCampaign.Runs.Where(r => r.themeKey != theme).SelectMany(r => r.finalBosses).Distinct().Except(SteamCampaign.Get(SteamDevRun.CurrentRunNo).finalBosses).ToArray();
            partnerBoss = others[StageSeedSystem.RandomInt(0, others.Length)];
            Debug.Log($"[SteamMission] 등급 {Grade} 짝 보스 {partnerBoss}");
        }
    }

    private static void Repeat(StageFlow flow)
    {
        var first = flow.waves.ToList();
        for (int i = 0; i < ENDLESS_LOOPS; i++)
            foreach (var w in first)
            {
                if (!(w is EventWave)) { flow.waves.Add(w); continue; }
                var e = new EventWave(); // 이벤트는 바퀴마다 새로 뽑는다
                e.events.Add(DatabaseCenter.Get<StageEventInfoDatabase>().GetStageEvent(flow.eventTable[StageSeedSystem.RandomInt(0, flow.eventTable.Count)]));
                e.amount.Add(1);
                flow.waves.Add(e);
            }
    }

    /// <summary>이 웨이브에 같이 나올 보스(등급 10의 마지막 보스). 없으면 null. 본 보스의 체력 · 공격 절반.</summary>
    public static (int id, float hp, float attack)? Partner(int actIndex)
    {
        if (partnerBoss == 0 || Grade < 10 || actIndex != StageBinder.normalStageSystem.GetActCount() - 1) return null;
        return (partnerBoss, PARTNER_HP, PARTNER_ATTACK);
    }

    // ---------- 판 진행 ----------
    private static int wave;            // 지금 웨이브(0부터)
    private static float fightSec, fightAt;
    private static int bossKills, deckDeaths;
    private static bool revived, manySummons;
    public static float FightSec => fightSec;

    /// <summary>이어하기(SteamResume)가 저장하는 판 진행 숫자.</summary>
    public class Counters { public float fightSec; public int bossKills, deckDeaths; public bool revived, manySummons; }
    public static Counters SaveRun() => new Counters { fightSec = fightSec, bossKills = bossKills, deckDeaths = deckDeaths, revived = revived, manySummons = manySummons };
    public static void LoadRun(Counters c) { fightSec = c.fightSec; bossKills = c.bossKills; deckDeaths = c.deckDeaths; revived = c.revived; manySummons = c.manySummons; }
    public static int BossKills => bossKills;

    /// <summary>판 시작(SteamCampaign.OnStageStart).</summary>
    public static void BeginRun(NormalStageSystem stage, StageBattleWaveSystem battle)
    {
        wave = 0; fightSec = 0; fightAt = -1; bossKills = 0; deckDeaths = 0; revived = false; manySummons = false;
        stage.OnNextWaveSubject.Subscribe(_ =>
        {
            wave = stage.ActIndex;
            if (dailySeed != 0) StageSeedSystem.SetSeed(dailySeed * 10 + wave * 7919, 0); // 앞 웨이브에서 무엇을 했든 같은 보상이 나오게
            fightAt = IsFight(stage) ? Time.time : -1;
        }).AddTo(stage);
        stage.OnStartWaveFrontSubject.Subscribe(_ =>
        {
            if (fightAt < 0) return;
            fightSec += Time.time - fightAt;
            fightAt = -1;
            if (NormalStageSystem.GetState() == NormalStageSystem.State.WAIT) deckDeaths += StageBinder.namoDeckCreate.DeckNamoList.Count(n => n.GetHp() <= 0);
        }).AddTo(stage);
        battle.OnSpawnBossSubject.Subscribe(boss => boss.OnDie.Take(1).Subscribe(_ =>
        {
            if (boss.GetHp() > 0) return; // 전멸 뒤 치워진 것
            bossKills++;
            int summons = UnityEngine.Object.FindObjectsByType<Namo>(FindObjectsSortMode.None).Count(n => n.IsSummoned && n.GetMyTeam() == Team.White);
            if (summons >= SteamEnding.SUMMONS) manySummons = true;
        }).AddTo(stage)).AddTo(stage);
    }

    private static bool IsFight(NormalStageSystem s) => s.Waves[s.ActIndex] is BattleWave || s.Waves[s.ActIndex] is BossWave;

    public static void OnRevive() => revived = true;

    /// <summary>판 끝. 캠페인 기록(SteamCampaignDB)을 남긴 뒤에 부른다.</summary>
    public static void EndRun(NormalStageSystem stage, int no, bool cleared)
    {
        if (fightAt >= 0) { fightSec += Time.time - fightAt; fightAt = -1; }
        var meta = DatabaseCenter.Get<SteamMetaDB>();
        int reached = Math.Min(stage.ActIndex, stage.GetActCount());
        switch (Current)
        {
            case Mode.Campaign:
                if (!cleared) break;
                if (Grade > 0) meta.RecordGrade(no, Grade);
                SteamEnding.OnClear(no, Grade, noDeaths: deckDeaths == 0 && !revived, manySummons);
                break;
            case Mode.Endless: meta.RecordEndless(reached); break;
            case Mode.BossRush: meta.RecordBossRush(bossKills, cleared ? fightSec : 0); break;
            case Mode.Daily: meta.RecordDaily(dailySeed, reached, cleared, fightSec); break;
        }
        dailySeed = 0;
        meta.Save();
    }
}

// 엔딩 뒤 유닛 11종의 해금 조건(설계 "엔딩 후 유닛 해금 도전", docs/steam/PLAN.md 4-3). 조건은 캠페인 판을 깼을 때만 본다.
public static class SteamEnding
{
    public const int SUMMONS = 20, BLESSINGS = 6, EVENTS = 10;
    public static readonly int[] Units = { 1014, 1033, 1043, 1032, 1031, 1041, 1044, 1045, 1042, 1046, 1048 };

    public static void OnEventSuccess()
    {
        if (!SteamMode.Enabled || SteamDevRun.CurrentRunNo <= 0) return;
        DatabaseCenter.Get<SteamMetaDB>().AddEventSuccess();
    }

    public static void OnClear(int no, int grade, bool noDeaths, bool manySummons)
    {
        if (!SteamMission.IsEnding) return;
        var meta = DatabaseCenter.Get<SteamMetaDB>();
        var traits = StageBinder.stageTraitController;
        var types = DatabaseCenter.Get<NemoTypeInfoDatabase>();
        var deck = SteamCampaign.LastRunDeck;
        int snow = 3; // 설원 배경 키
        var done = new Dictionary<int, bool>
        {
            { 1014, traits.GetLevel((int)ETraitList.Devil) >= 3 },
            { 1033, deck.Count > 0 && deck.All(id => types.GetNemoRaceType(id) == NemoTypeInfoDatabase.NemoRaceType.Kingdom) },
            { 1043, deck.Contains(1033) && grade >= 3 },
            { 1032, traits.GetLevel((int)ETraitList.Science) >= 3 },
            { 1031, meta.EventSuccess >= EVENTS },
            { 1041, traits.GetLevel((int)ETraitList.Engel) >= 1 && noDeaths },
            { 1044, manySummons },
            { 1045, StageBinder.stageBlessingController.SelectBlendingList.Count >= BLESSINGS },
            { 1042, grade >= 5 },
            { 1046, grade >= 7 && SteamCampaign.Get(no).themeKey == snow.ToString() },
            { 1048, grade >= 10 },
        };
        foreach (int id in Units)
            if (done[id] && meta.UnlockEndingUnit(id)) SteamMetrics.Unlock("unit", id);
    }
}
