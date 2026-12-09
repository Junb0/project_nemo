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
using CodeStage.AntiCheat.Storage;

public class TowerDB : Database
{
    public class SaveData
    {
        public int towerLastClearFloor;
        public SaveData()
        {
            towerLastClearFloor = 0;
        }
    }

    private SaveData saveData = new SaveData();
    public StageProgressData stageProgressData;
    public Subject<Unit> OnRankDataSave = new Subject<Unit>();
    public TowerDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("TowerDB");
    }
    public void Save()
    {
    }
    public void Load()
    {
    }
    public int GetTowerLastClearFloor()
    {
        return saveData.towerLastClearFloor;
    }
    public void SaveTowerLastClearFloor(int floor)
    {
        saveData.towerLastClearFloor = floor;
        RankSave();
        SaveDataManager.Instance.Save();
    }
    public void RankSave()
    {
        if (OfflineMode.Enabled) return;
        Param param = new Param();
        long score = 9999999999;
        score -= (long)(BackEndManager.Instance.GetRealServerTime() - System.DateTime.Parse("2024-08-01")).TotalMinutes;

        param.Add("score", (long)(GetTowerLastClearFloor() * (long)10000000000 + score));

        string rowIndate = string.Empty;

        var bro = Backend.GameData.Get("Tower", new Where());
        if (bro.IsSuccess())
        {
            if (bro.FlattenRows().Count > 0)
            {
                rowIndate = bro.FlattenRows()[0]["inDate"].ToString();
            }
            else
            {
                var bro2 = Backend.GameData.Insert("Tower", param);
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
        
        Backend.URank.User.UpdateUserScore(RankDB.TOWERRANK_UUID, "Tower", rowIndate, param);


        //로그
        Param logParam = new Param();
        logParam.Add("tower", (int)GetTowerLastClearFloor());
        OfflineGameLog.InsertLogV2("tower_clear", logParam);
    }
}

