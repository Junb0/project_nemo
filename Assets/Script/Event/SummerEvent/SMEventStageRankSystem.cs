using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using UniRx;
using System;
using System.Linq;
using System.Numerics;
public class SMEventStageRankSystem
{
    [System.Serializable]
    public class SaveData
    {
        public BigInteger score;
    }

    public Subject<Unit> OnRankDataSave { get; } = new Subject<Unit>();
    private string rankTableName = "SummerEventStage";
    // 리더보드가 집계하는 테이블 컬럼. 기존 이벤트는 모두 "score". 차원 콜로세움 최종 랭킹은 주간 랭킹과 컬럼을 나눈다.
    private string scoreColumn = "score";
    private RankDB.RankData myRankData;
    private string key = "58649c30-644e-11ef-87bf-6958721ab847"; // Example key, replace with actual key
    private DateTime lastUpdateTime = DateTime.MinValue;
    public Subject<Unit> OnRankDataLoad = new Subject<Unit>();

    private SaveData saveData;
    public Subject<Unit> OnChangeScoreSaveData = new Subject<Unit>();

    private List<RankDB.RankData> rankData = new List<RankDB.RankData>();
    public SMEventStageRankSystem(string rankTableName, string key, int saveVersion, string scoreColumn) : this(rankTableName, key, saveVersion)
    {
        this.scoreColumn = scoreColumn;
    }

    public SMEventStageRankSystem(string rankTableName, string key, int saveVersion)
    {
        this.rankTableName = rankTableName;
        this.key = key;

        LoadMyRank();
        UpdateStageRank();

        saveData = SaveDataManager.Instance.Get<SaveData>("SMScore_" + saveVersion + "_" + rankTableName);
        OnChangeScoreSaveData.OnNext(Unit.Default);
    }
    public void UpdateStageRank()
    {
        if (OfflineMode.Enabled) return;
        if(lastUpdateTime != DateTime.MinValue && DateTime.Now - lastUpdateTime < TimeSpan.FromMinutes(1))
        {
            OnRankDataLoad.OnNext(Unit.Default);
            return;
        }
        Debug.Log("로딩");
        lastUpdateTime = DateTime.Now;
        rankData = new List<RankDB.RankData>();

        Backend.Leaderboard.User.GetLeaderboard(key, 50, 0, bro =>
        {
            if (bro.IsSuccess())
            {
                var rankList = bro.Rows();
                for (int i = 0; i < rankList.Count; i++)
                {
                    rankData.Add(new RankDB.RankData(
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

    public List<RankDB.RankData> GetRankData()
    {
        return rankData;
    }

    public void RegistRank(int score)
    {
        if (OfflineMode.Enabled) return;
        if(myRankData.score >= score)
        {
            Debug.Log("이미 등록된 점수보다 낮은 점수입니다.");
            return;
        }
        Param param = new Param();
        
        param.Add(scoreColumn, score);

        if(saveData.score < score)
        {
            saveData.score = score;
            OnChangeScoreSaveData.OnNext(Unit.Default);
        }

        string rowIndate = string.Empty;

        var bro = Backend.GameData.Get(rankTableName, new Where());
        if(bro.IsSuccess())
        {
            if(bro.FlattenRows().Count > 0)
            {
                rowIndate = bro.FlattenRows()[0]["inDate"].ToString();
            }
            else
            {
                var bro2 = Backend.GameData.Insert(rankTableName, param);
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

        Backend.Leaderboard.User.UpdateMyDataAndRefreshLeaderboard(key, rankTableName, rowIndate, param);

        Observable.Timer(TimeSpan.FromSeconds(1)).Subscribe(_ =>
        {
            LoadMyRank();
        });

    }
    public RankDB.RankData LoadMyRank()
    {
        if (OfflineMode.Enabled) return new RankDB.RankData(0, "", 0, "");  // 오프라인: 순위 없음
        var bro = Backend.Leaderboard.User.GetMyLeaderboard(key);
        if (bro.IsSuccess())
        {
            myRankData = new RankDB.RankData(
                int.Parse(bro.Rows()[0]["rank"].ToString()),
                bro.Rows()[0]["nickname"].ToString(),
                long.Parse(bro.Rows()[0]["score"].ToString()),
                bro.Rows()[0]["gamerInDate"].ToString()
            );
            return myRankData;
        }
        else
        {
            myRankData = new RankDB.RankData(0, "", 0, "");
            return myRankData;
        }

    }
    public RankDB.RankData GetMyRankData()
    {
        if(myRankData == null)
        {
            return new RankDB.RankData(0,"",0,"");
        }
        return myRankData;
    }

    public BigInteger GetMyScore()
    {
        if(saveData == null)
        {
            return 0;
        }
        return saveData.score;
    }
}
