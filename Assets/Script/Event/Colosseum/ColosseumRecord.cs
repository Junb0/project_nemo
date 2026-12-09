using System;
using UniRx;
using UnityEngine;

/// <summary>
/// 차원 콜로세움 개인 기록(세이브 키 "ColosseumRecord")과 랭킹 등록.
/// 랭킹은 기존 이벤트 랭킹 구조(SMEventStageRankSystem: 공용 테이블 SummerEventStage + 기간 리더보드)를 쓴다.
/// 주간 랭킹(그 주 최고 기록) 3회 + 최종 랭킹(이벤트 전체 최고 기록) 1회. 리더보드 UUID가 비어 있으면(콘솔 설정 전) 그 랭킹 등록은 건너뛴다.
/// </summary>
public static class ColosseumRecord
{
    [Serializable]
    public class SaveData
    {
        public int bestScore;
        public int bestKills;
        public int bestLap;
        public int playCount;
        /// <summary>주차별(0부터) 최고 점수.</summary>
        public int[] weekBest = new int[ColosseumConfig.WEEK_COUNT];
    }

    public const string SAVE_KEY = "ColosseumRecord";

    /// <summary>최고 기록이 바뀌면 새 점수를 알린다(이벤트 화면 갱신용).</summary>
    public static readonly Subject<int> OnBestChanged = new Subject<int>();
    /// <summary>한 판이 끝나 기록이 저장되면 알린다(일일 퀘스트·미션·패스 진행용). 인자: 점수, 격파 수, 바퀴.</summary>
    public static readonly Subject<(int score, int kills, int lap)> OnPlayFinished = new Subject<(int, int, int)>();

    private static readonly SMEventStageRankSystem[] weeklyRank = new SMEventStageRankSystem[ColosseumConfig.WEEK_COUNT];
    private static SMEventStageRankSystem finalRank;
    private static OutGameEventSystem eventPeriod;

    public static SaveData Data
    {
        get
        {
            var data = SaveDataManager.Instance.Get<SaveData>(SAVE_KEY);
            if (data.weekBest == null || data.weekBest.Length < ColosseumConfig.WEEK_COUNT)
            {
                var weekBest = new int[ColosseumConfig.WEEK_COUNT];
                if (data.weekBest != null) Array.Copy(data.weekBest, weekBest, Math.Min(data.weekBest.Length, weekBest.Length));
                data.weekBest = weekBest;
            }
            return data;
        }
    }

    private static OutGameEventSystem EventPeriod => eventPeriod ?? (eventPeriod = new OutGameEventSystem());

    public static bool IsEventActive => EventPeriod.IsEventActive(ColosseumConfig.EVENT_ID);
    public static DateTime EventStart => EventPeriod.GetEventStartTime(ColosseumConfig.EVENT_ID);

    /// <summary>지금이 몇 주차인지(0부터). 기간 밖이면 -1.</summary>
    public static int CurrentWeek
    {
        get
        {
            if (!IsEventActive) return -1;
            DateTime start = EventStart;
            int week = (int)((BackEndManager.Instance.GetCurrentServerTime() - start).TotalDays / 7);
            return Mathf.Clamp(week, 0, ColosseumConfig.WEEK_COUNT - 1);
        }
    }

    /// <summary>주차(0부터)의 주간 랭킹. UUID가 없으면 null.</summary>
    public static SMEventStageRankSystem WeeklyRank(int week)
    {
        if (week < 0 || week >= ColosseumConfig.WEEK_COUNT) return null;
        if (weeklyRank[week] == null && !string.IsNullOrEmpty(ColosseumConfig.WEEKLY_LEADERBOARD_KEYS[week]))
        {
            weeklyRank[week] = new SMEventStageRankSystem(ColosseumConfig.RANK_TABLE, ColosseumConfig.WEEKLY_LEADERBOARD_KEYS[week],
                ColosseumConfig.RANK_SAVE_VERSION_WEEK + week + 1, ColosseumConfig.WEEKLY_RANK_COLUMN);
        }
        return weeklyRank[week];
    }

    /// <summary>최종 랭킹. UUID가 없으면 null.</summary>
    public static SMEventStageRankSystem FinalRank
    {
        get
        {
            if (finalRank == null && !string.IsNullOrEmpty(ColosseumConfig.FINAL_LEADERBOARD_KEY))
            {
                finalRank = new SMEventStageRankSystem(ColosseumConfig.RANK_TABLE, ColosseumConfig.FINAL_LEADERBOARD_KEY,
                    ColosseumConfig.RANK_SAVE_VERSION_FINAL, ColosseumConfig.FINAL_RANK_COLUMN);
            }
            return finalRank;
        }
    }

    public static void Submit(int score, int kills, int lap)
    {
        SaveData data = Data;
        data.playCount++;
        bool best = score > data.bestScore;
        if (best)
        {
            data.bestScore = score;
            data.bestKills = kills;
            data.bestLap = lap;
        }
        int week = CurrentWeek;
        bool weekBest = week >= 0 && score > data.weekBest[week];
        if (weekBest) data.weekBest[week] = score;
        SaveDataManager.Instance.Save();
        if (best) OnBestChanged.OnNext(score);
        OnPlayFinished.OnNext((score, kills, lap));

        // 기간이 끝난 리더보드에 갱신하면 428이라 기간 안에서만 등록한다. 등록 함수가 서버 기록보다 낮으면 스스로 건너뛴다.
        if (week < 0) return;
        try
        {
            if (weekBest) WeeklyRank(week)?.RegistRank(score);
            if (best) FinalRank?.RegistRank(score);
        }
        catch (Exception e)
        {
            Debug.LogWarning("[Colosseum] 랭킹 등록 실패: " + e.Message);
        }
    }
}
