using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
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
                    myScore = guildDB.GetGuildMemberScore(OfflinePlayer.UserInDate);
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
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
}
    
    