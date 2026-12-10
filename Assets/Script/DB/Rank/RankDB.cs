using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System;


public class RankDB : Database, IDatabaseLoad
{
#if UNITY_EDITOR
    public static string STAGERANK_UUID = "0198e6ab-9e87-7f57-a596-2350ebe85866"; // Editor용
    public static string STAGEHARDRANK_UUID = "019b7995-3aeb-7da0-ad83-b5312f270a74"; // Editor용
#else
        // public static string STAGERANK_UUID = "0198e6ab-9e87-7f57-a596-2350ebe85866"; // Editor용
        public static string STAGERANK_UUID = "58649c30-644e-11ef-87bf-6958721ab847";//실제 랭킹
        public static string STAGEHARDRANK_UUID = "019aad37-a2bf-74b2-850e-af7035e12faf"; // 실제랭킹
        //public static string STAGERANK_UUID = "58649c30-644e-11ef-87bf-6958721ab847"; // 그 외 플랫폼
#endif
    public static string TOWERRANK_UUID = "019a6e0d-3031-75d0-bd1b-e2d85970e928"; // Tower 랭킹
    public class RankData
    {
        public int rank;
        public string nickname;
        public long score;
        public string indate;
        public string guildMaster;
        public int memberCount;
        public RankData(int rank, string nickname, long score, string indate)
        {
            this.rank = rank;
            this.nickname = nickname;
            this.score = score;
            this.indate = indate;
        }

    }


    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get { return progress; }
        set { progress = value; }
    }


    public static Subject<Unit> OnRankDataLoad = new Subject<Unit>();
    public static Subject<Unit> OnStageHardDataLoad = new Subject<Unit>();
    public static Subject<Unit> OnGuildDataLoad = new Subject<Unit>();
    public static Subject<Unit> OnTowerDataLoad = new Subject<Unit>();


    List<RankData> rankData;
    RankData myRankData;
    List<RankData> guildData;
    RankData myGuildData;
    List<RankData> towerData;
    RankData myTowerData;
    List<RankData> hardRankData;
    RankData myHardRankData;

    private DateTime lastUpdateTime = DateTime.MinValue;
    private DateTime lastGuildUpdateTime = DateTime.MinValue;
    private DateTime lastTowerUpdateTime = DateTime.MinValue;
    private DateTime lastHardUpdateTime = DateTime.MinValue;

    public RankDB()
    {
        //UpdateStageRank();
        //UpdateGuildRank();
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }

    public void UpdateGuildRank()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
    public void UpdateTowerRank()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
    public void UpdateHardStageRank()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
    public void UpdateStageRank()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
    public void SaveGuildRank(int score)
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
    public List<RankData> GetRankData()
    {
        return rankData;
    }
    public List<RankData> GetHardRankData()
    {
        return hardRankData;
    }
    public List<RankData> GetTowerRankData()
    {
        return towerData;
    }
    public RankData GetMyRankData()
    {
        if (myRankData == null)
        {
            return new RankData(0, "", 0, "");
        }
        return myRankData;
    }
    public RankData GetMyHardRankData()
    {
        if (myHardRankData == null)
        {
            return new RankData(0, "", 0, "");
        }
        return myHardRankData;
    }
    public RankData GetMyGuildRankData()
    {
        if (myGuildData == null)
        {
            return LoadMyGuildRank();
        }
        return myGuildData;
    }
    public RankData GetMyTowerRankData()
    {
        if (myTowerData == null)
        {
            return LoadMyTowerRank();
        }
        return myTowerData;
    }
    public List<RankData> GetGuildData()
    {
        return guildData;
    }

    public RankData LoadMyRank()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return new RankData(0, "", 0, "");
    }
    public RankData LoadMyHardRank()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return new RankData(0, "", 0, "");
    }
    public RankData LoadTowerMyRank()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return new RankData(0, "", 0, "");
    }
    public RankData LoadMyGuildRank()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return new RankData(0, "", 0, "");
    }
    public RankData LoadMyTowerRank()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return new RankData(0, "", 0, "");
    }
}
        /*
        bro = Backend.URank.User.GetMyRank(STAGERANK_UUID,10);
        if(bro.IsSuccess())
        {
            var rankList = bro.Rows();
            List<RankData> myRank = new List<RankData>();
            for(int i = 0; i < rankList.Count; i++)
            {
                myRank.Add(
                    new RankData(
                        i+1,
                        rankList[i]["nickname"]["S"].ToString(),
                        long.Parse(rankList[i]["score"]["N"].ToString()),
                        rankList[i]["gamerInDate"]["S"].ToString()
                    )
                );
            }
            return myRank;
        }
        return null;*/