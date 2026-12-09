using UnityEngine;

public class AnotherStoryStageDB : StageDB, INotLoadDatabase
{
    public string GetSaveKey()
    {
        return saveKey;
    }
    public AnotherStoryStageDB(string saveKey, string tableName, string logName)
    {
        this.saveKey = saveKey;
        this.tableName = tableName;
        this.logName = logName;
        
        stageData = SaveDataManager.Instance.Get<StageData>(saveKey);
    }
}
