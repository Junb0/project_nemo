using UnityEngine;
using BackEnd;
using System;
using System.Numerics;
using UniRx;
using System.Collections.Generic;
public class NemoLandQuizSystem
{
    [System.Serializable]
    public enum RankType
    {
        Total,
        Daily
    }
    [System.Serializable]
    public class QuizSaveData
    {
        public int todayCoin = 0;
        public BigInteger score = 0;
        public BigInteger scoreDaily = 0;

        public BigInteger GetScore(RankType rankType)
        {
            switch(rankType)
            {
                case RankType.Total:
                    return score;
                case RankType.Daily:
                    return scoreDaily;
                default:
                    return 0;
            }
        }
        public void SetScore(RankType rankType, BigInteger value)
        {
            switch(rankType)
            {
                case RankType.Total:
                    score = value;
                    break;
                case RankType.Daily:
                    scoreDaily = value;
                    break;
            }
        }
    }


    public Subject<Unit> OnRankDataSave { get; } = new Subject<Unit>();
    private Dictionary<RankType, string> rankTableName = new Dictionary<RankType, string> { { RankType.Total, "QuizModeTable" }, { RankType.Daily, "QuizModeDailyTable" } };
    private Dictionary<RankType, RankDB.RankData> myRankData = new Dictionary<RankType, RankDB.RankData>()
    {
        { RankType.Total, null },
        { RankType.Daily, null }
    };
    private Dictionary<RankType, string> key = new Dictionary<RankType, string> { { RankType.Total, "019dd436-9eee-7493-9501-728153d949bb" }, { RankType.Daily, "019bc1f3-da20-722a-96eb-0310a76eddd5" } }; // Example key, replace with actual key
    private Dictionary<RankType, DateTime> lastUpdateTime = new Dictionary<RankType, DateTime>() { { RankType.Total, DateTime.MinValue }, { RankType.Daily, DateTime.MinValue } };
    public Subject<Unit> OnRankDataLoad = new Subject<Unit>();

    public Subject<Unit> OnChangeScoreSaveData = new Subject<Unit>();

    private Dictionary<RankType, List<RankDB.RankData>> rankData = new Dictionary<RankType, List<RankDB.RankData>>();
    private QuizSaveData quizSaveData;
    private int userCount = 0;
    public static int TODAY_MAX_COIN = 200;

