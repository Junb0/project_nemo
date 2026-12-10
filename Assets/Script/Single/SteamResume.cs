using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using UnityEngine;

// 스팀판 판 중간 이어하기(docs/steam/PLAN.md 4-8, decisions.md 34). 모바일의 이어하기(PrograssSaveLoad)와 따로 돈다.
// 저장: 3웨이브마다, 웨이브가 끝나고 다음 유닛을 소환하기 직전(NormalStageSystem.StageNextWave). 게임을 끄면 마지막 저장 자리부터 이어 한다.
// 복원: 판을 바꾼 행동(속성 레벨업 · 축복 · 유물)을 일어난 순서대로 다시 실행해 구독 · 코루틴을 되살리고,
//       그동안 쌓인 수치는 버리고 저장해 둔 값으로 덮어쓴다. 그래서 축복의 1회성 효과가 두 번 들어가지 않는다.
//       다시 실행하는 동안(Restoring)은 훈장 · 도감 · 임무 · 축복 연출을 막는다. 다른 행동이 부른 행동도 기록에 따로 있으므로 다시 실행 중에는 막는다.
public static class SteamResume
{
    public const string SAVE_KEY = "SteamRun";
    public const int EVERY = 3;
    private const int VERSION = 1; // 저장 내용이 달라지면 올린다. 다른 버전의 저장은 버린다

    public enum Act { Trait, Blessing, Artifact }

    public class DeckUnit { public int id, x, y; }

    public class Snapshot
    {
        public int version;
        public int runNo, mode, grade;
        public int act;                    // 다음에 시작할 웨이브(0부터)
        public int initSeed, seed, count;  // 판 시드(웨이브 · 이벤트를 똑같이 만든다), 지금 시드와 쓴 횟수(보상이 바뀌지 않는다)
        public bool usedRevive;
        public List<DeckUnit> deck;
        public List<int[]> log;            // { Act, id, 유물 칸, 인챈트 }
        public NemoStageStatGetter.RunStats stats;
        public Dictionary<int, float>[] keywords, keywordMultiply;
        public Dictionary<string, float> special;
        public Dictionary<int, Dictionary<string, float>> blessingFields; // 축복이 안에 들고 있는 숫자
        public int blessingReload, artifactReload;
        public SteamMission.Counters mission;
        public float medalBonus, medalPending;
        public int medalEarned, eventSuccess;
    }

    public class SaveData
    {
        public Snapshot run;   // 없으면 하던 판이 없다
        public int paid;       // 하던 판에서 실제로 지급한 훈장. 저장 뒤에 번 것을 이어하기로 또 받지 않게 한다
    }

    private static SaveData Db => SaveDataManager.Instance.Get<SaveData>(SAVE_KEY);

    private static readonly List<int[]> log = new List<int[]>();
    private static bool active, allow;
    private static int initSeed;

    /// <summary>로비에서 이어하기를 골라 판에 들어가는 중.</summary>
    public static bool Pending { get; private set; }
    /// <summary>행동을 다시 실행하는 중. 훈장 · 도감 · 임무 · 연출은 이때 아무것도 하지 않는다.</summary>
    public static bool Restoring { get; private set; }

    /// <summary>하던 판. 없거나 쓸 수 없는 저장이면 null.</summary>
    public static Snapshot Saved
    {
        get
        {
            if (!SteamMode.Enabled) return null;
            var s = Db.run;
            return s != null && s.version == VERSION && SteamCampaign.Get(s.runNo) != null && s.deck != null && s.deck.Count > 0 ? s : null;
        }
    }

    public static void Clear()
    {
        active = false;
        Pending = false;
        if (!SteamMode.Enabled || Db.run == null) return;
        Db.run = null;
        Db.paid = 0;
        SaveDataManager.Instance.Save();
    }

    /// <summary>로비에서 이어하기를 고를 때. 판 번호 · 모드 · 등급 · 덱을 되돌린다.</summary>
    public static void Prepare()
    {
        var s = Saved;
        SteamMission.Selected = (SteamMission.Mode)s.mode;
        SteamMission.SelectedGrade = s.grade;
        var decks = DatabaseCenter.Get<UserDeckDB>();
        decks.ApplyDeck(decks.GetCurrentStageDeckType(), s.deck.ToDictionary(u => u.id, u => new Vector2Int(u.x, u.y)));
        Pending = true;
    }

    /// <summary>판 시드를 정한 뒤, 웨이브를 만들기 전(NormalStageSystem.AwakeInit).</summary>
    public static void ApplySeed()
    {
        if (Pending) StageSeedSystem.SetSeed(Saved.initSeed, 0);
        initSeed = StageSeedSystem.GetSeed();
    }

