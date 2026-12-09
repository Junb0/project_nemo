using System.Collections.Generic;
using UnityEngine.Assertions;

public interface IPeriodicQuestDataProvider
{
    List<PeriodicQuestReward> GetRewards();
    List<PeriodicQuestMissionData> GetMissions();
}

internal class DefaultPeriodicQuestDataProvider : IPeriodicQuestDataProvider
{
    private readonly ResetPeriod _resetPeriod;

    public DefaultPeriodicQuestDataProvider(ResetPeriod resetPeriod)
    {
        _resetPeriod = resetPeriod;
    }
    
    public List<PeriodicQuestReward> GetRewards()
    {
        List<PeriodicQuestReward> rewards = null;

        switch (_resetPeriod)
        {
            case ResetPeriod.Daily:
                rewards = TableManager.Get<PeriodicQuestReward>("Table/quest_rewards_daily");
                break;
            case ResetPeriod.Weekly:
                rewards = TableManager.Get<PeriodicQuestReward>("Table/quest_rewards_weekly");
                break;
            case ResetPeriod.Monthly:
                rewards = TableManager.Get<PeriodicQuestReward>("Table/quest_rewards_monthly");
                break;
        }
        
        // Assert point not duplicated
        var pointSet = new HashSet<int>();
        foreach (var reward in rewards)
        {
            Assert.IsFalse(pointSet.Contains(reward.requiredPoint), $"Duplicated point in periodic quest rewards: {_resetPeriod}");
            pointSet.Add(reward.requiredPoint);
        }
        
        return rewards;
    }

    public List<PeriodicQuestMissionData> GetMissions()
    {
        List<PeriodicQuestMissionData> missionDatas = null;

        switch (_resetPeriod)
        {
            case ResetPeriod.Daily:
                missionDatas = TableManager.Get<PeriodicQuestMissionData>("Table/quest_missions_daily");
                break;
            case ResetPeriod.Weekly:
                missionDatas = TableManager.Get<PeriodicQuestMissionData>("Table/quest_missions_weekly");
                break;
            case ResetPeriod.Monthly:
                missionDatas = TableManager.Get<PeriodicQuestMissionData>("Table/quest_missions_monthly");
                break;
        }
        
        // Assert id not duplicated
        var idSet = new HashSet<int>();
        foreach (var missionData in missionDatas)
        {
            Assert.IsFalse(idSet.Contains(missionData.id), $"Duplicated id in periodic quest missions: {_resetPeriod}");
            idSet.Add(missionData.id);
        }
        
        return missionDatas;
    }
}