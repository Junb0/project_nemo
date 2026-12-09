using UnityEngine;

public class HardStageDB : StageDB
{
    public HardStageDB()
    {
        saveKey = "HardStageDB";
        tableName = "HardStage";
        logName = "hard_stage_clear";
        
        stageData = SaveDataManager.Instance.Get<StageData>(saveKey);
    }
}