    public static NemoLandQuizSystem Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new NemoLandQuizSystem();
            }
            return _instance;
        }
    }
    private static NemoLandQuizSystem _instance;

    public NemoLandQuizSystem()
    {
        _instance = this;
        quizSaveData = SaveDataManager.Instance.Get<QuizSaveData>("QuizDB2");

        LoadMyRank(RankType.Total);
        LoadMyRank(RankType.Daily);
        UpdateStageRank();

        OnChangeScoreSaveData.OnNext(Unit.Default);
    }

    public void SetPeriodicResetHandler(PeriodicResetHandler periodicResetHandler)
    {
        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "NLQuiz", ResetCoin);
    }

    public void ResetCoin()
    {
        quizSaveData.todayCoin = 0;
    }

    public void AddCoin(int currentCount)
    {
        if(quizSaveData.todayCoin >= TODAY_MAX_COIN)
            return;
        int addCoin = currentCount * 10;
        int todayCoin = quizSaveData.todayCoin + addCoin;
        if (todayCoin > TODAY_MAX_COIN)
        {
            addCoin = TODAY_MAX_COIN - quizSaveData.todayCoin;
        }
        quizSaveData.todayCoin += addCoin;

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        itemsDB.AddItem(157, addCoin);
    }

    public void ClearGame(int correctCount)
    {
        AddCoin(correctCount);

        RegistRank(correctCount, RankType.Total);
        RegistRank(correctCount, RankType.Daily);

        OfflineGameLog.InsertLogV2("QuizClear", new Param()
        {
            { "score", correctCount }
        });
    }

    public void UpdateStageRank(RankType rankType = RankType.Total)
    {
        if (OfflineMode.Enabled) return;
        if(lastUpdateTime[rankType] != DateTime.MinValue && DateTime.Now - lastUpdateTime[rankType] < TimeSpan.FromMinutes(1))
        {
            OnRankDataLoad.OnNext(Unit.Default);
            return;
        }
        Debug.Log("로딩");
        lastUpdateTime[rankType] = DateTime.Now;
        rankData[rankType] = new List<RankDB.RankData>();


        Backend.Leaderboard.User.GetLeaderboard(key[rankType], 50, 0, bro =>
        {
            if (bro.IsSuccess())
            {
                var rankList = bro.Rows();
                for (int i = 0; i < rankList.Count; i++)
                {
                    rankData[rankType].Add(new RankDB.RankData(
                        i + 1,
                        rankList[i]["nickname"].ToString(),
                        long.Parse(rankList[i]["score"].ToString()),
                        rankList[i]["gamerInDate"].ToString()
                    ));
                }
                OnRankDataLoad.OnNext(Unit.Default);
            }
            else
            {
                Debug.LogError("Failed to load leaderboard: " + bro.GetMessage());
            }
        });
        
    }
    
    public long scoreToTimeScore(int score)
    {
        long finalscore = 9999999999;
        finalscore -= (long)(BackEndManager.Instance.GetRealServerTime() - System.DateTime.Parse("2024-08-01")).TotalMinutes;
        finalscore += score * (long)10000000000;
        return finalscore;
    }
    public long timeScoreToScore(long timeScore)
    {
        long score = timeScore / 10000000000;
        return score;
    }

    public List<RankDB.RankData> GetRankData(RankType rankType = RankType.Total)
    {
        return rankData[rankType];
    }

    public void RegistRank(int score_, RankType rankType = RankType.Total)
    {
        if (OfflineMode.Enabled) return;
        long score =scoreToTimeScore(score_);
        if(myRankData[rankType].score >= score)
        {
            Debug.Log("이미 등록된 점수보다 낮은 점수입니다.");
            return;
        }
        Param param = new Param();

        param.Add("Score", score);

        if(quizSaveData.GetScore(rankType) < score)
        {
            quizSaveData.SetScore(rankType, score);
            OnChangeScoreSaveData.OnNext(Unit.Default);
        }

        string rowIndate = string.Empty;


            var bro = Backend.GameData.Get(rankTableName[rankType], new Where());
            if(bro.IsSuccess())
            {
                if(bro.FlattenRows().Count > 0)
                {
                    rowIndate = bro.FlattenRows()[0]["inDate"].ToString();
                }
                else
                {
                    var bro2 = Backend.GameData.Insert(rankTableName[rankType], param);
                    if(bro2.IsSuccess())
                    {
                        rowIndate = bro2.GetInDate();
                    }
                    else
                    {
                        return;
                    }
                }
            }
            else
            {
                return;
            }
        OnRankDataSave.OnNext(Unit.Default);

        Backend.Leaderboard.User.UpdateMyDataAndRefreshLeaderboard(key[rankType], rankTableName[rankType], rowIndate, param);
        
       

        Observable.Timer(TimeSpan.FromSeconds(1)).Subscribe(_ =>
        {
            LoadMyRank(rankType);
        });

    }
    public int GetMyRankPersent(RankType rankType = RankType.Total)
    {
        Debug.Log($"userCount: {userCount}, myRank: {myRankData[rankType].rank}");
        if(userCount == 0)
        {
            return 100;
        }
        int rank = myRankData[rankType].rank;
        int persent = (int)(((float)(userCount - rank) / userCount) * 100);
        return Mathf.Clamp(100-persent, 0, 100);
    }
    public RankDB.RankData LoadMyRank(RankType rankType = RankType.Total)
    {
        if (OfflineMode.Enabled) return new RankDB.RankData(0, "", 0, "");  // 오프라인: 순위 없음
        var bro = Backend.Leaderboard.User.GetMyLeaderboard(key[rankType]);
        if (bro.IsSuccess())
        {
            myRankData[rankType] = new RankDB.RankData(
                int.Parse(bro.Rows()[0]["rank"].ToString()),
                bro.Rows()[0]["nickname"].ToString(),
                long.Parse(bro.Rows()[0]["score"].ToString()),
                bro.Rows()[0]["gamerInDate"].ToString()
            );
            if(rankType == RankType.Total)userCount = int.Parse(bro.GetFlattenJSON()["totalCount"].ToString());
            return myRankData[rankType];
        }
        else
        {
            myRankData[rankType] = new RankDB.RankData(0, "", 0, "");
            return myRankData[rankType];
        }

    }
    public RankDB.RankData GetMyRankData(RankType rankType = RankType.Total)
    {
        if(myRankData[rankType] == null)
        {
            return new RankDB.RankData(0,"",0,"");
        }
        return myRankData[rankType];
    }

    public BigInteger GetMyScore(RankType rankType = RankType.Total)
    {
        int score = (int)quizSaveData.GetScore(rankType);
        return timeScoreToScore(score);
    }

    public int GetTodayCoin()
    {
        if(quizSaveData == null)
        {
            return 0;
        }
        return quizSaveData.todayCoin;
    }
}
