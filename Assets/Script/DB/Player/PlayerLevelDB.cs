using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using BackEnd;
using LitJson;
using CodeStage.AntiCheat.ObscuredTypes;

public class PlayerLevelDB : WritableDatabase, IDatabaseLoad
{
    [System.Serializable]
    public class PlayerLevelData
    {
        public ObscuredInt level = 1;
        public ObscuredInt exp = 0;
    }
    public static string TABLE_NAME = "Player";
    private PlayerLevelData playerLevelData;

    public readonly Subject<int> OnPlayerLevelUp = new Subject<int>();
    public readonly Subject<int> OnPlayerExpChange = new Subject<int>();

    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }


    public PlayerLevelDB()
    {
        playerLevelData = SaveDataManager.Instance.Get<PlayerLevelData>("PlayerLevelDB");
    }

    public int GetPlayerLevel()
    {
        return playerLevelData.level;
    }

    public int GetPlayerExp()
    {
        return playerLevelData.exp;
    }

    public void SetPlayerLevel(int level, int exp)
    {
        // if(playerLevelData.level < level)
        // {
        // }

        int beforeLevel = playerLevelData.level;

        playerLevelData.level = level;
        playerLevelData.exp = exp;

        for(int i = beforeLevel + 1; i <= level; i++)
        {
            LevelUpReward(level);
        }
        if (level > beforeLevel)
        {
            AnalyticsLog.Event("player_level_up", new Firebase.Analytics.Parameter("level", (long)level));
            AnalyticsLog.UserProperty("player_level", level.ToString());
        }
        OnPlayerLevelUp.OnNext(level);
    }

    public void LevelUpReward(int targetLevel)
    {
        // LabTreePointDB labTreePointDB = DatabaseCenter.Get<LabTreePointDB>();
        // if(labTreePointDB != null)
        // {
        //     labTreePointDB.Data.Add(1);
        // }

        PlayerLevelInfoDatabase playerLevelInfoDatabase = DatabaseCenter.Get<PlayerLevelInfoDatabase>();
        PlayerLevelInfoDatabase.PlayerLevelInfo playerLevelInfo = playerLevelInfoDatabase.GetPlayerLevelInfo(targetLevel);

        // ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        // itemsDB.AddItem(16, playerLevelInfo.maxStamina);
    }


    public override void Load()
    {
        
    }

    public override void Save()
    {
        
    }
}
