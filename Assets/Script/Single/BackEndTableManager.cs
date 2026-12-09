using System;
using System.Collections.Generic;
using UnityEngine;
// using GooglePlayGames;
using BackEnd;
using LitJson;
using UnityEngine.Events;
using UniRx;

public class BackEndTableManager : MonoBehaviour
{
    public static BackEndTableManager Instance
    {
        get
        { return instance; }
    }
    public BackEndTableManager()
    {
        recordCache = new Dictionary<string, JsonData>();
        instance = this;
    }
    private static BackEndTableManager instance = null;
    private Dictionary<string, JsonData> recordCache;
    public void UpdateTable(string tableName, Param param)
    {
        if (OfflineMode.Enabled) return;
#if UNITY_EDITOR
        if (GoldenMasterFixture.BlocksServerWrites)
        {
            Debug.Log($"[GoldenMaster] fixture 모드라 {tableName} 쓰기를 막았습니다.");
            return;
        }
#endif
        JsonData row = GetAuthenticatedRow(tableName);
        string inDate = row["inDate"]["S"].ToString();

        recordCache.Remove(tableName);
        BackendReturnObject obj = Backend.GameData.UpdateV2(tableName, inDate, Backend.UserInDate, param);

        //OnUpdateAuthenticatedRow(tableName, obj);
    }
    public JsonData GetAuthenticatedRow(string tableName, bool cacheData = true)
    {
        if (OfflineMode.Enabled) return null;
        JsonData output;
        recordCache.TryGetValue(tableName, out output);

        if (output == null || !cacheData)
        {
            BackendReturnObject obj = Backend.GameData.GetMyData(tableName, new Where());

            if (!obj.IsSuccess())
            {
                return null;
            }

            if (obj.Rows().Count == 0)
            {
                Debug.LogWarning("The requested rows are not exist, creating new rows...");

                InsertAuthenticatedRow(tableName);
                return GetAuthenticatedRow(tableName, cacheData);
            }

            output = obj.Rows()[0];

            if (cacheData)
                recordCache.Add(tableName, output);
        }

        return output;
    }
    public void InsertAuthenticatedRow(string tableName)
    {
        BackendReturnObject obj = Backend.GameData.Insert(tableName);
    }
}