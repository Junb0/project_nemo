
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using BackEnd;

public class PlayerIconDB : WritableDatabase
{
    [System.Serializable]
    public class SaveData
    {
        public int iconID;
        public SaveData()
        {
            iconID = 1;
        }
    }

    private SaveData saveData = new SaveData();

    public Subject<int> OnIconIDChanged = new Subject<int>();


    public PlayerIconDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("PlayerIconDB");
    }
    public int GetIconID()
    {
        return saveData.iconID;
    }
    public void SetIconID(int id)
    {
        saveData.iconID = id;
        OnIconIDChanged.OnNext(id);
        SaveDataManager.Instance.Save();
    }


    public override void Load()
    {
        
    }

    public override void Save()
    {
        
    }
}
