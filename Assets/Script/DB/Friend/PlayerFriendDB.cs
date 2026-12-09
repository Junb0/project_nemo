using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using BackEnd;
using LitJson;
using Google.MiniJSON;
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
        if (OfflineMode.Enabled) return;
        LoadFriendData();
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
        if (OfflineMode.Enabled) return default;
        var bro = Backend.Social.GetUserInfoByInDate(indate);
        if(bro.IsSuccess() == false)
        {
            return new PlayerFriendData();
        }
        JsonData jsonData = bro.GetReturnValuetoJSON();
        PlayerFriendData data = new PlayerFriendData();
        data.playerNickname = jsonData["row"]["nickname"].ToString();
        data.playerIndate = jsonData["row"]["inDate"].ToString();
        data.playerLastLogin = jsonData["row"]["lastLogin"].ToString();
        return data;
    }
    public void GetPlayerDataAsync(string indate,UnityAction<PlayerFriendData> action)
    {
        if (OfflineMode.Enabled) return;
        SendQueue.Enqueue(Backend.Social.GetUserInfoByInDate, indate, (callback) =>
        {
            if(callback.IsSuccess() == false)
            {
                Debug.LogError("Failed to get player data: " + callback.GetErrorCode() + " - " + callback.GetMessage());
                return;
            }
            JsonData jsonData = callback.GetReturnValuetoJSON();
            PlayerFriendData data = new PlayerFriendData();
            data.playerNickname = jsonData["row"]["nickname"].ToString();
            data.playerIndate = jsonData["row"]["inDate"].ToString();
            data.playerLastLogin = jsonData["row"]["lastLogin"].ToString();
            action(data);
        });
    }

    public void LoadFriendData()
    {
        if (OfflineMode.Enabled) return;
        SendQueue.Enqueue(Backend.Friend.GetFriendList,bro =>
        {
            if (bro.IsSuccess() == false)
            {
                return;
            }
            JsonData jsonData = bro.GetReturnValuetoJSON()["rows"];

            if (jsonData == null)
            {
                return;
            }

            playerFriendData.Clear();
            for (int i = 0; i < jsonData.Count; i++)
            {
                PlayerFriendData data = new PlayerFriendData();
                data.playerNickname = jsonData[i]["nickname"]["S"].ToString();
                data.playerIndate = jsonData[i]["inDate"]["S"].ToString();
                data.playerLastLogin = jsonData[i]["lastLogin"]["S"].ToString();
                playerFriendData.Add(data);
            }

            Progress = 1;
            OnTaskDone.OnNext(Unit.Default);
            Debug.Log("Succsess Friend DB");
        });
    }
    public void LoadFriendDataAsync(UnityAction action)
    {
        if (OfflineMode.Enabled) return;
        SendQueue.Enqueue(Backend.Friend.GetFriendList, (callback) => OnLoadFriendDataAsync(callback,action));
    }
    private void OnLoadFriendDataAsync(BackendReturnObject bro,UnityAction callback)
    {
        if(bro.IsSuccess() == false)
        {
            return;
        }
        
        JsonData jsonData = bro.GetReturnValuetoJSON()["rows"];
        playerFriendData.Clear();
        for(int i=0;i<jsonData.Count;i++)
        {
            PlayerFriendData data = new PlayerFriendData();
            data.playerNickname = jsonData[i]["nickname"]["S"].ToString();
            data.playerIndate = jsonData[i]["inDate"]["S"].ToString();
            data.playerLastLogin = jsonData[i]["lastLogin"]["S"].ToString();
            playerFriendData.Add(data);
        }
        Debug.Log(jsonData.Count);
        callback();
    }
    public override void Load()
    {
        
    }

    public override void Save()
    {
        
    }
}
