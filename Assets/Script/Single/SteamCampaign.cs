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
        public string region;
        public int waves;
        public int enterWorld;      // 개발용 진입 때 들어가는 라이브 월드(적 기본 스탯 · 이벤트 목록이 이 월드 1스테이지 것)
        public string themeKey;     // 배경 키(StageBackground/<키>)
        public int midBoss;         // 0이면 없음
        public int[] finalBosses;
        public int[] unlockUnits;   // 클리어하면 해금
        public int deckSlots;       // 이 판에서 쓰는 덱 칸
    }

    public static readonly int[] StartUnits = { 1001, 1002, 1003, 1004, 1006, 1024 }; // 파이터, 궁수, 마법사, 반달곰, 치유사, 거너

    public static readonly Run[] Runs =
    {
        new Run { no = 1, region = "초원", waves = 12, enterWorld = 1, themeKey = "1", midBoss = 0, finalBosses = new[] { 2001 }, unlockUnits = new[] { 1008, 1025, 1007 }, deckSlots = 3 },
        new Run { no = 2, region = "초원", waves = 15, enterWorld = 1, themeKey = "1", midBoss = 2002, finalBosses = new[] { 2007 }, unlockUnits = new[] { 1019, 1011, 1028, 1029 }, deckSlots = 4 },
        new Run { no = 3, region = "사막", waves = 15, enterWorld = 2, themeKey = "2", midBoss = 2010, finalBosses = new[] { 2011 }, unlockUnits = new[] { 1005, 1013, 1021 }, deckSlots = 5 },
        new Run { no = 4, region = "사막", waves = 16, enterWorld = 2, themeKey = "2", midBoss = 2004, finalBosses = new[] { 2012 }, unlockUnits = new[] { 1018, 1023, 1030, 1016, 1017 }, deckSlots = 5 },
        new Run { no = 5, region = "설원", waves = 17, enterWorld = 3, themeKey = "3", midBoss = 2013, finalBosses = new[] { 2014 }, unlockUnits = new[] { 1009, 1010, 1036 }, deckSlots = 5 },
        new Run { no = 6, region = "설원", waves = 18, enterWorld = 3, themeKey = "3", midBoss = 2005, finalBosses = new[] { 2003 }, unlockUnits = new[] { 1022, 1026, 1038, 1012, 1015 }, deckSlots = 5 },
        new Run { no = 7, region = "우주", waves = 18, enterWorld = 4, themeKey = "4", midBoss = 2008, finalBosses = new[] { 2015 }, unlockUnits = new[] { 1020, 1037, 1034 }, deckSlots = 5 },
        new Run { no = 8, region = "우주", waves = 20, enterWorld = 4, themeKey = "4", midBoss = 2006, finalBosses = new[] { 2009 }, unlockUnits = new[] { 1035, 1039, 1027 }, deckSlots = 5 },
        new Run { no = 9, region = "차원의 끝", waves = 20, enterWorld = 4, themeKey = "1000", midBoss = 3006, finalBosses = new[] { 2011, 2014, 2015 }, unlockUnits = new[] { 1040 }, deckSlots = 5 },
    };

    public static Run Get(int no) => no >= 1 && no <= Runs.Length ? Runs[no - 1] : null;

    public static string FileName(int no) => "steam_run_" + no;

    /// <summary>클리어 기록으로 해금된 유닛(시작 유닛 포함).</summary>
    public static List<int> UnlockedUnits(SteamCampaignDB db)
    {
        var list = new List<int>(StartUnits);
        foreach (var run in Runs)
            if (db.IsCleared(run.no)) list.AddRange(run.unlockUnits);
        return list.Distinct().ToList();
    }

    /// <summary>판을 시작할 때(NormalStageSystem) 부른다. 개발용 판이면 끝날 때 결과를 세이브에 남긴다.</summary>
    public static void OnStageStart(NormalStageSystem stage)
    {
        int no = SteamDevRun.CurrentRunNo;
        if (no <= 0) return;
        if (SteamMode.Enabled) SteamMedals.Track(stage, no);
        stage.OnEndStageSubject.Take(1).Subscribe(_ =>
        {
            bool cleared = stage.ActIndex >= stage.GetActCount();
            var db = DatabaseCenter.Get<SteamCampaignDB>();
            if (SteamMode.Enabled) SteamMedals.OnRunEnd(cleared, firstClear: cleared && !db.IsCleared(no));
            db.Record(no, cleared, Math.Min(stage.ActIndex, stage.GetActCount()));
        });
    }
}
