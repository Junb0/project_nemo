using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;
using LitJson;
using BackEnd;
using System;
using CodeStage.AntiCheat.ObscuredTypes;
using System.Numerics;

[DatabaseDependency(typeof(StageInfoDatabase))]
public class StageDB : WritableDatabase, IDatabaseLoad
{
    [System.Serializable]
    public class StageData
    {
        public (ObscuredInt world, ObscuredInt stage) lastClearStage = (1, 0);
        public ObscuredInt lastClearWave = 0;
        public Dictionary<string, int> starData = new Dictionary<string, int>();
    }

    protected StageData stageData = new StageData();

    public Subject<(int world, int stage)> OnLastClearStageChanged = new Subject<(int world, int stage)>();
    public Subject<Unit> OnRankDataSave = new Subject<Unit>();

    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }

    protected string saveKey = "StageDB";
    protected string tableName = "Stage";
    protected string logName = "stage_clear";

    public static int[] MAX_STAGE_PER_WORLD = new int[] { 30, 30, 100, 100};


    public StageDB() 
    {
        stageData = SaveDataManager.Instance.Get<StageData>(saveKey);
    }
    public virtual void RankSave(bool hardMode)
    {
        // 오프라인: 서버 랭킹 등록 없이 저장만 한다.
        if (OfflineMode.Enabled) { SaveDataManager.Instance.Save(); return; }
        Param param = new Param();
        long score = 9999999999;
        score -= (long)(BackEndManager.Instance.GetRealServerTime() - System.DateTime.Parse("2024-08-01")).TotalMinutes;

        if(hardMode)
        {
            param.Add("score", (long)((stageData.lastClearStage.world - 1) * 100 + (long)stageData.lastClearStage.stage) * (long)10000000000 + score);
        }
        else
        {
            param.Add("score", (long)((stageData.lastClearStage.world - 1) * 100 + (long)stageData.lastClearStage.stage) * (long)10000000000 + score);
        }

        string rowIndate = string.Empty;

        var bro = Backend.GameData.Get(tableName, new Where());
        if (bro.IsSuccess())
        {
            if (bro.FlattenRows().Count > 0)
            {
                rowIndate = bro.FlattenRows()[0]["inDate"].ToString();
            }
            else
            {
                var bro2 = Backend.GameData.Insert(tableName, param);
                if (bro2.IsSuccess())
                {
                    rowIndate = bro2.GetInDate();
                }
                else
                {
                    return;
                }
            }
        }
        else
        {
            return;
        }
        OnRankDataSave.OnNext(Unit.Default);
        
        if(hardMode)
        {
            Backend.URank.User.UpdateUserScore(RankDB.STAGEHARDRANK_UUID, tableName, rowIndate, param);
            //로그
            Param logParam = new Param();
            logParam.Add("world", (int)stageData.lastClearStage.world);
            logParam.Add("stage", (int)stageData.lastClearStage.stage);
            OfflineGameLog.InsertLogV2("hard_clear", logParam);
        }
        else
        {
            Backend.URank.User.UpdateUserScore(RankDB.STAGERANK_UUID, tableName, rowIndate, param);
            //로그
            Param logParam = new Param();
            logParam.Add("world", (int)stageData.lastClearStage.world);
            logParam.Add("stage", (int)stageData.lastClearStage.stage);
            OfflineGameLog.InsertLogV2(logName, logParam);
        }

    }
    public void SaveStarData(string stageId, int star)
    {
        stageData.starData[stageId] = star;
    }
    public int GetStarData(string stageId)
    {
        if (stageData.starData.ContainsKey(stageId))
        {
            return stageData.starData[stageId];
        }
        return 0;
    }

    public (int, int) GetLastClearWorldAndStage()
    {
        return (stageData.lastClearStage.world, stageData.lastClearStage.stage);
    }
    public (int world, int stage) GetLastClearStageData()
    {
        return stageData.lastClearStage;
    }

    public void SetLastClearStage(int world, int stage, bool hardMode,bool rankUpdate = true)
    {
        stageData.lastClearStage = (world, stage);
        stageData.lastClearWave = 0;
        if(rankUpdate)
        {
            RankSave(hardMode);
        }
        OnLastClearStageChanged.OnNext(stageData.lastClearStage);
        
        SaveDataManager.Instance.SaveImmediately();
    }

    public void SetClearStar(int world, int stage, int star)
    {
        string stageId = "star" + string.Concat(world, '-', stage);
        if (GetStarData(stageId) < star)
        {
            SaveStarData(stageId, star);
        }
    }
    
    public void ResetClearWave()
    {
        stageData.lastClearWave = 0;
    }

    public void SetClearWave(int world, int stage, int wave)
    {
        if(stageData.lastClearStage.world == world)
        {
            if(stageData.lastClearStage.stage < stage)
            {
                if(stageData.lastClearWave < wave)
                {
                    stageData.lastClearWave = wave;
                }
            }
        }
        else if(stageData.lastClearStage.world < world)
        {
            if(stageData.lastClearWave < wave)
            {
                stageData.lastClearWave = wave;
            }
        }
    }

    public int GetClearWave(int world, int stage)
    {
        if (stageData.lastClearStage.world == world && stageData.lastClearStage.stage == stage)
        {
            return stageData.lastClearWave;
        }
        return 0;
    }

    public bool IsClearedStage(int world, int stage)
    {
        if (stageData.lastClearStage.world > world)
        {
            return true;
        }
        else if (stageData.lastClearStage.world == world)
        {
            if (stageData.lastClearStage.stage >= stage)
            {
                return true;
            }
        }

        return false;
    }

    public bool IsToClearStage(int world, int stage, StageInfoDatabase stageInfoDatabase)
    {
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

    public class StageReward
    {
        public List<ItemArgs> items = new List<ItemArgs>();

    }

    public StageReward ClaimSkipReward(int world, int stage, StageInfoDatabase stageInfoDatabase)
    {
        StageReward stageReward = new StageReward();

        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        string stageinfoKey = world.ToString() + "-" + stage.ToString();
        StageInfoDatabase.StageInfo stageInfo = stageInfoDatabase.GetStageInfo(stageinfoKey);

        List<ItemArgs> items = new List<ItemArgs>();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        KeyValuePair<int, ItemsData>[] itemRewards = stageInfo.reward.GetRandomReward(false);
        foreach (var item in itemRewards)
        {
            items.Add(new ItemArgs(item.Key, item.Value.value));
        }
        int gold = stageInfoDatabase.GetStageInfo(stageinfoKey).reward.goldRange.x;

        items.Add(new ItemArgs(11, gold));
        itemsDB.AddItem(items);

        stageReward.items = items;
        
        //경험치
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();

        int[] ids = userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType()).nemoPosition.Keys.ToArray();

        PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
        PlayerLevelInfoDatabase playerLevelInfoDatabase = DatabaseCenter.Get<PlayerLevelInfoDatabase>();

        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        float addExpPercentage = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.AddNemoEXP).value1 / 100f;

        for(int i = 0; i < ids.Length; ++i)
        {
            UserNemoDB.NemoData userNemoData = userNemoDB.GetNemoData(ids[i]);
            int beforeLevel = userNemoData.level;
            BigInteger beforeExp = userNemoData.exp;
            int afterLevel = beforeLevel;
            BigInteger afterExp = beforeExp + (stageInfo.reward.nemoExp + (int)(stageInfo.reward.nemoExp * addExpPercentage));

            nemoInfoDatabase.ValidateLevelUp(ref afterLevel, ref afterExp);

            userNemoDB.SetLevel(ids[i], afterLevel);
            userNemoDB.SetExp(ids[i], afterExp);
        }

        int beforePlayerLevel = playerLevelDB.GetPlayerLevel();
        int beforePlayerExp = playerLevelDB.GetPlayerExp();
        int afterPlayerLevel = beforePlayerLevel;
        int afterPlayerExp = beforePlayerExp + stageInfo.reward.playerExp;

        playerLevelInfoDatabase.ValidateLevelUp(ref afterPlayerLevel, ref afterPlayerExp);
        playerLevelDB.SetPlayerLevel(afterPlayerLevel, afterPlayerExp);
        SaveDataManager.Instance.SaveImmediately();
        
        if(NormalStageSystem.STAGE_TYPE == StageType.STAGE)
        {
            EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Stage_clear, 1));
        }

        return stageReward;
    }


    public override void Load()
    {
        //LoadStarData();
    }
    public override void Save()
    {
        
    }
}
