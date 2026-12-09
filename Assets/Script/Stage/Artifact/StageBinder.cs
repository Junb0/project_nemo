using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class StageBinder : MonoBehaviour
{
    public static StageBlessingController stageBlessingController;
    public static StageTraitController stageTraitController;
    public static NamoDeckCreate namoDeckCreate;
    public static StageScrollController stageScrollController;
    public static NormalStageSystem normalStageSystem;
    public static StageArtifactController stageArtifactController;
    public static ManaShopSystem manaShopSystem;
    public static StageBattleWaveSystem stageActSystem;
    public static StageRewardArtifact stageRewardArtifact;
    public static StageRewardSystem stageRewardSystem;
    public static StageEventSystem stageEventSystem;
    public static DailySystem dailySystem;
    public static StageRewardUI stageRewardUI;

    public static BlessingSelect blessingSelect;
    public static ActClear actClear;
    private void Awake()
    {
        stageBlessingController = GameObject.Find("Stage").GetComponent<StageBlessingController>();
        stageTraitController = GameObject.Find("Stage").GetComponent<StageTraitController>();
        namoDeckCreate = GameObject.Find("NamoBattleManager").GetComponent<NamoDeckCreate>();
        stageScrollController = GameObject.Find("Stage").GetComponent<StageScrollController>();
        normalStageSystem = GameObject.Find("Stage").GetComponent<NormalStageSystem>();
        stageRewardSystem = GameObject.Find("Stage").GetComponent<StageRewardSystem>();
        stageEventSystem = GameObject.Find("Stage").GetComponent<StageEventSystem>();
        stageRewardUI = GameObject.Find("RewardUI").GetComponent<StageRewardUI>();
        stageArtifactController = GameObject.Find("Stage").GetComponent<StageArtifactController>();
        stageRewardArtifact = GameObject.Find("SelectArtifact").GetComponent<StageRewardArtifact>();
        manaShopSystem = GameObject.Find("ArtifactCanvas").GetComponent<ManaShopSystem>();
        stageActSystem = GameObject.Find("Stage").GetComponent<StageBattleWaveSystem>();
        dailySystem = GameObject.Find("Stage").GetComponent<DailySystem>();
        blessingSelect = GameObject.Find("ChooseBless").GetComponent<BlessingSelect>();
        actClear = GameObject.Find("ActClear").GetComponent<ActClear>();
        
        Debug.Log(stageBlessingController);
        Debug.Log(stageTraitController);
        Debug.Log(namoDeckCreate);
        Debug.Log(stageScrollController);
        Debug.Log(normalStageSystem);
        Debug.Log(stageArtifactController);
        Debug.Log(manaShopSystem);
        Debug.Log(stageActSystem);
        Debug.Log(blessingSelect);
        Debug.Log(actClear);
        Debug.Log(stageRewardUI);


    }

}
