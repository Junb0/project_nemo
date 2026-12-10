using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;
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
        // 스팀판: 오프라인이라 서버 호출을 지웠다(docs/steam/PLAN.md 1-6).
        return;
    }
}

