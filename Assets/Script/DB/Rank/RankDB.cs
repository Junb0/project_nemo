using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using UniRx;
using Grpc.Core;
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
        if (OfflineMode.Enabled) return;
        LoadMyRank();
        LoadMyGuildRank();
        LoadMyTowerRank();
        LoadMyHardRank();
    }

    public void UpdateGuildRank()
    {
        if (OfflineMode.Enabled) return;
        if (lastGuildUpdateTime != DateTime.MinValue && DateTime.Now - lastGuildUpdateTime < TimeSpan.FromMinutes(3))
        {
            OnGuildDataLoad.OnNext(Unit.Default);
            return;
        }
        lastGuildUpdateTime = DateTime.Now;

        guildData = new List<RankData>();

        SendQueue.Enqueue(Backend.URank.User.GetRankList, "019746c3-5240-711f-b36f-3fb992b8ffd9", 50, bro =>
        {
            if (bro.IsSuccess())
            {
                var rankList = bro.Rows();
                for (int i = 0; i < rankList.Count; i++)
                {
                    guildData.Add(new RankData(
                        i + 1,
                        rankList[i]["guildName"]["S"].ToString(),
                        long.Parse(rankList[i]["score"]["N"].ToString()),
                        rankList[i]["guildInDate"]["S"].ToString()
                    ));
                    GuildDB.GetGuildInfoV3Use();
                    GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
                    var bro2 = guildDB.GetGuildDataByIndate(rankList[i]["guildInDate"]["S"].ToString());
                    if (bro2.IsSuccess())
                    {
                        guildData[i].guildMaster = bro2.GetReturnValuetoJSON()["guild"]["masterNickname"]["S"].ToString();
                        guildData[i].memberCount = int.Parse(bro2.GetReturnValuetoJSON()["guild"]["memberCount"]["N"].ToString());
                    }
                    else
                    {
                        guildData[i].guildMaster = "";
                        guildData[i].memberCount = 0;
                    }
                }
                OnGuildDataLoad.OnNext(Unit.Default);
            }
            progress += 0.5f;
            if (progress == 1)
                OnTaskDone.OnNext(Unit.Default);
        });
    }
    public void UpdateTowerRank()
    {
        if (OfflineMode.Enabled) return;
        if (lastTowerUpdateTime != DateTime.MinValue && DateTime.Now - lastTowerUpdateTime < TimeSpan.FromMinutes(3))
        {
            OnTowerDataLoad.OnNext(Unit.Default);
            return;
        }
        Debug.Log("로딩");
        lastTowerUpdateTime = DateTime.Now;
        towerData = new List<RankData>();

        SendQueue.Enqueue(Backend.URank.User.GetRankList, TOWERRANK_UUID, 50, bro =>
        {
            if (bro.IsSuccess())
            {
                var rankList = bro.Rows();
                for (int i = 0; i < rankList.Count; i++)
                {
                    towerData.Add(new RankData(
                        i + 1,
                        rankList[i]["nickname"]["S"].ToString(),
                        long.Parse(rankList[i]["score"]["N"].ToString()),
                        rankList[i]["gamerInDate"]["S"].ToString()
                    ));
                }
                OnTowerDataLoad.OnNext(Unit.Default);
            }

            progress += 0.5f;
            if (progress == 1)
                OnTaskDone.OnNext(Unit.Default);
        });
    }
    public void UpdateHardStageRank()
    {
        if (OfflineMode.Enabled) return;
        if (lastHardUpdateTime != DateTime.MinValue && DateTime.Now - lastHardUpdateTime < TimeSpan.FromMinutes(3))
        {
            OnStageHardDataLoad.OnNext(Unit.Default);
            return;
        }
        Debug.Log("로딩");
        lastHardUpdateTime = DateTime.Now;
        hardRankData = new List<RankData>();

        SendQueue.Enqueue(Backend.URank.User.GetRankList, STAGEHARDRANK_UUID, 50, bro =>
        {
            if (bro.IsSuccess())
            {
                var rankList = bro.Rows();
                for (int i = 0; i < rankList.Count; i++)
                {
                    hardRankData.Add(new RankData(
                        i + 1,
                        rankList[i]["nickname"]["S"].ToString(),
                        long.Parse(rankList[i]["score"]["N"].ToString()),
                        rankList[i]["gamerInDate"]["S"].ToString()
                    ));
                }
                OnStageHardDataLoad.OnNext(Unit.Default);
            }
        });
    }
    public void UpdateStageRank()
    {
        if (OfflineMode.Enabled) return;
        if (lastUpdateTime != DateTime.MinValue && DateTime.Now - lastUpdateTime < TimeSpan.FromMinutes(3))
        {
            OnRankDataLoad.OnNext(Unit.Default);
            return;
        }
        Debug.Log("로딩");
        lastUpdateTime = DateTime.Now;
        rankData = new List<RankData>();

        SendQueue.Enqueue(Backend.URank.User.GetRankList, STAGERANK_UUID, 50, bro =>
        {
            if (bro.IsSuccess())
            {
                var rankList = bro.Rows();
                for (int i = 0; i < rankList.Count; i++)
                {
                    rankData.Add(new RankData(
                        i + 1,
                        rankList[i]["nickname"]["S"].ToString(),
                        long.Parse(rankList[i]["score"]["N"].ToString()),
                        rankList[i]["gamerInDate"]["S"].ToString()
                    ));
                }
                OnRankDataLoad.OnNext(Unit.Default);
            }

            progress += 0.5f;
            if (progress == 1)
                OnTaskDone.OnNext(Unit.Default);
        });
    }
    public void SaveGuildRank(int score)
    {
        if (OfflineMode.Enabled) return;
        LoadMyRank();
        Backend.URank.Guild.UpdateGuildMetaData("019746c3-5240-711f-b36f-3fb992b8ffd9", "guildRadeScore", score);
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
        if (OfflineMode.Enabled) return new RankData(0, "", 0, "");  // 오프라인: 순위 없음
        var bro = Backend.URank.User.GetMyRank(STAGERANK_UUID);
        if (bro.IsSuccess())
        {
            myRankData = new RankData(
                int.Parse(bro.Rows()[0]["rank"]["N"].ToString()),
                bro.Rows()[0]["nickname"]["S"].ToString(),
                long.Parse(bro.Rows()[0]["score"]["N"].ToString()),
                bro.Rows()[0]["gamerInDate"]["S"].ToString()
            );
            return myRankData;
        }
        else return null;
    }
    public RankData LoadMyHardRank()
    {
        if (OfflineMode.Enabled) return new RankData(0, "", 0, "");  // 오프라인: 순위 없음
        var bro = Backend.URank.User.GetMyRank(STAGEHARDRANK_UUID);
        if (bro.IsSuccess())
        {
            myHardRankData = new RankData(
                int.Parse(bro.Rows()[0]["rank"]["N"].ToString()),
                bro.Rows()[0]["nickname"]["S"].ToString(),
                long.Parse(bro.Rows()[0]["score"]["N"].ToString()),
                bro.Rows()[0]["gamerInDate"]["S"].ToString()
            );
            return myHardRankData;
        }
        else return null;
    }
    public RankData LoadTowerMyRank()
    {
        if (OfflineMode.Enabled) return new RankData(0, "", 0, "");  // 오프라인: 순위 없음
        var bro = Backend.URank.User.GetMyRank(TOWERRANK_UUID);
        if (bro.IsSuccess())
        {
            myTowerData = new RankData(
                int.Parse(bro.Rows()[0]["rank"]["N"].ToString()),
                bro.Rows()[0]["nickname"]["S"].ToString(),
                long.Parse(bro.Rows()[0]["score"]["N"].ToString()),
                bro.Rows()[0]["gamerInDate"]["S"].ToString()
            );
            return myTowerData;
        }
        else return null;
    }
    public RankData LoadMyGuildRank()
    {
        if (OfflineMode.Enabled) return new RankData(0, "", 0, "");  // 오프라인: 순위 없음
        var bro = Backend.Leaderboard.Guild.GetMyLeaderboard("019746c3-5240-711f-b36f-3fb992b8ffd9");
        if (bro.IsSuccess())
        {
            myGuildData = new RankData(
                int.Parse(bro.Rows()[0]["rank"].ToString()),
                bro.Rows()[0]["guildName"].ToString(),
                long.Parse(bro.Rows()[0]["score"].ToString()),
                bro.Rows()[0]["guildInDate"].ToString()
            );
            return myGuildData;
        }
        else return null;
    }
    public RankData LoadMyTowerRank()
    {
        if (OfflineMode.Enabled) return new RankData(0, "", 0, "");  // 오프라인: 순위 없음
        var bro = Backend.URank.User.GetMyRank(TOWERRANK_UUID);
        if (bro.IsSuccess())
        {
            myTowerData = new RankData(
                int.Parse(bro.Rows()[0]["rank"]["N"].ToString()),
                bro.Rows()[0]["nickname"]["S"].ToString(),
                long.Parse(bro.Rows()[0]["score"]["N"].ToString()),
                bro.Rows()[0]["gamerInDate"]["S"].ToString()
            );
            return myTowerData;
        }
        else return null;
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