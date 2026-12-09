using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }

    public List<RankDB.RankData> GetRankData()
    {
        return rankData;
    }

    public void RegistRank(int score)
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
    public RankDB.RankData LoadMyRank()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return new RankDB.RankData(0, "", 0, "");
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
