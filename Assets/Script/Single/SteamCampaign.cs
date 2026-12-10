using System;
using System.Collections.Generic;
using System.Linq;
using UniRx;

// 스팀판 캠페인 9판의 고정 데이터(설계 문서 "캠페인 구조" 표). 웨이브 txt는 Resources/SteamRuns/steam_run_<판>.txt.
// docs/steam/PLAN.md 2-5 ~ 2-7.
public static class SteamCampaign
{
    public class Run
    {
        public int no;
        public string region;       // 지역 구분 · 지표용 이름. 화면에는 RegionName
        public string RegionName => SteamText.T("region." + themeKey);
        public int waves;
        public int enterWorld;      // 개발용 진입 때 들어가는 라이브 월드(적 기본 스탯 · 이벤트 목록이 이 월드 1스테이지 것)
        public string themeKey;     // 배경 키(StageBackground/<키>)
        public int midBoss;         // 0이면 없음
        public int[] finalBosses;
        public int[] unlockUnits;   // 클리어하면 해금
        public int deckSlots;       // 이 판에서 쓰는 덱 칸
        public float enemyHp, enemyAttack; // 적 기본 스탯(stage_enemy_stat.csv 대신). 웨이브 곡선 · 유닛 계수는 그대로 곱한다. docs/steam/PLAN.md 3-1
    }

    public static readonly int[] StartUnits = { 1001, 1002, 1003, 1004, 1006, 1024 }; // 파이터, 궁수, 마법사, 반달곰, 치유사, 거너

    public static readonly Run[] Runs =
    {
        new Run { no = 1, region = "초원", waves = 12, enterWorld = 1, themeKey = "1", midBoss = 0, finalBosses = new[] { 2001 }, unlockUnits = new[] { 1008, 1025, 1007 }, deckSlots = 3, enemyHp = 900, enemyAttack = 50 },
        new Run { no = 2, region = "초원", waves = 15, enterWorld = 1, themeKey = "1", midBoss = 2002, finalBosses = new[] { 2007 }, unlockUnits = new[] { 1019, 1011, 1028, 1029 }, deckSlots = 4, enemyHp = 2500, enemyAttack = 120 },
        new Run { no = 3, region = "사막", waves = 15, enterWorld = 2, themeKey = "2", midBoss = 2010, finalBosses = new[] { 2011 }, unlockUnits = new[] { 1005, 1013, 1021 }, deckSlots = 5, enemyHp = 4500, enemyAttack = 160 },
        new Run { no = 4, region = "사막", waves = 16, enterWorld = 2, themeKey = "2", midBoss = 2004, finalBosses = new[] { 2012 }, unlockUnits = new[] { 1018, 1023, 1030, 1016, 1017 }, deckSlots = 5, enemyHp = 5000, enemyAttack = 200 },
        new Run { no = 5, region = "설원", waves = 17, enterWorld = 3, themeKey = "3", midBoss = 2013, finalBosses = new[] { 2014 }, unlockUnits = new[] { 1009, 1010, 1036 }, deckSlots = 5, enemyHp = 7500, enemyAttack = 280 },
        new Run { no = 6, region = "설원", waves = 18, enterWorld = 3, themeKey = "3", midBoss = 2005, finalBosses = new[] { 2003 }, unlockUnits = new[] { 1022, 1026, 1038, 1012, 1015 }, deckSlots = 5, enemyHp = 8000, enemyAttack = 300 },
        new Run { no = 7, region = "우주", waves = 18, enterWorld = 4, themeKey = "4", midBoss = 2008, finalBosses = new[] { 2015 }, unlockUnits = new[] { 1020, 1037, 1034 }, deckSlots = 5, enemyHp = 8500, enemyAttack = 300 },
        new Run { no = 8, region = "우주", waves = 20, enterWorld = 4, themeKey = "4", midBoss = 2006, finalBosses = new[] { 2009 }, unlockUnits = new[] { 1035, 1039, 1027 }, deckSlots = 5, enemyHp = 8500, enemyAttack = 310 },
        new Run { no = 9, region = "차원의 끝", waves = 20, enterWorld = 4, themeKey = "1000", midBoss = 3006, finalBosses = new[] { 2011, 2014, 2015 }, unlockUnits = new[] { 1040 }, deckSlots = 5, enemyHp = 9800, enemyAttack = 345 },
    };

    public static Run Get(int no) => no >= 1 && no <= Runs.Length ? Runs[no - 1] : SteamMission.ModeRun(no);

    private static readonly EnemyStat enemyStat = new EnemyStat();
    /// <summary>캠페인 판이면 그 판의 적 기본 스탯, 아니면 null(모바일 표를 쓴다). StageEnemySpawner.</summary>
    public static EnemyStat CurrentEnemyStat()
    {
        var run = SteamMode.Enabled ? Get(SteamDevRun.CurrentRunNo) : null;
        if (run == null || run.enemyHp <= 0) return null;
        enemyStat.hp = run.enemyHp * SteamMission.EnemyHp;
        enemyStat.attack = run.enemyAttack * SteamMission.EnemyAttack;
        return enemyStat;
    }

    public static string FileName(int no) => "steam_run_" + no;

    /// <summary>클리어 기록으로 해금된 유닛(시작 유닛 포함).</summary>
    public static List<int> UnlockedUnits(SteamCampaignDB db)
    {
        var list = new List<int>(StartUnits);
        foreach (var run in Runs)
            if (db.IsCleared(run.no)) list.AddRange(run.unlockUnits);
        if (DatabaseCenter.IsRegistered(typeof(SteamMetaDB))) list.AddRange(DatabaseCenter.Get<SteamMetaDB>().EndingUnits); // 엔딩 뒤 도전으로 연 유닛
        return list.Distinct().ToList();
    }

