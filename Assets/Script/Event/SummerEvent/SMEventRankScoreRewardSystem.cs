using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using BackEnd;
using UnityEngine;

public class SMEventRankScoreRewardSystem
{
    [System.Serializable]
    public class RankScoreReward
    {
        [CSVColumn] public int score;
        [CSVColumn] public int reward_id;
        [CSVColumn] public BigInteger reward_amount;
    }
    [System.Serializable]
    public class SaveData
    {
        public List<int> receivedRewards = new List<int>();
    }

    private List<RankScoreReward> rankScoreRewards = new List<RankScoreReward>();
    public List<RankScoreReward> RankScoreRewards => rankScoreRewards;
    private SaveData saveData;
    private int currentScore = 0;
    public int CurrentScore => currentScore;

    public SMEventRankScoreRewardSystem(int id, int saveVersion)
    {
        List<RankScoreReward> tempList = TableManager.Get<RankScoreReward>("Table/sm_rank_reward" + id);
        rankScoreRewards = new List<RankScoreReward>(tempList);

        saveData = SaveDataManager.Instance.Get<SaveData>("SMEventRankScoreReward" + saveVersion + "_" + id);
    }

    public void SetScore(int score)
    {
        currentScore = score;
    }

    public bool IsCanGetReward(RankScoreReward rankScoreReward)
    {
        if(IsReceivedReward(rankScoreReward))
        {
            return false;
        }
        return currentScore >= rankScoreReward.score;
    }

    public bool IsReceivedReward(RankScoreReward rankScoreReward)
    {
        if(saveData.receivedRewards == null)
        {
            return false;
        }
        return saveData.receivedRewards.Contains(rankScoreReward.score);
    }

    public ItemArgs ClaimReward(RankScoreReward rankScoreReward)
    {
        if(!IsCanGetReward(rankScoreReward))
        {
            return null;
        }

        saveData.receivedRewards.Add(rankScoreReward.score);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(rankScoreReward.reward_id, rankScoreReward.reward_amount);
        
        SaveDataManager.Instance.Save();

        Param rewardParam = new Param();
        rewardParam.Add("score", rankScoreReward.score);
        rewardParam.Add("reward_id", rankScoreReward.reward_id);
        rewardParam.Add("reward_amount", rankScoreReward.reward_amount.ToString());
        Backend.GameLog.InsertLogV2("sm_rank_reward", rewardParam);
    
        return new ItemArgs(rankScoreReward.reward_id, rankScoreReward.reward_amount);
    }

    public int GetMaxScore()
    {
        if(rankScoreRewards.Count == 0)
        {
            return 0;
        }
        return rankScoreRewards[rankScoreRewards.Count - 1].score;
    }
}
