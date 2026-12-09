using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;
using LitJson;
using BackEnd;
using CodeStage.AntiCheat.ObscuredTypes;

[DatabaseDependency(typeof(StageInfoDatabase))]
public class DailyDungeonDB : WritableDatabase, IDatabaseLoad
{
    public enum DailyDungeonType
    {
        Slime,
        Fight,
        Devil
    }

    [System.Serializable]
    public class StageData
    {
        public (ObscuredInt slime,ObscuredInt fight,ObscuredInt devil) lastClearStage = (1,1,1);
        public Dictionary<string, int> starData = new Dictionary<string, int>();
        public Dictionary<int, int> adsCount = new Dictionary<int, int>();
    }

    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get { return progress; }
        set { progress = value; }
    }

    private StageData stageData = new StageData();

    public Subject<(int slime,int fight,int devil)> OnLastClearStageChanged = new Subject<(int slime,int fight,int devil)>();

    public static string LAST_CLEAR_STAGE_KEY = "lcstage";

    public DailyDungeonDB()
    {
        stageData = SaveDataManager.Instance.Get<StageData>("DailyDungeonDB");
        if(stageData.lastClearStage.slime <= 0)
        {
            stageData.lastClearStage.slime = 1;
        }
        if(stageData.lastClearStage.fight <= 0)
        {
            stageData.lastClearStage.fight = 1;
        }
        if(stageData.lastClearStage.devil <= 0)
        {
            stageData.lastClearStage.devil = 1;
        }
        OnLastClearStageChanged.OnNext(stageData.lastClearStage);
    }

    public void SetLastClearStage(DailyDungeonType type, int stage)
    {
        DailyDungeonInfoDB dailyDungeonInfoDB = DatabaseCenter.Get<DailyDungeonInfoDB>();

        stage++;
        switch (type)
        {
            case DailyDungeonType.Slime:
                EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.ClearSlimeDungeon, 1));
                break;
            case DailyDungeonType.Fight:
                break;
            case DailyDungeonType.Devil:
                break;
        }

        if(GetLastClearStage(type) >= stage)
        {
            return;
        }
        switch (type)
        {
            case DailyDungeonType.Slime:
                stageData.lastClearStage.slime = stage;
                break;
            case DailyDungeonType.Fight:
                stageData.lastClearStage.fight = stage;
                break;
            case DailyDungeonType.Devil:
                stageData.lastClearStage.devil = stage;
                break;
        }
        OnLastClearStageChanged.OnNext(stageData.lastClearStage);

        
        Param logParam = new Param();
        logParam.Add("type", type.ToString());
        logParam.Add("stage", GetLastClearStage(type));
        Backend.GameLog.InsertLogV2("dungeon_clear", logParam);
        SaveDataManager.Instance.SaveImmediately();
    }

    public bool IsClearedStage(DailyDungeonType type, int stage)
    {
        switch (type)
        {
            case DailyDungeonType.Slime:
                return stageData.lastClearStage.slime >= stage;
            case DailyDungeonType.Fight:
                return stageData.lastClearStage.fight >= stage;
            case DailyDungeonType.Devil:
                return stageData.lastClearStage.devil >= stage;
        }
        return false;
    }

    public int GetLastClearStage(DailyDungeonType type)
    {
        switch (type)
        {
            case DailyDungeonType.Slime:
                return stageData.lastClearStage.slime;
            case DailyDungeonType.Fight:
                return stageData.lastClearStage.fight;
            case DailyDungeonType.Devil:
                return stageData.lastClearStage.devil;
        }
        return 0;
    }
/*
    public bool IsToClearStage(int world, int stage)
    {
        StageInfoDatabase stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>();

        if (stageData.lastClearStage.world == 0)
        {
            return world == 1 && stage == 1;
        }
        string stageId = string.Concat(world, '-', stage);
        if (stageInfoDatabase.GetStageInfo(stageId).world == 0)
        {
            return world == stageData.lastClearStage.world + 1 && stage == 1;
        }
        return world == stageData.lastClearStage.world && stage == stageData.lastClearStage.stage + 1;
    }
*/

    public override void Load()
    {
    }
    public override void Save()
    {
        
    }

    public void AddAdsCount(DailyDungeonType type)
    {
        if (!stageData.adsCount.ContainsKey((int)type))
        {
            stageData.adsCount.Add((int)type, 0);
        }
        stageData.adsCount[(int)type]++;

        SaveDataManager.Instance.Save();
    }

    public int GetAdsCount(DailyDungeonType type)
    {
        if (stageData.adsCount.ContainsKey((int)type))
        {
            return stageData.adsCount[(int)type];
        }
        return 0;
    }

    public void ResetAds()
    {
        stageData.adsCount.Clear();
        SaveDataManager.Instance.Save();
    }

    public int GetMaxAdsCount(DailyDungeonType type)
    {
        return 1;
    }
}
