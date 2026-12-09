using UnityEngine;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine.Purchasing;

public class StageRewardDB : Database
{
    public struct StageRewardResultFormat
    {
        public bool isClear;
        public StageResultPanel.ResultFormat.UnitFormat[] unitFormats;
        public int prePlayerLevel;
        public int prePlayerExp;
        public int postPlayerLevel;
        public int postPlayerExp;
        public List<ItemArgs> rewardItems;

        public StageResultPanel.ResultFormat ParseToResultFormat()
        {
            StageResultPanel.ResultFormat resultFormat = new StageResultPanel.ResultFormat();
            resultFormat.isClear = isClear;
            resultFormat.unitFormats = unitFormats;
            resultFormat.prePlayerLevel = prePlayerLevel;
            resultFormat.prePlayerExp = prePlayerExp;
            resultFormat.postPlayerLevel = postPlayerLevel;
            resultFormat.postPlayerExp = postPlayerExp;
            resultFormat.rewardItems = new KeyValuePair<int, ItemsData>[rewardItems.Count];
            for(int i = 0; i < rewardItems.Count; ++i)
            {
                resultFormat.rewardItems[i] = new KeyValuePair<int, ItemsData>(rewardItems[i].id, new ItemsData{ value = rewardItems[i].value});
            }
            return resultFormat;
        }
    }
    public StageRewardResultFormat GetReward(int[] nemoIds, StageInfoDatabase.StageInfo stageInfo, int score)
    { 
        StageRewardResultFormat resultFormat = new StageRewardResultFormat();
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();

        PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
        PlayerLevelInfoDatabase playerLevelInfoDatabase = DatabaseCenter.Get<PlayerLevelInfoDatabase>();

        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        float addExpPercentage = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.AddNemoEXP).value1 / 100f;

        resultFormat.unitFormats = new StageResultPanel.ResultFormat.UnitFormat[nemoIds.Length];

        for(int i = 0; i < nemoIds.Length; ++i)
        {
            UserNemoDB.NemoData userNemoData = userNemoDB.GetNemoData(nemoIds[i]);
            int beforeLevel = userNemoData.level;
            BigInteger beforeExp = userNemoData.exp;
            int afterLevel = beforeLevel;
            BigInteger afterExp;
            if (userNemoDB.IsMaxLevel(nemoIds[i]))
            {
                afterExp = beforeExp;
            }
            else
            {
                afterExp = beforeExp + (stageInfo.reward.nemoExp + (int)(stageInfo.reward.nemoExp * addExpPercentage));
            }
            Debug.Log("EXP: " + stageInfo.reward.nemoExp + " ADD: " + (int)(stageInfo.reward.nemoExp * addExpPercentage) + " TOTAL: " + afterExp);

            nemoInfoDatabase.ValidateLevelUp(ref afterLevel, ref afterExp);
            resultFormat.unitFormats[i].unitID = nemoIds[i];
            resultFormat.unitFormats[i].preLevel = beforeLevel;
            resultFormat.unitFormats[i].preExp = (int)beforeExp;
            resultFormat.unitFormats[i].postLevel = afterLevel;
            resultFormat.unitFormats[i].postExp = (int)afterExp;
            if(resultFormat.unitFormats[i].preLevel >= UserNemoDB.MAX_LEVEL)
            {
                resultFormat.unitFormats[i].preLevel = UserNemoDB.MAX_LEVEL;
                resultFormat.unitFormats[i].preExp = 0;
            }

            if(resultFormat.unitFormats[i].postLevel >= UserNemoDB.MAX_LEVEL)
            {
                resultFormat.unitFormats[i].postLevel = UserNemoDB.MAX_LEVEL;
                resultFormat.unitFormats[i].postExp = 0;
            }

            // resultFormat.unitFormats[i].totalDealt = (int)nemoIds[i].GetDamageScore();

            userNemoDB.SetLevel(nemoIds[i], afterLevel);
            userNemoDB.SetExp(nemoIds[i], afterExp);
        }

        int beforePlayerLevel = playerLevelDB.GetPlayerLevel();
        int beforePlayerExp = playerLevelDB.GetPlayerExp();
        int afterPlayerLevel = beforePlayerLevel;
        int afterPlayerExp = beforePlayerExp + stageInfo.reward.playerExp;

        playerLevelInfoDatabase.ValidateLevelUp(ref afterPlayerLevel, ref afterPlayerExp);
        playerLevelDB.SetPlayerLevel(afterPlayerLevel, afterPlayerExp);

        resultFormat.prePlayerLevel = beforePlayerLevel;
        resultFormat.prePlayerExp = beforePlayerExp;
        resultFormat.postPlayerLevel = afterPlayerLevel;
        resultFormat.postPlayerExp = afterPlayerExp;

        resultFormat.isClear = true;

        resultFormat.rewardItems = new List<ItemArgs>();

        KeyValuePair<int, ItemsData>[] itemRewards = stageInfo.reward.GetRandomReward(false);

        // rewards.AddRange(itemRewards);

        for(int i = 0; i < itemRewards.Length; ++i)
        {
            resultFormat.rewardItems.Add(new ItemArgs(itemRewards[i].Key, itemRewards[i].Value.value));
        }
        return resultFormat;
    }
}
