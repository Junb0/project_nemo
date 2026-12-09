using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UniRx;
using UnityEngine;

public class AnotherWorldStageSystem
{
    [System.Serializable]
    public class SaveData
    {
        public int lastClear = 0;
    }

    private SaveData saveData;

    public static int MAX_STAGE = 50;
    public static int TICKET_MAX = 5;
    public static int PASS_ACTIVE_TICKET_MAX = 8;
    public static int TICKET_ID = 126;

    private static AnotherWorldStageSystem instance;

    public Subject<int> OnClearStage = new Subject<int>();

    private bool isActivePass = false;

    public AnotherWorldStageSystem(PeriodicResetHandler periodicResetHandler, bool isActivePass, int saveVersion)
    {
        this.isActivePass = isActivePass;
        // if(isActivePass)
        // {
        //     SetActivePass();
        // }
        saveData = SaveDataManager.Instance.Get<SaveData>("AN_Stage" + saveVersion);
        instance = this;

    }

    public void SetActivePass()
    {
        isActivePass = true;
        TICKET_MAX = PASS_ACTIVE_TICKET_MAX;
    }

    public void ClearStage(int stage)
    {
        if(stage == saveData.lastClear + 1 && stage <= MAX_STAGE)
        {
            saveData.lastClear = stage;
            SaveDataManager.Instance.SaveImmediately();
        
            OnClearStage.OnNext(stage);
        }
    }

    public static void ClearStageStatic(int stage)
    {
        if(instance != null)
        {
            instance.ClearStage(stage);
        }
    }

    public int GetLastClearStage()
    {
        return saveData.lastClear;
    }

    public void Debug_SetLastClearStage(int stage)
    {
        saveData.lastClear = stage;
        SaveDataManager.Instance.SaveImmediately();
    }
}
