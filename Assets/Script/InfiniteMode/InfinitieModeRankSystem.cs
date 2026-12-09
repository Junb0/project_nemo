using System;
using System.Collections.Generic;
using BackEnd;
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
        if (OfflineMode.Enabled) return;
        rankData = new List<RankDB.RankData>();
        rankScores = new List<int>();
        string uuid = GetRankUUID(difficulty);
        string prefix = GetDifficultyPrefix(difficulty);

        SendQueue.Enqueue(Backend.URank.User.GetRankList, uuid, 50, bro =>
        {
            if (bro.IsSuccess())
            {
                var rankList = bro.Rows();
                for (int i = 0; i < rankList.Count; i++)
                {
                    rankData.Add(new RankDB.RankData(
                        i + 1,
                        rankList[i]["nickname"]["S"].ToString(),
                        long.Parse(rankList[i]["score"]["N"].ToString()),
                        rankList[i]["gamerInDate"]["S"].ToString()
                    ));
                    try { 
                        
                        // var aaa = Backend.GameData.GetV2(TABLE_NAME,  rankList[i]["gamerInDate"]["S"].ToString(),
                        //     Backend.UserInDate);
                        // if (bro.IsSuccess() && bro.Rows().Count > 0)
                        // {
                        //     LitJson.JsonData gameDataListJson = bro.GetFlattenJSON()["row"];
                        //     if(gameDataListJson.Count <= 0)
                        //     {
                        //         rankScores.Add(0);
                        //     }
                        //     string scoreStr = gameDataListJson[$"{prefix}_score"].ToString();
                        //     if (int.TryParse(scoreStr, out int score))
                        //     {
                        //         rankScores.Add(score);
                        //     }
                        // }
                        rankScores.Add(int.Parse(rankList[i][$"{prefix}_score"]["N"].ToString())); 
                        
                        
                        }
                    catch { rankScores.Add(0); }
                }
            }

            myRankScore = 0;
            var myBro = Backend.URank.User.GetMyRank(uuid);
            if (myBro.IsSuccess() && myBro.Rows().Count > 0)
            {
                myRankData = new RankDB.RankData(
                    int.Parse(myBro.Rows()[0]["rank"]["N"].ToString()),
                    myBro.Rows()[0]["nickname"]["S"].ToString(),
                    long.Parse(myBro.Rows()[0]["score"]["N"].ToString()),
                    myBro.Rows()[0]["gamerInDate"]["S"].ToString()
                );
                try { myRankScore = int.Parse(myBro.Rows()[0][$"{prefix}_score"]["N"].ToString()); }
                catch { myRankScore = 0; }
            }
            else
            {
                myRankData = new RankDB.RankData(0, "", 0, "");
            }

            OnRankDataLoad.OnNext(Unit.Default);
        });
    }

    public List<RankDB.RankData> GetRankData() => rankData;
    public RankDB.RankData GetMyRankData() => myRankData ?? new RankDB.RankData(0, "", 0, "");
    public List<int> GetRankScores() => rankScores;
    public int GetMyRankScore() => myRankScore;

    public int GetTableScore(InfinitieModeSystem.InfiniteModeDifficulty difficulty, string indate, string ownerIndate)
    {
        if (OfflineMode.Enabled) return default;
        string prefix = GetDifficultyPrefix(difficulty);
        var bro = Backend.GameData.GetV2(TABLE_NAME, indate, ownerIndate);
        if (bro.IsSuccess() && bro.Rows().Count > 0)
        {
            LitJson.JsonData gameDataListJson = bro.GetFlattenJSON()["row"];
            if(gameDataListJson.Count <= 0)
            {
                return 0;
            }
            string scoreStr = gameDataListJson[$"{prefix}_score"].ToString();
            if (int.TryParse(scoreStr, out int score))
            {
                return score;
            }
        }
        return 0;
    }

    public void RankSave(InfinitieModeSystem.InfiniteModeDifficulty difficulty, int wave, int score)
    {
        if (OfflineMode.Enabled) return;
        long prevResult = saveData.bestResult[difficulty];
        long newResult  = (long)wave * 10_000_000L + score;
        if (newResult <= prevResult) return;

        saveData.bestWave[difficulty]   = wave;
        saveData.bestScore[difficulty]  = score;
        saveData.bestResult[difficulty] = newResult;

        string prefix = GetDifficultyPrefix(difficulty);

        Param param = new Param();
        param.Add("easy_result",   prefix == "easy"   ? newResult : 0L);
        param.Add("normal_result", prefix == "normal" ? newResult : 0L);
        param.Add("hard_result",   prefix == "hard"   ? newResult : 0L);
        // param.Add($"{prefix}_wave",   wave);
        // param.Add($"{prefix}_score",  score);

        string rowIndate = string.Empty;
        var bro = Backend.GameData.Get(TABLE_NAME, new Where());
        if (!bro.IsSuccess()) return;

        if (bro.FlattenRows().Count > 0)
        {
            rowIndate = bro.FlattenRows()[0]["inDate"].ToString();
        }
        else
        {
            var bro2 = Backend.GameData.Insert(TABLE_NAME, param);
            if (!bro2.IsSuccess()) return;
            rowIndate = bro2.GetInDate();
        }

        Backend.URank.User.UpdateUserScore(GetRankUUID(difficulty), TABLE_NAME, rowIndate, param);

        Param logParam = new Param();
        logParam.Add("difficulty", difficulty.ToString());
        logParam.Add("wave", wave);
        logParam.Add("score", score);
        OfflineGameLog.InsertLogV2("infinite_mode_rank", logParam);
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
