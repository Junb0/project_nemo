using UnityEngine;
using Zenject;
using UnityEngine.SceneManagement;

public class StageAutoStarter : MonoBehaviour
{
    [Inject] private SceneLoadingSystem sceneLoadingSystem;
    public void Start()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        var lastCleared = stageDB.GetLastClearStageData();
        if(lastCleared.world == 1 && lastCleared.stage == 0)
        {
            DisplayStageInformation.StagePopupInfo stagePopupInfo = new DisplayStageInformation.StagePopupInfo()
            {
                world = 1,
                stage = 1,
                infoString = "1-1",
                stageDB = DatabaseCenter.Get<StageDB>(),
                stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>(),
                costId = 16
            };
            
            string infoString = string.Format("{0}-{1}", 1, 1);
            NormalStageSystem.STAGE_TYPE = StageType.STAGE;
            NormalStageSystem.stageInfo.isHardMode = false;
            NormalStageSystem.STAGE_KEY = infoString;
            StageFlowController.SetStageKey(stagePopupInfo.infoString, stagePopupInfo.world, stagePopupInfo.stage, stagePopupInfo.infoString, new StageFlowData()
            {
                stageInfoDatabase = stagePopupInfo.stageInfoDatabase,
                targetStageDB = stagePopupInfo.stageDB
            });

            if(sceneLoadingSystem == null)
            {
                SceneManager.UnloadSceneAsync(2);
                SceneManager.LoadScene(3, LoadSceneMode.Additive);
            }
            else
            {
                sceneLoadingSystem.StartLoad(2, 3);
            }
        }
    }
}
