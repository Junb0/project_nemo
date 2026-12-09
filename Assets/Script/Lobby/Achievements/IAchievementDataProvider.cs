using System.Collections.Generic;
public interface IAchievementDataProvider
{
    List<AchievementData> GetAchievementDatas();
}

internal class DefaultAchievementDataProvider : IAchievementDataProvider
{
    public List<AchievementData> GetAchievementDatas()
    {
        return TableManager.Get<AchievementData>("achievements");
    }
}