using LitJson;
using System;
using System.Collections.Generic;
using UnityEngine;
// using GooglePlayGames;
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
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
    public JsonData GetAuthenticatedRow(string tableName, bool cacheData = true)
    {
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return null;
    }
}