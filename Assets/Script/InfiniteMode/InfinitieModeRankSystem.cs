using System;
using System.Collections.Generic;
using UniRx;

public class InfinitieModeRankSystem
{
    // 백엔드 콘솔에서 발급받은 랭킹 UUID로 교체 필요
    public const string RANK_UUID_EASY   = "019e7d8d-e443-7d98-bc37-4abef82f2e35";
    public const string RANK_UUID_NORMAL = "019e7d8e-20b6-7157-a97f-835895e43677";
    public const string RANK_UUID_HARD   = "019e7d96-b6ea-7401-84e4-2e8a4b773ce9";

    private const string TABLE_NAME = "InfinityMode";

    [System.Serializable]
    public class SaveData
    {
        public Dictionary<InfinitieModeSystem.InfiniteModeDifficulty, int>  bestWave
            = new Dictionary<InfinitieModeSystem.InfiniteModeDifficulty, int>();
        public Dictionary<InfinitieModeSystem.InfiniteModeDifficulty, int>  bestScore
            = new Dictionary<InfinitieModeSystem.InfiniteModeDifficulty, int>();
        public Dictionary<InfinitieModeSystem.InfiniteModeDifficulty, long> bestResult
            = new Dictionary<InfinitieModeSystem.InfiniteModeDifficulty, long>();
    }

    private SaveData saveData;

    public Subject<Unit> OnRankDataLoad = new Subject<Unit>();
    private List<RankDB.RankData> rankData = new List<RankDB.RankData>();
    private RankDB.RankData myRankData;
    private List<int> rankScores = new List<int>();
    private int myRankScore;

    public InfinitieModeRankSystem(InfinitieModeSystem infinitieModeSystem, PeriodicResetHandler periodicResetHandler)
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("InfiRankData");

        foreach (InfinitieModeSystem.InfiniteModeDifficulty diff in Enum.GetValues(typeof(InfinitieModeSystem.InfiniteModeDifficulty)))
        {
            if (!saveData.bestWave.ContainsKey(diff))   saveData.bestWave[diff]   = 0;
            if (!saveData.bestScore.ContainsKey(diff))  saveData.bestScore[diff]  = 0;
            if (!saveData.bestResult.ContainsKey(diff)) saveData.bestResult[diff] = 0L;
        }

        infinitieModeSystem.ScoreChanged += OnScoreChanged;
        periodicResetHandler.AddResetCallback(ResetPeriod.Weekly, "InfinitieModeRankWeeklyReset", OnWeeklyReset);

        //test
        // RankSave(InfinitieModeSystem.InfiniteModeDifficulty.Hard, 59, 3456);
        // RankSave(InfinitieModeSystem.InfiniteModeDifficulty.Easy, 55, 4567);
        // RankSave(InfinitieModeSystem.InfiniteModeDifficulty.Normal, 55, 5678);
    }

    private void OnScoreChanged(InfinitieModeSystem.InfiniteModeDifficulty difficulty, int wave, int score)
    {
        RankSave(difficulty, wave, score);
    }

    private void OnWeeklyReset()
    {
        foreach (InfinitieModeSystem.InfiniteModeDifficulty diff in Enum.GetValues(typeof(InfinitieModeSystem.InfiniteModeDifficulty)))
        {
            saveData.bestWave[diff]   = 0;
            saveData.bestScore[diff]  = 0;
            saveData.bestResult[diff] = 0L;
        }
    }

    public void UpdateRank(InfinitieModeSystem.InfiniteModeDifficulty difficulty)
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }

    public List<RankDB.RankData> GetRankData() => rankData;
    public RankDB.RankData GetMyRankData() => myRankData ?? new RankDB.RankData(0, "", 0, "");
    public List<int> GetRankScores() => rankScores;
    public int GetMyRankScore() => myRankScore;

    public int GetTableScore(InfinitieModeSystem.InfiniteModeDifficulty difficulty, string indate, string ownerIndate)
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return default;
    }

    public void RankSave(InfinitieModeSystem.InfiniteModeDifficulty difficulty, int wave, int score)
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }

    private string GetDifficultyPrefix(InfinitieModeSystem.InfiniteModeDifficulty difficulty)
    {
        switch (difficulty)
        {
            case InfinitieModeSystem.InfiniteModeDifficulty.Easy:   return "easy";
            case InfinitieModeSystem.InfiniteModeDifficulty.Normal: return "normal";
            case InfinitieModeSystem.InfiniteModeDifficulty.Hard:   return "hard";
            default: return "easy";
        }
    }

    private string GetRankUUID(InfinitieModeSystem.InfiniteModeDifficulty difficulty)
    {
        switch (difficulty)
        {
            case InfinitieModeSystem.InfiniteModeDifficulty.Easy:   return RANK_UUID_EASY;
            case InfinitieModeSystem.InfiniteModeDifficulty.Normal: return RANK_UUID_NORMAL;
            case InfinitieModeSystem.InfiniteModeDifficulty.Hard:   return RANK_UUID_HARD;
            default: return RANK_UUID_EASY;
        }
    }

    public bool HasAnyRankRegisteredThisWeek()
    {
        foreach (InfinitieModeSystem.InfiniteModeDifficulty diff in Enum.GetValues(typeof(InfinitieModeSystem.InfiniteModeDifficulty)))
        {
            if (saveData.bestWave.TryGetValue(diff, out int wave) && wave > 0)
                return true;
        }
        return false;
    }
}
