using System.Collections.Generic;
public class AchievementDataProvider : IAchievementDataProvider
{
    public List<AchievementData> GetAchievementDatas()
    {
        return TableManager.Get<AchievementData>("Table/achievements");
    }
}