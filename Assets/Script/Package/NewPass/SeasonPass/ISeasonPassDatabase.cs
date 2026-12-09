using System.Collections.Generic;

public class SeasonPassData
{
    public int id;
    public int expPerLevel;
    public int endDate;
    
    public List<PassNodeData> nodeDatas = new List<PassNodeData>();
}

public interface ISeasonPassDatabase
{
    SeasonPassData GetCurrentSeasonPassData();
    // PropertyTypeGroup GetSeasonPassTypeGroup();
    string GetRedDotPath();
}