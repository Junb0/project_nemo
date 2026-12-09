using UnityEngine;

public class StageProgressRewardFactory
{
    public StageProgressRewardSystem normalStageProgressRewardSystem;
    public StageProgressRewardSystem hardStageProgressRewardSystem;

    public StageProgressRewardFactory()
    {
        
        normalStageProgressRewardSystem
             = new StageProgressRewardSystem("Table/stage_progress_reward", "StageProgress", StageDB.MAX_STAGE_PER_WORLD, DatabaseCenter.Get<StageDB>(), "StageReward/Normal");

        hardStageProgressRewardSystem
             = new StageProgressRewardSystem("Table/hard_stage_progress_reward", "HardStageProgress", new int[] { 50, 50, 50, 50 }, DatabaseCenter.Get<HardStageDB>(), "StageReward/Hard");
    }
}