    /// <summary>판 시작(SteamCampaign.OnStageStart). 새 판이면 남아 있던 저장을 지운다.</summary>
    public static void BeginRun()
    {
        log.Clear();
        if (!Pending) Clear();
        active = true;
    }

    /// <summary>판을 바꾸는 행동 세 곳(LevelUp · UseBlessing · AddArtifact)이 실행 직전에 부른다. false면 실행하지 않는다.</summary>
    public static bool Record(Act act, int id, int pos = 0, int enchant = 0)
    {
        if (Restoring)
        {
            if (!allow) return false;
            allow = false;
            return true;
        }
        if (active) log.Add(new[] { (int)act, id, pos, enchant });
        return true;
    }

    // ---------- 저장 ----------
    public static void Save(NormalStageSystem stage)
    {
        if (!active || stage.ActIndex % EVERY != 0) return;
        var decks = DatabaseCenter.Get<UserDeckDB>();
        var s = new Snapshot
        {
            version = VERSION, runNo = SteamDevRun.CurrentRunNo, mode = (int)SteamMission.Current, grade = SteamMission.Grade, act = stage.ActIndex,
            initSeed = initSeed, seed = StageSeedSystem.GetSeed(), count = StageSeedSystem.GetCount(), usedRevive = stage.isRevive,
            deck = decks.GetDeckData(decks.GetCurrentStageDeckType()).nemoPosition.Select(p => new DeckUnit { id = p.Key, x = p.Value.x, y = p.Value.y }).ToList(),
            log = log,
            stats = NemoStageStatGetter.SaveRun(),
            keywords = NemoOtherStat.otherStats.Select(o => o.stats.Where(v => v.Value != 0).ToDictionary(v => (int)v.Key, v => v.Value)).ToArray(),
            keywordMultiply = NemoOtherStat.otherStats.Select(o => o.stasMultiply.Where(v => v.Value != 1).ToDictionary(v => (int)v.Key, v => v.Value)).ToArray(),
            special = Read(typeof(StageSpecialStat), null),
            blessingFields = StageBinder.stageBlessingController.SelectBlendingList.Distinct().ToDictionary(id => id, id => Read(StageBinder.stageBlessingController.StageBlessingDic[id].GetType(), StageBinder.stageBlessingController.StageBlessingDic[id])),
            blessingReload = stage.stageReload.GetBlessingReloadCount(), artifactReload = stage.stageReload.GetArtifactReloadCount(),
            mission = SteamMission.SaveRun(),
            medalBonus = SteamMedals.RunBattleBonus, medalPending = SteamMedals.Pending, medalEarned = SteamMedals.RunEarned,
            eventSuccess = DatabaseCenter.Get<SteamMetaDB>().EventSuccess,
        };
        // 세이브 파일은 조금 뒤에 써지므로 판이 이어지며 바뀌는 목록을 물고 있지 않게 복사해 둔다.
        Db.run = JsonConvert.DeserializeObject<Snapshot>(JsonConvert.SerializeObject(s));
        Db.paid = SteamMedals.Paid;
        SaveDataManager.Instance.Save();
        Debug.Log($"[SteamResume] 저장: {s.runNo}판 {s.act + 1}웨이브 앞, 행동 {log.Count}개");
    }

    /// <summary>훈장을 지급할 때마다(SteamMedals). permanent: 도감 훈장처럼 이어하기로 되돌아가지 않는 것.</summary>
    public static void OnMedalPaid(int amount, int paid, bool permanent)
    {
        if (!active || Db.run == null) return;
        Db.paid = paid;
        if (permanent) Db.run.medalEarned += amount;
    }

    // ---------- 복원 ----------
    /// <summary>판 씬이 다 뜬 뒤(NormalStageSystem.Start). 끝나면 저장한 웨이브를 시작한다.</summary>
    public static void Restore(NormalStageSystem stage) => stage.StartCoroutine(Run(stage));

