using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;
using BackEnd;
using System;


public class PvpRankSystem
{



    
    public Subject<Unit> OnRankDataSave { get; } = new Subject<Unit>();
    public string rankTableName = "PvpScore";
    protected RankDB.RankData myRankData;
    public string key = "01986f1f-d777-7fee-989a-4302d0634ff4";
    protected DateTime lastUpdateTime = DateTime.MinValue;
    public Subject<Unit> OnRankDataLoad = new Subject<Unit>();
    public Subject<Unit> OnRerollPvpUser = new Subject<Unit>();
    public Dictionary<string, PvpTierData> pvpTierDataDic = new Dictionary<string, PvpTierData>();

    public int userCount = 0;


    private List<RankDB.RankData> rankData = new List<RankDB.RankData>();

    public void ResetData()
    {
        myRankData = null;
        OnRerollPvpUser.OnNext(Unit.Default);
    }
    public PvpRankSystem()
    {
        UpdateStageRank();
    }
    public void UpdateStageRank()
    {
        if (OfflineMode.Enabled) return;
        if (lastUpdateTime != DateTime.MinValue && DateTime.Now - lastUpdateTime < TimeSpan.FromMinutes(1))
        {
            OnRankDataLoad.OnNext(Unit.Default);
            return;
        }
        Debug.Log("로딩");
        lastUpdateTime = DateTime.Now;
        rankData = new List<RankDB.RankData>();

        var bro = Backend.Leaderboard.User.GetLeaderboard(key, 50, 0);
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
            userCount = int.Parse(bro.GetFlattenJSON()["totalCount"].ToString());
            Debug.Log("유저수 : " + userCount);
            OnRankDataLoad.OnNext(Unit.Default);
            NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();
            newPvpDB.CheckHighTier(GetMyTierData().id);
        }
        else
        {
            Debug.LogError("Failed to load leaderboard: " + bro.GetMessage());
        }
    }
    public int GetMyRankPercent()
    {
        if (myRankData == null)
        {
            myRankData = LoadMyRank();
        }
        if (userCount == 0)
        {
            return 100;
        }
        return (int)(Mathf.CeilToInt((float)myRankData.rank / userCount * 100));
    }
    public int GetMyRankPercent(int rank)
    {
        if (userCount == 0)
        {
            return 100;
        }
        return (int)(Mathf.CeilToInt((float)(rank / (float)userCount) * 100));
    }
    public PvpTierData GetMyTierData()
    {
        if (myRankData == null)
        {
            myRankData = LoadMyRank();
        }
        PvpTierDatabase tierDatabase = DatabaseCenter.Get<PvpTierDatabase>();

        int tier = 0;
        foreach (var tierData in tierDatabase.pvpTierDataDic.Values)
        {
            if (tierData.requiredScore <= GetMyRankData().score && (tierData.requiredPersent == 0 || tierData.requiredPersent >= GetMyRankPercent()))
            {
                tier = tierData.id;
            }
        }
        return tierDatabase.pvpTierDataDic[tier];
    }
    public PvpTierData GetOtherUserTierData(string userId)
    {
        if (OfflineMode.Enabled) return default;
        if(pvpTierDataDic.ContainsKey(userId))
        {
            return pvpTierDataDic[userId];
        }
        PvpTierDatabase tierDatabase = DatabaseCenter.Get<PvpTierDatabase>();
        var bro = Backend.Leaderboard.User.GetOtherUserLeaderboardPlace(key, userId);
         if (!bro.IsSuccess())
        {
            Debug.LogError("Failed to get other user's leaderboard place: " + bro.GetMessage());
            return null;
        }
        if (bro.IsSuccess())
        {
            var rankList = bro.Rows();
            if (rankList.Count > 0)
            {
                int score = int.Parse(rankList[0]["score"].ToString());
                int rank = int.Parse(rankList[0]["rank"].ToString());

                int tier = 0;
                foreach (var tierData in tierDatabase.pvpTierDataDic.Values)
                {
                    if (tierData.requiredScore <= score && (tierData.requiredPersent == 0 || tierData.requiredPersent >=  GetMyRankPercent(rank)))
                    {
                        tier = tierData.id;
                    }
                }
                pvpTierDataDic.Add(userId, tierDatabase.pvpTierDataDic[tier]);
                return tierDatabase.pvpTierDataDic[tier];
            }
        }
        return null;
    }
    public int SetResult(bool win)
    {
        NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();
        if (newPvpDB.GetUUID() == "")
        {
            Debug.LogError("UUID is not set.");
            return 0;
        }
        if (myRankData == null)
        {
            myRankData = LoadMyRank();
        }
        int otherPlayerRating = newPvpDB.GetRating();
        newPvpDB.Reset();
        int win_bonus = GetMyTierData().victory_bonus;
        int lose_penalty = GetMyTierData().defeat_penalty;

        int myRating = (int)GetMyRankData().score;

        int[] ratingDistance = { 5, 10, 20, 30 };
        float[] bonus_multiplier = { 1f,1f,1f,1f,1f };
        float[] penalty_multiplier = { 1f, 1f, 1f, 1f, 1f };
        int distance = Mathf.Abs(otherPlayerRating - myRating);

        int level = 0;
        for (int i = 0; i < ratingDistance.Length; i++)
        {
            if (distance >= ratingDistance[i])
            {
                level = i + 1;
            }
            else
            {
                break;
            }
        }

        if (otherPlayerRating > myRating)
        {
            win_bonus = (int)(win_bonus * bonus_multiplier[level]);
            lose_penalty = (int)(lose_penalty * penalty_multiplier[level]);
        }
        else
        {
            win_bonus = (int)(win_bonus * penalty_multiplier[level]);
            lose_penalty = (int)(lose_penalty * bonus_multiplier[level]);
        }

        if(win)
        {
            EventBroadcaster.Broadcast<FlowDot.Events.MissionEvent>(new FlowDot.Events.MissionEvent(MissionType.Arena_win_count, 1, 0));
        }
        EventBroadcaster.Broadcast<FlowDot.Events.MissionEvent>(new FlowDot.Events.MissionEvent(MissionType.Arena_play_count, 1, 0));

        return AddScore(win ? win_bonus : -lose_penalty);
    }



    public List<RankDB.RankData> GetRankData()
    {
        return rankData;
    }
    public int AddScore(int score)
    {
        if (myRankData == null)
        {
            myRankData = LoadMyRank();
        }

        if (myRankData != null)
        {
            myRankData.score += score;
            if(myRankData.score < 0)
            {
                score -= (int)myRankData.score;
                myRankData.score = 0;
            }
            RegistRank((int)myRankData.score);
        }
        NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();
        newPvpDB.CheckHighTier(GetMyTierData().id);
        return score;
    }
    public void RegistRank(int score)
    {
        if (OfflineMode.Enabled) return;

        Param param = new Param();

        param.Add("score", score);

        string rowIndate = string.Empty;
        OfflineGameLog.InsertLogV2("PvpRank", param);

        var bro = Backend.GameData.Get(rankTableName, new Where());
        if (bro.IsSuccess())
        {
            if (bro.FlattenRows().Count > 0)
            {
                rowIndate = bro.FlattenRows()[0]["inDate"].ToString();
            }
            else
            {
                var bro2 = Backend.GameData.Insert(rankTableName, param);
                if (bro2.IsSuccess())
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
            NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();
            newPvpDB.CheckHighTier(GetMyTierData().id);
            return myRankData;
        }
        else
        {
            
            Param param = new Param();
            
            param.Add("score", 0);
            var bro2 = Backend.GameData.Insert(rankTableName, param);
            Debug.Log(bro2.ToString() + "등록");

            UserDataDB userDataDB = DatabaseCenter.Get<UserDataDB>();
            userDataDB.SaveDefenceDeck();


            myRankData = new RankDB.RankData(0, "", 0, "");
            NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();
            if(newPvpDB.PvpTime())
            RegistRank(0);
            return myRankData;
        }

    }
    public RankDB.RankData GetMyRankData()
    {
        if(myRankData == null)
        {
            return LoadMyRank();
        }
        return myRankData;
    }

    
}