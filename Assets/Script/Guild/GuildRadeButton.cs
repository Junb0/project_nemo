using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Zenject;
using UnityEngine.SceneManagement;

public class GuildRadeButton : MonoBehaviour
{
    
    [Inject] private SceneLoadingSystem sceneLoadingSystem;
    public void OnClick()
    {
        NormalStageSystem.STAGE_KEY = "1100-1";
        NormalStageSystem.STAGE_TYPE = StageType.STAGE;
        NormalStageSystem.STAGE_SEED = Random.Range(0, int.MaxValue);
        string infoString = NormalStageSystem.STAGE_KEY;
        StageFlowController.SetStageKey(infoString, 1100, 1, infoString, new StageFlowData()
        {
            stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>(),
            targetStageDB = DatabaseCenter.Get<StageDB>()
        });
        sceneLoadingSystem.StartLoad(2, 3);
    }
}