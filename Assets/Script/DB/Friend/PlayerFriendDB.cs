using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.Events;

public class PlayerFriendDB : WritableDatabase, IDatabaseLoad
{
    public struct PlayerFriendData
    {
        public string playerNickname;
        public string playerIndate;
        public string playerLastLogin;
    }
    public List<PlayerFriendData> playerFriendData;


    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get { return progress; }
        set { progress = value; }
    }


    public readonly Subject<int> OnPlayerLevelUp = new Subject<int>();
    public readonly Subject<int> OnPlayerExpChange = new Subject<int>();
    public PlayerFriendDB()
    {
        playerFriendData = new List<PlayerFriendData>();
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
    public bool IsFriend(string indate)
    {
        for (int i = 0; i < playerFriendData.Count; i++)
        {
            if (playerFriendData[i].playerIndate == indate)
            {
                return true;
            }
        }
        return false;
    }
    public PlayerFriendData GetPlayerData(string indate)
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return default;
    }
    public void GetPlayerDataAsync(string indate,UnityAction<PlayerFriendData> action)
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }

    public void LoadFriendData()
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
    public void LoadFriendDataAsync(UnityAction action)
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
    public override void Load()
    {
        
    }

    public override void Save()
    {
        
    }
}
