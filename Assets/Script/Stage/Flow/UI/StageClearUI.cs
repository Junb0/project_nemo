using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

public class StageClearUI : MonoBehaviour
{
    [SerializeField] private StageResultNemoUI stageResultNemoUI;
    [SerializeField] private NamoDeckCreate nemoDeckCreate;
    [SerializeField] private ItemIconUI[] rewards;
    private int world;
    private int stage;
    public void Open(int world, int stage)
    {
        this.world = world;
        this.stage = stage;
        SetReward();
        gameObject.SetActive(true);
    }

    public void SetReward()
    {
        StageInfoDatabase stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>();
        // StageInfoDatabase.StageInfo stageInfo = stageInfoDatabase.GetStageInfo(world, stage);

        // StageDB stageDB = DatabaseCenter.Get<StageDB>();
        // bool isFirstClear = !stageDB.IsClearedStage(world, stage);

        // GoldDB goldDB = DatabaseCenter.Get<GoldDB>();
        // DiaDB diaDB = DatabaseCenter.Get<DiaDB>();
        
        // rewards[0].gameObject.SetActive(isFirstClear);
        // rewards[1].gameObject.SetActive(isFirstClear);
        
        // rewards[0].SetItem(1, stageInfo.reward.firstDia);
        // rewards[1].SetItem(stageInfo.reward.firstNemo.nemo, stageInfo.reward.firstNemo.count);
        // rewards[2].SetItem(2, stageInfo.reward.gold);
        // rewards[3].SetItem(3, stageInfo.reward.playerExp);

        // SetNemoExp(stageInfo.reward.nemoExp);
        // SetPlayerExp(stageInfo.reward.playerExp);

        // for(int i = 5; i < rewards.Length; ++i)
        // {
        //     rewards[i].gameObject.SetActive(false);
        // }
    
        // if(isFirstClear)
        // {
        //     diaDB.Data.Add(stageInfo.reward.firstDia);
        // }
        
        // goldDB.Data.Add(stageInfo.reward.gold);
    }
    

    // public void SetNemoExp(int exp)
    // {
    //     UserNemoDB nemoDB = DatabaseCenter.Get<UserNemoDB>();
        
    //     int[] values = nemoDeckCreate.NamoKeyDic.Values.ToArray();

    //     stageResultNemoUI.DoLevelSimulation(values, 
    //         values.Select(x => nemoDB.GetNemoData(x).level).ToArray(),
    //         values.Select(x => nemoDB.GetNemoData(x).exp).ToArray(),
    //         values.Select(x => exp).ToArray());
        
    //     for(int i = 0; i < values.Length; ++i)
    //     {
    //         nemoDB.AddNemoExp(values[i], exp);
    //     }
    // }

    public void OnClick()
    {
        // SceneManager.LoadScene(1);
        BattlePullingManager.ClearPulling();
        Timer.StopAll();
        SceneManager.UnloadSceneAsync(3);
        SceneManager.LoadScene(2, LoadSceneMode.Additive);
    }
}
