using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;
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
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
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
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return default;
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
            return LoadMyRank();
        }
        return myRankData;
    }

    
}