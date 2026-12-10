using System;
using System.Collections.Generic;

// 스팀판 판 바깥 메타 성장(docs/steam/PLAN.md 2-9, 설계 문서 "판 바깥 메타 성장"). SteamMode.Enabled일 때만 쓴다.
// - 기본 능력치: 레벨 · 등급 · 장비 · 보물 · 마을 · 잠재 대신 모든 유닛을 레벨 30 · 등급 3 · 장비 없음으로 고정.
// - 숙련 1~3: 덱에 넣고 끝낸 판 수(2판 → 2, 5판 → 3). 스킬 계수 a → b → c(라이브 등급 3 → 4 → 5와 같다), 공격력 · 체력 +10%씩.
public static class SteamMeta
{
    public const int BASE_LEVEL = 30;
    public const int STAT_GRADE = 3;          // 스탯용 등급(배율 1.4, 추가 체력 1500 · 공격 36). 스킬 2 · 3이 모두 열리는 첫 등급.
    public static readonly int[] MASTERY_RUNS = { 0, 2, 5 }; // 숙련 1 · 2 · 3이 되는 판 수
    public const float MASTERY_STAT_PERCENT = 10f;

    private static SteamMetaDB Db => DatabaseCenter.IsRegistered(typeof(SteamMetaDB)) ? DatabaseCenter.Get<SteamMetaDB>() : null;

    public static int Mastery(int nemoId)
    {
        int runs = Db?.GetUnitRuns(nemoId) ?? 0;
        int m = 1;
        for (int i = 1; i < MASTERY_RUNS.Length; i++) if (runs >= MASTERY_RUNS[i]) m = i + 1;
        return m;
    }

    /// <summary>전투 코드가 보는 등급(스킬 계수 · 스킬 2 · 3 해금). 숙련 1 → 3, 2 → 4, 3 → 5.</summary>
    public static int SkillGrade(int nemoId) => 2 + Mastery(nemoId);

    /// <summary>숙련 보너스(아웃게임 % 합에 더한다).</summary>
    public static Dictionary<OutGameValueDatabase.OutGameValueType, float> MasteryStat(int nemoId)
    {
        float p = (Mastery(nemoId) - 1) * MASTERY_STAT_PERCENT;
        return new Dictionary<OutGameValueDatabase.OutGameValueType, float>
        {
            { OutGameValueDatabase.OutGameValueType.AttackPower, p },
            { OutGameValueDatabase.OutGameValueType.MaxHp, p },
        };
    }

    public const int CODEX_STEP = 10, CODEX_MEDALS = 10, CODEX_STAT_PERCENT = 1;

    /// <summary>유물 도감 보너스: 10종마다 공 · 체 +1%(설계 "유물 도감").</summary>
    public static Dictionary<OutGameValueDatabase.OutGameValueType, float> CodexStat()
    {
        int steps = (Db?.CodexCount ?? 0) / CODEX_STEP;
        return new Dictionary<OutGameValueDatabase.OutGameValueType, float>
        {
            { OutGameValueDatabase.OutGameValueType.AttackPowerAndMaxHP, steps * CODEX_STAT_PERCENT },
        };
    }

    /// <summary>유물을 처음 얻으면 도감에 올린다. 10종째마다 훈장 10(NemoStageStatGetter.AddArtifact).</summary>
    public static void RecordArtifact(int artifactId)
    {
        var db = Db;
        if (!SteamMode.Enabled || db == null || artifactId <= 0) return;
        if (!db.AddCodex(artifactId)) return;
        SteamMetrics.Unlock("artifact", artifactId);
        if (db.CodexCount % CODEX_STEP == 0) SteamMedals.GrantCodex(CODEX_MEDALS);
        db.Save();
    }
}

// 스팀판 메타 세이브(세이브 키 "SteamMeta"). 원정 훈장, 연구소 노드 레벨, 유닛별 끝낸 판 수(숙련).
public class SteamMetaDB : Database
{
    public const string SAVE_KEY = "SteamMeta";

    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public int medals;
        public int medalsEarnedTotal;
        public Dictionary<int, int> labLevels = new Dictionary<int, int>();
        public Dictionary<int, int> unitRuns = new Dictionary<int, int>();
        public List<int> artifactCodex = new List<int>();
        public List<string> guides = new List<string>(); // 본 첫 판 안내(SteamTutorial)
    }

    private readonly SaveData saveData;

    public SteamMetaDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>(SAVE_KEY);
        if (saveData.labLevels == null) saveData.labLevels = new Dictionary<int, int>();
        if (saveData.unitRuns == null) saveData.unitRuns = new Dictionary<int, int>();
        if (saveData.artifactCodex == null) saveData.artifactCodex = new List<int>();
        if (saveData.guides == null) saveData.guides = new List<string>();
    }

    public int CodexCount => saveData.artifactCodex.Count;
    public bool HasCodex(int artifactId) => saveData.artifactCodex.Contains(artifactId);
    public bool AddCodex(int artifactId)
    {
        if (saveData.artifactCodex.Contains(artifactId)) return false;
        saveData.artifactCodex.Add(artifactId);
        return true;
    }

    public bool HasSeenGuide(string name) => saveData.guides.Contains(name);
    public void SetSeenGuide(string name) { if (!HasSeenGuide(name)) saveData.guides.Add(name); }

    public int Medals => saveData.medals;
    public int MedalsEarnedTotal => saveData.medalsEarnedTotal;

    public void AddMedals(int amount)
    {
        saveData.medals += amount;
        if (amount > 0) saveData.medalsEarnedTotal += amount;
    }

    public bool SpendMedals(int amount)
    {
        if (saveData.medals < amount) return false;
        saveData.medals -= amount;
        return true;
    }

    public int GetLabLevel(int nodeId) => saveData.labLevels.TryGetValue(nodeId, out int v) ? v : 0;
    public void SetLabLevel(int nodeId, int level) => saveData.labLevels[nodeId] = level;

    public int GetUnitRuns(int nemoId) => saveData.unitRuns.TryGetValue(nemoId, out int v) ? v : 0;
    public void AddUnitRun(int nemoId) => saveData.unitRuns[nemoId] = GetUnitRuns(nemoId) + 1;

    public void Save() => SaveDataManager.Instance.Save();
}
