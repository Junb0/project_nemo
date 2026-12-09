using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using BackEnd;
using LitJson;
using Google.MiniJSON;
using UnityEngine.Events;

[DatabaseDependency(typeof(GuildDB))]
public class GuildRadeDB : Database, IDatabaseLoad
{
    [System.Serializable]
    public class SaveData
    {
        public int myScore;
        public string supportDeck;
    }

    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private int myScore = 0;
    public int MyScore
    {
        get
        {
            if (myScore == 0)
            {
                GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
                int myScore = guildDB.myGuildData.myGuildRadeScore;
                if (myScore == -1)
                {
                    myScore = guildDB.GetGuildMemberScore(Backend.UserInDate);
                }
                return myScore;
            }
            return myScore;
        }
    }
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }
    public GuildRadeDB()
    {
    }

    public void ResetRadeData()
    {
        myScore = -1;
        SaveRadeData(0);
    }

    public void SaveRadeData(int score)
    {
        if(score > MyScore)
        {
            myScore = score;
        }
        else
        {
            return;
        }
        GuildDB guildDB = DatabaseCenter.Get<GuildDB>();
        guildDB.myGuildData.myGuildRadeScore = myScore;
        if (OfflineMode.Enabled) return;

        string rankTableName = "GuildRadeScore";
        string key = "019746bf-f069-7d9f-8ef1-89cf9f5fbfe4";
        Param param = new Param();

        param.Add("score", score);

        string rowIndate = string.Empty;

        var bro = Backend.GameData.Get(rankTableName, new Where());
        if (bro.IsSuccess())
        {
            if (bro.FlattenRows().Count > 0)
            {
                rowIndate = bro.FlattenRows()[0]["inDate"].ToString();
            }
            else
            {
                var bro2 = Backend.GameData.Insert(rankTableName, param);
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
        Backend.Leaderboard.User.UpdateMyDataAndRefreshLeaderboard(key, rankTableName, rowIndate, param);

        guildDB.UpdateGuildAllRadeScore();
    }
}
    
    