    private static IEnumerator Run(NormalStageSystem stage)
    {
        yield return null; // 다른 화면들의 Start(구독)가 끝난 다음
        var s = Saved;
        NemoStageStatGetter.LoadArtifactMax(s.stats); // 유물 칸 표시가 다시 실행하는 동안 맞게 나오게
        Restoring = true;
        foreach (var a in s.log)
        {
            allow = true;
            try
            {
                switch ((Act)a[0])
                {
                    case Act.Trait: StageBinder.stageTraitController.LevelUp(a[1]); break;
                    case Act.Blessing: StageBinder.stageBlessingController.UseBlessing(a[1]); break;
                    case Act.Artifact: NemoStageStatGetter.AddArtifact(a[2], a[1], (EnchantType)a[3]); break;
                }
            }
            catch (Exception e) { Debug.LogException(e); }
        }
        allow = false;
        // 키워드끼리 물린 유물(613 독 → 화상, 616 화상 → 보호막)이 안에 들고 있는 값까지 맞도록, 저장값을 넣고 알리기를 몇 번 한다.
        for (int i = 0; i < 3; i++)
        {
            LoadKeywords(s);
            for (int p = 0; p < NemoOtherStat.NemoDeckCount; p++) NemoOtherStat.OnChangeOtherStat[p].OnNext(NemoOtherStat.GetKeywordList(p));
        }
        LoadKeywords(s);
        foreach (var b in s.blessingFields) Write(StageBinder.stageBlessingController.StageBlessingDic[b.Key].GetType(), StageBinder.stageBlessingController.StageBlessingDic[b.Key], b.Value);
        Write(typeof(StageSpecialStat), null, s.special);
        NemoStageStatGetter.LoadRun(s.stats);
        Restoring = false;

        log.AddRange(s.log);
        stage.isRevive = s.usedRevive;
        stage.stageReload.SetBlessingReloadCount(s.blessingReload);
        stage.stageReload.SetArtifactReloadCount(s.artifactReload);
        SteamMission.LoadRun(s.mission);
        SteamMedals.LoadRun(s.medalBonus, s.medalPending, s.medalEarned, Db.paid);
        DatabaseCenter.Get<SteamMetaDB>().SetEventSuccess(s.eventSuccess);
        StageSeedSystem.SetSeed(s.seed, s.count);
        Pending = false;
        Debug.Log($"[SteamResume] 이어하기: {s.runNo}판 {s.act + 1}웨이브부터, 행동 {s.log.Count}개");
        stage.StartSavedWave();
    }

    private static void LoadKeywords(Snapshot s)
    {
        for (int p = 0; p < NemoOtherStat.otherStats.Count; p++)
        {
            var o = NemoOtherStat.otherStats[p];
            foreach (NamoStat.StatType t in Enum.GetValues(typeof(NamoStat.StatType)))
            {
                o.stats[t] = s.keywords[p].TryGetValue((int)t, out float v) ? v : 0;
                o.stasMultiply[t] = s.keywordMultiply[p].TryGetValue((int)t, out float m) ? m : 1;
            }
        }
    }

    // 숫자 필드(int · float · bool)만 이름으로 읽고 쓴다. target이 null이면 static 필드.
    private static IEnumerable<FieldInfo> Numbers(Type type, object target) =>
        type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly | (target == null ? BindingFlags.Static : BindingFlags.Instance))
            .Where(f => !f.IsInitOnly && !f.IsLiteral && (f.FieldType == typeof(int) || f.FieldType == typeof(float) || f.FieldType == typeof(bool)));
    private static Dictionary<string, float> Read(Type type, object target) => Numbers(type, target).ToDictionary(f => f.Name, f => Convert.ToSingle(f.GetValue(target)));
    private static void Write(Type type, object target, Dictionary<string, float> values)
    {
        foreach (var f in Numbers(type, target))
            if (values.TryGetValue(f.Name, out float v)) f.SetValue(target, Convert.ChangeType(v, f.FieldType));
    }

    /// <summary>테스트용: 지금 판의 수치를 한 줄로. 저장 전과 이어한 뒤를 견준다.</summary>
    public static string Describe(NormalStageSystem stage)
    {
        var decks = DatabaseCenter.Get<UserDeckDB>();
        return JsonConvert.SerializeObject(new
        {
            run = SteamDevRun.CurrentRunNo, mode = SteamMission.Current.ToString(), grade = SteamMission.Grade, act = stage.ActIndex, revive = stage.isRevive,
            waves = string.Join(",", stage.Waves.Select(w => w is EventWave e ? "e" + string.Join("/", e.events.Select(x => x.id)) : w.GetType().Name.Substring(0, 2))),
            deck = decks.GetDeckData(decks.GetCurrentStageDeckType()).nemoPosition.Select(p => $"{p.Key}:{p.Value.x},{p.Value.y}"),
            stats = NemoStageStatGetter.SaveRun(),
            keywords = NemoOtherStat.otherStats.Select((o, p) => string.Join(" ", NemoOtherStat.GetKeywordList(p).Select(k => k.keyword + "=" + k.level))),
            artifacts = Enumerable.Range(0, NemoOtherStat.NemoDeckCount).Select(p => string.Join(" ", NemoStageStatGetter.GetArtifactList(p).Select(a => a.id + "/" + (int)a.enchantType))),
            blessings = StageBinder.stageBlessingController.SelectBlendingList.OrderBy(b => b),
            traits = StageBinder.stageTraitController.GetLevels().Where(t => t.Value > 0),
            special = Read(typeof(StageSpecialStat), null),
            seed = StageSeedSystem.GetSeed() + "/" + StageSeedSystem.GetCount(),
            mission = SteamMission.SaveRun(), medals = SteamMedals.RunEarned,
        });
    }
}
