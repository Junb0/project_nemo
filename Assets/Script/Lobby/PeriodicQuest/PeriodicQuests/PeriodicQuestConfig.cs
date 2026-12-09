using UnityEngine;

public class PeriodicQuestConfig 
{
    public string dailyQuestRedDotPath;
    public string weeklyQuestRedDotPath;
    
    public string GetRedDotPath(ResetPeriod resetPeriod)
    {
        return resetPeriod == ResetPeriod.Daily ? dailyQuestRedDotPath : weeklyQuestRedDotPath;
    }
}