    /// <summary>스팀 모드에서 가진 유닛 = 시작 6종 + 클리어한 판의 해금 유닛(UserNemoDB.HasNemo). 세이브가 바뀔 때만 다시 센다.</summary>
    private static HashSet<int> unlockedCache;
    private static int unlockedCacheStamp = -1;
    public static bool IsUnlocked(int nemoId)
    {
        if (!DatabaseCenter.IsRegistered(typeof(SteamCampaignDB))) return Array.IndexOf(StartUnits, nemoId) >= 0;
        var db = DatabaseCenter.Get<SteamCampaignDB>();
        int stamp = db.GetHashCode() * 31 + db.Runs.Count(r => r.clears > 0) * 31 + (DatabaseCenter.IsRegistered(typeof(SteamMetaDB)) ? DatabaseCenter.Get<SteamMetaDB>().EndingUnits.Count : 0);
        if (unlockedCache == null || stamp != unlockedCacheStamp)
        {
            unlockedCache = new HashSet<int>(UnlockedUnits(db));
            unlockedCacheStamp = stamp;
        }
        return unlockedCache.Contains(nemoId);
    }

    /// <summary>이번 판에 실제로 나간 유닛(숙련 판 수를 셀 때 씀).</summary>
    public static readonly List<int> LastRunDeck = new List<int>();

    /// <summary>캠페인 판에서 덱을 소환할 때(NamoDeckCreate.SpawnDeck) 부른다: 잠긴 유닛을 빼고 그 판의 덱 칸 수(3 · 4 · 5)까지만 남긴다.
    /// 캠페인 판이 아니면(GM fixture 포함) 그대로 돌려준다.</summary>
    public static int[] FilterDeck(UserDeckDB.DeckType deckType, UserDeckDB.DeckData deckData)
    {
        int[] keys = deckData.nemoPosition.Keys.ToArray();
        var run = SteamMode.Enabled ? Get(SteamDevRun.CurrentRunNo) : null;
        if (run == null) return keys;
        // 잠긴 유닛은 덱에서 빼고, 남은 게 없으면 해금된 유닛으로 자동 편성한다(모바일 세이브를 그대로 들고 온 경우).
        foreach (int k in keys) if (k != 0 && !IsUnlocked(k)) deckData.nemoPosition.Remove(k);
        if (!deckData.nemoPosition.Keys.Any(k => k != 0)) DatabaseCenter.Get<UserDeckDB>().ApplyAutoDeck(deckType);
        keys = deckData.nemoPosition.Keys.ToArray();
        var kept = keys.Where(k => k != 0 && IsUnlocked(k)).Take(run.deckSlots).ToArray();
        // 덱 칸을 넘는 유닛도 세이브 덱에서 뺀다(덱을 읽는 다른 코드 · 이벤트가 소환된 유닛과 같은 목록을 보게).
        foreach (int k in keys) if (Array.IndexOf(kept, k) < 0) deckData.nemoPosition.Remove(k);
        LastRunDeck.Clear();
        LastRunDeck.AddRange(kept);
        return kept;
    }

    /// <summary>방금 끝난 판. 판 결과 창(SteamResult)이 읽는다.</summary>
    public class End { public int runNo, grade, wave, waves; public SteamMission.Mode mode; public bool cleared; public int[] newUnits; }
    public static End LastEnd { get; private set; }

    /// <summary>판을 시작할 때(NormalStageSystem) 부른다. 개발용 판이면 끝날 때 결과를 세이브에 남긴다.</summary>
    public static void OnStageStart(NormalStageSystem stage, StageBattleWaveSystem battle)
    {
        int no = SteamDevRun.CurrentRunNo;
        if (no <= 0) return;
        if (SteamMode.Enabled) { SteamResume.BeginRun(); SteamMedals.Track(stage, no); SteamMetrics.BeginRun(stage, no); SteamMission.BeginRun(stage, battle); }
        stage.OnEndStageSubject.Take(1).Subscribe(_ =>
        {
            bool cleared = stage.ActIndex >= stage.GetActCount();
            var db = DatabaseCenter.Get<SteamCampaignDB>();
            bool campaign = SteamMission.Current == SteamMission.Mode.Campaign;
            var before = UnlockedUnits(db);
            if (SteamMode.Enabled)
            {
                // 숙련: 덱에 넣고 끝낸 판(클리어든 실패든) 수. 2판 → 숙련 2, 5판 → 숙련 3(설계 "유닛 숙련").
                var meta = DatabaseCenter.Get<SteamMetaDB>();
                foreach (int id in LastRunDeck) meta.AddUnitRun(id);
                SteamMedals.OnRunEnd(cleared, firstClear: campaign && cleared && !db.IsCleared(no));
            }
            bool first = campaign && cleared && !db.IsCleared(no);
            if (campaign) db.Record(no, cleared, Math.Min(stage.ActIndex, stage.GetActCount()));
            if (!SteamMode.Enabled) return;
            SteamMission.EndRun(stage, no, cleared);
            LastEnd = new End { runNo = no, grade = SteamMission.Grade, mode = SteamMission.Current, cleared = cleared, wave = Math.Min(stage.ActIndex, stage.GetActCount()), waves = stage.GetActCount(), newUnits = UnlockedUnits(db).Except(before).ToArray() };
            SteamResume.Clear();
            SteamMetrics.EndRun(cleared ? "clear" : "wipe");
            if (!first) return;
            foreach (int id in Get(no).unlockUnits) SteamMetrics.Unlock("unit", id);
            if (Get(no + 1) != null && Get(no + 1).region != Get(no).region) SteamMetrics.Unlock("region", Get(no + 1).region);
        });
    }
}
