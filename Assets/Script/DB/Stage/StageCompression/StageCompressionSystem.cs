using UnityEngine;

public class StageCompressionSystem
{
    [System.Serializable]
    public class SaveData
    {
        public int version = 0;
    }

    private static int CURRENT_VERSION = 2;
    private StageProgressRewardFactory stageProgressRewardFactory;
    public StageCompressionSystem(StageProgressRewardFactory stageProgressRewardFactory)
    {
        this.stageProgressRewardFactory = stageProgressRewardFactory;
        SaveData saveData = SaveDataManager.Instance.Get<SaveData>("StageCompress");

        if(saveData.version < CURRENT_VERSION)
        {
            //compression logic here

            StageDB stageDB = DatabaseCenter.Get<StageDB>();

            var stageData = stageDB.GetLastClearStageData();
            int world = stageData.world;
            int stage = stageData.stage;

            float ratio = 1;

            if(world <= 2)
            {
                ratio = 3.3f;
                if(stage == 100)
                {
                    stage = StageDB.MAX_STAGE_PER_WORLD[world - 1];
                }
                else
                {
                    stage = Mathf.Max(0, (int)(stage / ratio));
                    if(stage >= StageDB.MAX_STAGE_PER_WORLD[world - 1])
                    {
                        stage = StageDB.MAX_STAGE_PER_WORLD[world - 1] - 1;
                    }
                }

                stageDB.ResetClearWave();

                stageDB.SetLastClearStage(world, stage, false, true);
                stageProgressRewardFactory.normalStageProgressRewardSystem.Compress(world, stage);
            }

            
            saveData.version = CURRENT_VERSION;
        }
    }
}
