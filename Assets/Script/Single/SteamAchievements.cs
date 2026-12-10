using System;
using System.Collections.Generic;
using System.Linq;

// 스팀 업적 40개의 이름과 조건(docs/steam/PLAN.md 3-4, 초안). 조건은 모두 세이브 값으로 판단하므로
// 스팀 없이 하다가 나중에 켜도, 업적을 뒤에 추가해도 빠진 것이 그때 한꺼번에 열린다. 세이브에는 아무것도 새로 적지 않는다.
// 원정 등급 · 엔딩 뒤 유닛은 기능이 아직 없어 자리(id)만 있고 열리지 않는다.
public static class SteamAchievements
{
    public class Achievement
    {
        public string id;              // Steamworks 사이트에 같은 이름으로 만든다
        public Func<bool> done;        // null이면 아직 없는 기능
    }

    // 설계 "엔딩 후 유닛 11종": 악마 · 코코넛 · 수박검사 · 관우 · 신성거너 · 전격법사 · 조자룡 · 환영술사 · 브로커 · 빙결정령 · 보석술사
    public static readonly int[] EndingUnits = { 1014, 1031, 1032, 1033, 1041, 1042, 1043, 1044, 1045, 1046, 1048 };

    private static List<Achievement> all;
    public static List<Achievement> All => all ?? (all = Build());

    private static List<Achievement> Build()
    {
        var list = new List<Achievement>();
        void Add(string id, Func<bool> done) => list.Add(new Achievement { id = id, done = done });
        bool Cleared(int no) => DatabaseCenter.Get<SteamCampaignDB>().IsCleared(no);

        foreach (var r in SteamCampaign.Runs) { int no = r.no; Add($"RUN_{no}", () => Cleared(no)); }
        // 지역은 그 지역의 판을 모두 깼을 때. 마지막 지역(차원의 끝)은 9판 하나라 RUN_9와 같아서 뺐다.
        foreach (var g in SteamCampaign.Runs.GroupBy(r => r.themeKey))
        {
            if (g.Count() < 2) continue;
            var runs = g.Select(r => r.no).ToArray();
            Add($"REGION_{g.Key}", () => runs.All(Cleared));
        }
        for (int i = 1; i <= 10; i++) Add($"GRADE_{i}", null);
        foreach (int id in EndingUnits) Add($"UNIT_{id}", null);

        SteamMetaDB Meta() => DatabaseCenter.Get<SteamMetaDB>();
        int Masters() => CampaignUnits().Count(id => SteamMeta.Mastery(id) >= 3);
        Add("CODEX_50", () => Meta().CodexCount >= 50);
        Add("CODEX_100", () => Meta().CodexCount >= 100);
        Add("MASTERY_FIRST", () => Masters() >= 1);
        Add("MASTERY_10", () => Masters() >= 10);
        Add("LAB_ALL", LabComplete);
        Add("MEDALS_1000", () => Meta().MedalsEarnedTotal >= 1000);
        return list;
    }

    private static IEnumerable<int> CampaignUnits() => SteamCampaign.UnlockedUnits(DatabaseCenter.Get<SteamCampaignDB>());

    private static bool LabComplete()
    {
        var info = DatabaseCenter.Get<LabTreeInfoDatabase>();
        var db = DatabaseCenter.Get<LabTreeDB>();
        return info.GetLapTreeIds().All(id => db.GetLabTreeLevel(id) >= info.GetLabTreeInfo(id).labTreeMaxLevel);
    }

    /// <summary>지금 세이브로 열려 있어야 하는 업적.</summary>
    public static List<string> Earned() => All.Where(a => a.done != null && a.done()).Select(a => a.id).ToList();
}
