using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BackEnd;
using UnityEngine;
using UniRx;
using UnityEditor;
using System;
using LitJson;
using UnityEngine.Events;

[DatabaseDependency(typeof(PlayerLevelDB), typeof(GuildDB), typeof(StageDB), typeof(RankDB),typeof(UserDeckDB),typeof(UserNemoDB),typeof(DailyDungeonDB),typeof(PlayerIconDB))]
public class UserDataDB : Database, IDatabaseLoad
{
    private Dictionary<string, string> myData = new Dictionary<string, string>();
    private Dictionary<string, JsonData> userCache = new Dictionary<string, JsonData>();

    
    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }


    public UserDataDB()
    {
        PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
        playerLevelDB.OnPlayerExpChange.Subscribe(_ => SaveMyPlayerLevel());
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        guildDB.OnMyGuildDataLoad.Subscribe(_ => SaveMyGuildData());
        guildDB.OnChangeRadeScore.Subscribe(_ => SaveMyGuildRadeScore());
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        stageDB.OnLastClearStageChanged.Subscribe(_ =>
        {
            SaveMyStageData();
            SavePVPDeck();
        });
        stageDB.OnRankDataSave.Subscribe(_ => SaveMyRank());
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        userDeckDB.OnDeckDataChange.Subscribe(_ => SaveMyBattlePower());
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        userNemoDB.OnAddNemo.Subscribe(_ => SaveMyNamoCount());
        DailyDungeonDB dailyDungeonDB = DatabaseCenter.Get<DailyDungeonDB>();
        dailyDungeonDB.OnLastClearStageChanged.Subscribe(_ => SaveMyDailyStageData());
        PlayerIconDB playerIconDB = DatabaseCenter.Get<PlayerIconDB>();
        playerIconDB.OnIconIDChanged.Subscribe(_ => SavePlayerIconData());
        PlayerTitleDB playerTitleDB = DatabaseCenter.Get<PlayerTitleDB>();
        playerTitleDB.OnTitleChanged.Subscribe(_ => SaveMyTitle());
        guildDB.OnSupportDeckChanged.Subscribe(_ => SaveSupportDeck());
        //SaveDefenceDeck();


        Debug.Log("succ유저 데이터 로드 완료");
        Progress = 1;
        OnTaskDone.OnNext(Unit.Default);
        if (OfflineMode.Enabled) return;
        SaveStartData_async(null);

    }
    private async void SaveStartData_async(EventArgs e)
    {
        await System.Threading.Tasks.Task.Delay(1000);
        SaveMyGuildData();
        SaveMyStageData();
        SaveMyRank();
        SaveMyPlayerLevel();
        SaveMyBattlePower();
        SaveMyNamoCount();
        SaveMyGuildRadeScore();
        SavePVPDeck();
        SaveMyDailyStageData();
        SavePlayerIconData();
        SaveMyTitle();
        SaveSupportDeck();
        return;
    }

    public Param AddData(string key, string value, Param param)
    {
        if(myData.ContainsKey(key))
        {
            if(myData[key] == value)
            {
            }
            else
            {
                myData[key] = value;
                param.Add(key, value);
            }
        }
        else
        {
            myData.Add(key, value);
            param.Add(key, value);
        }
        return param;
    }
    public void SaveSupportDeck()
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        Param param = new Param();
        param = AddData("SupportDeck", guildDB.GetSupportDeck(), param);
        BackEndTableManager.Instance.UpdateTable("ShowUserData", param);
    }
    public void SavePVPDeck()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        string deckData = PvpDeckConvert.CreatePvpDeck( userDeckDB.GetHighestBattlePointDeckType());
        Param param = new Param();
        param = AddData("PVPDeck", deckData, param);
        BackEndTableManager.Instance.UpdateTable("ShowUserData", param);
        // BackEndManager.Instance.UpdateAuthenticatedRowAsync("ShowUserData", param);
    }
    public void SaveDefenceDeck()
    {
        string deckData = PvpDeckConvert.CreatePvpDeck(UserDeckDB.DeckType.Pvp_Defense);
        Param param = new Param();
        param = AddData("DefenceDeck", deckData, param);
        BackEndTableManager.Instance.UpdateTable("ShowUserData", param);
        if (userCache.ContainsKey(Backend.PlayerInDate))
        {
            if (userCache[Backend.PlayerInDate].ContainsKey("DefenceDeck"))
            {
                userCache[Backend.PlayerInDate]["DefenceDeck"]["S"] = deckData;
            }
            // BackEndManager.Instance.UpdateAuthenticatedRowAsync("ShowUserData", param);
        }
    }
    public void SaveMyDailyStageData()
    {
        DailyDungeonDB dungeonDB = DatabaseCenter.Get<DailyDungeonDB>();
        Param param = new Param();
        param = AddData("DailyStage", dungeonDB.GetLastClearStage(DailyDungeonDB.DailyDungeonType.Slime).ToString() + "," +
        dungeonDB.GetLastClearStage(DailyDungeonDB.DailyDungeonType.Fight).ToString() + "," +
        dungeonDB.GetLastClearStage(DailyDungeonDB.DailyDungeonType.Devil).ToString()
        , param);
        BackEndTableManager.Instance.UpdateTable("ShowUserData", param);
        // BackEndManager.Instance.UpdateAuthenticatedRowAsync("ShowUserData", param);
    }
    public void SavePlayerIconData()
    {
        PlayerIconDB playerIconDB = DatabaseCenter.Get<PlayerIconDB>();
        Param param = new Param();
        param = AddData("PlayerIcon", playerIconDB.GetIconID().ToString(), param);
        BackEndTableManager.Instance.UpdateTable("ShowUserData", param);
    }
    public  void SaveMyGuildData()
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();

        Param param = new Param();

        param = AddData("GuildName", guildDB.myGuildData.guildName, param);
        BackEndTableManager.Instance.UpdateTable("ShowUserData", param);
        // BackEndManager.Instance.UpdateAuthenticatedRowAsync("ShowUserData", param);
    }
    public  void SaveMyStageData()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();

         Param param = new Param();

         param = AddData("LastStage", stageDB.GetLastClearStageData().world.ToString()+"-"+stageDB.GetLastClearStageData().stage.ToString(), param);
        BackEndTableManager.Instance.UpdateTable("ShowUserData", param);
        // BackEndManager.Instance.UpdateAuthenticatedRowAsync("ShowUserData", param);
    }
    public  void SaveMyRank()
    {
        RankDB rankDB = DatabaseCenter.Get<RankDB>();

         Param param = new Param();

        RankDB.RankData myRankData = rankDB.GetMyRankData();
        if (myRankData == null)
        {
            return;
        }
         param = AddData("StageRank", myRankData.rank+"위", param);
        BackEndTableManager.Instance.UpdateTable("ShowUserData", param);
        // BackEndManager.Instance.UpdateAuthenticatedRowAsync("ShowUserData", param);
    }
    public  void SaveMyPlayerLevel()
    {
        PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();

         Param param = new Param();

         param = AddData("PlayerLevel", playerLevelDB.GetPlayerLevel().ToString(), param);
         param = AddData("PlayerExp", playerLevelDB.GetPlayerExp().ToString(), param);
        BackEndTableManager.Instance.UpdateTable("ShowUserData", param);
        // BackEndManager.Instance.UpdateAuthenticatedRowAsync("ShowUserData", param);
    }
    public  void SaveMyBattlePower()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        int totalPower = 0;

        for(int i=0;i<userDeckDB.GetDeckData(userDeckDB.GetHighestBattlePointDeckType()).nemoPosition.Count;i++)
        {
            totalPower += NemoStatGetter.GetTotalPower(userDeckDB.GetDeckData(userDeckDB.GetHighestBattlePointDeckType()).nemoPosition.Keys.ToArray()[i]);
        }

         Param param = new Param();

         param = AddData("BattlePower", totalPower.ToString(), param);
        BackEndTableManager.Instance.UpdateTable("ShowUserData", param);
        // BackEndManager.Instance.UpdateAuthenticatedRowAsync("ShowUserData", param);
    }
    public void SaveMyNamoCount()
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
         Param param = new Param();

         param = AddData("NamoCount", userNemoDB.GetHasNemoCount().ToString(), param);
        BackEndTableManager.Instance.UpdateTable("ShowUserData", param);
        // BackEndManager.Instance.UpdateAuthenticatedRowAsync("ShowUserData", param);
    }
    public void SaveMyGuildRadeScore()
    {
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
         Param param = new Param();

         param = AddData("GuildRadeScore", guildDB.myGuildData.myGuildRadeScore.ToString(), param);
        BackEndTableManager.Instance.UpdateTable("ShowUserData", param);
        // BackEndManager.Instance.UpdateAuthenticatedRowAsync("ShowUserData", param);
    }
    public void SaveMyTitle()
    {
        PlayerTitleDB playerTitleDB = DatabaseCenter.Get<PlayerTitleDB>();
        Param param = new Param();

        param = AddData("CurrentTitleId", playerTitleDB.GetCurrentTitleId().ToString(), param);
        BackEndTableManager.Instance.UpdateTable("ShowUserData", param);
    }
    public int GetPlayerIcon(string indate)
    {
        var bro = GetPlayerAllData(indate);
        if (CheckData(bro, "PlayerIcon"))
        {
            return int.Parse(bro["PlayerIcon"]["S"].ToString());
        }
        return 1;
    }
    public string GetPlayerDefenceDeck(string indate)
    {
        var bro = GetPlayerAllData(indate);
        if (CheckData(bro, "DefenceDeck"))
        {
            return bro["DefenceDeck"]["S"].ToString();
        }
        return null;
    }
    public string GetPlayerPvpDeck(string indate)
    {
        var bro = GetPlayerAllData(indate);
        if (CheckData(bro, "PVPDeck"))
        {
            return bro["PVPDeck"]["S"].ToString();
        }
        return null;
    }
    public  int GetBattlePower(string indate)
    {
        var bro =  GetPlayerAllData(indate);
        if(CheckData(bro,"BattlePower"))
        {
            return int.Parse(bro["BattlePower"]["S"].ToString());
        }
        return 0;
    }
    public int GetPlayerLevel(string indate)
    {
        var bro =  GetPlayerAllData(indate);
        if(CheckData(bro,"PlayerLevel"))
        {
            return int.Parse(bro["PlayerLevel"]["S"].ToString());
        }  
        return 1;
    }
    public int GetPlayerExp(string indate)
    {
        var bro = GetPlayerAllData(indate);
        if(CheckData(bro,"PlayerExp"))
        {
            return int.Parse(bro["PlayerExp"]["S"].ToString());
        }
        return 0;
    }
    public JsonData GetPlayerAllData(string indate)
    {
        if (OfflineMode.Enabled) return default;
        //Debug.Log("GetPlayerAllData : " + indate);
        if(indate == null)
        {
            return null;
        }
        if(userCache.ContainsKey(indate))
        {
            return userCache[indate];
        }
        else
        {
            var bro = Backend.PlayerData.GetOtherData("ShowUserData", indate);
            if(bro.IsSuccess())
            {
                //Debug.Log("GetPlayerAllData Success : " + bro.GetReturnValuetoJSON()["rows"][0]["BattlePower"]["S"].ToString());
                if(bro.GetReturnValuetoJSON()["rows"].Count>0)
                {
                    userCache.Add(indate, bro.GetReturnValuetoJSON()["rows"][0]);
                    return userCache[indate];
                }
                else return null;
            }
            else return null;
        }
    }
    public string GetStageRank(string indate)
    {
        var bro = GetPlayerAllData(indate);
      if(CheckData(bro,"StageRank"))
        {
            return bro["StageRank"]["S"].ToString();
        }
        return "없음";
    }
    public string GetGuildName(string indate)
    {
        var bro = GetPlayerAllData(indate);
        if(CheckData(bro,"GuildName"))
        {
            return bro["GuildName"]["S"].ToString();
        }
        return "없음";
    }
    public string GetLastStage(string indate)
    {
        var bro =  GetPlayerAllData(indate);
        if(CheckData(bro,"LastStage"))
        {
            return bro["LastStage"]["S"].ToString();
        }
        return "1-1";
    }
    public int GetNamoCount(string indate)
    {
        var bro = GetPlayerAllData(indate);
        if (CheckData(bro,"NamoCount"))
        {
            return int.Parse(bro["NamoCount"]["S"].ToString());
        }
        else
        {
            return 0;
        }
    }
    public int[] GetDailyStage(string indate)
    {
        var bro = GetPlayerAllData(indate);
        if (CheckData(bro,"DailyStage"))
        {
            //int[] arr = bro["DailyStage"]["S"].ToString().Split(',');
            int[] arr = Array.ConvertAll(bro["DailyStage"]["S"].ToString().Split(','), int.Parse);
            return arr;
        }
        else
        {
            return new int[3]{1,1,1};
        }
    }
    public int GetRadeScore(string indate)
    {
        var bro = GetPlayerAllData(indate);
        if (CheckData(bro,"GuildRadeScore"))
        {
            return int.Parse(bro["GuildRadeScore"]["S"].ToString());
        }
        else
        {
            return 0;
        }
    }
    public int GetCurrentTitleId(string indate)
    {
        var bro = GetPlayerAllData(indate);
        if (CheckData(bro,"CurrentTitleId"))
        {
            return int.Parse(bro["CurrentTitleId"]["S"].ToString());
        }
        else
        {
            return 0;
        }
    }
    public string GetSupportDeck(string indate)
    {
        var bro = GetPlayerAllData(indate);
        if (CheckData(bro, "SupportDeck"))
        {
            return bro["SupportDeck"]["S"].ToString();
        }
        return null;
    }
    public bool CheckData(JsonData bro, string data)
    {
        if (bro != null)

            if (bro.ContainsKey(data))
            {
                if (bro[data].ContainsKey("S"))
                {
                    return true;
                }
            }


        return false;
    }
}