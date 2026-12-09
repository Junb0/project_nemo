using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using BackEnd;

[DatabaseDependency(typeof(PlayerTitleInfoDatabase))]
public class PlayerTitleDB : WritableDatabase, IDatabaseLoad
{
    [System.Serializable]
    public class SaveData
    {
        public int currentTitleId; // Default title ID
        public Dictionary<int, bool> hasTitleDic = new Dictionary<int, bool>();
        public SaveData()
        {
            currentTitleId = 0; // Default title ID
            // Initialize with default titles if necessary
            hasTitleDic.Add(0, true);
            hasTitleDic.Add(10, true);
            hasTitleDic.Add(11, true);
            hasTitleDic.Add(12, true);
            // Add more titles as needed
        }
    }

    private SaveData saveData;

    public Dictionary<int, bool> GetHasTitleDic()
    {
        return saveData.hasTitleDic;
    }

    public static string TABLE_NAME = "Title";
    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }


    public Subject<int> OnTitleGet = new Subject<int>();

    public PlayerTitleDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("PlayerTitleDB");
        if (saveData == null)
        {
            saveData = new SaveData();
        }

        ParseTitle();
    }

    public Subject<int> OnTitleChanged = new Subject<int>();
    public Subject<Unit> OnTitleListChanged = new Subject<Unit>();

    public bool IsTitle(int titleId)
    {
        if (saveData.hasTitleDic.ContainsKey(titleId))
        {
            return saveData.hasTitleDic[titleId];
        }
        return false;
    }
    public int GetCurrentTitleId()
    {
        return saveData.currentTitleId;
    }
    public void SetCurrentTitleId(int titleId)
    {
        if (saveData.hasTitleDic.ContainsKey(titleId))
        {
            saveData.currentTitleId = titleId;
            OnTitleChanged.OnNext(titleId);
            SaveDataManager.Instance.Save();
        }
        else
        {
            Debug.LogWarning("Title ID not found in hasTitleDic: " + titleId);
        }
    }
    public void AddTitle(int titleId)
    {
        if (!saveData.hasTitleDic.ContainsKey(titleId))
        {
            saveData.hasTitleDic.Add(titleId, true);
            OnTitleListChanged.OnNext(Unit.Default);
            SaveDataManager.Instance.Save();
            OnTitleGet.OnNext(titleId);
        }
    }

    public void ParseTitle()
    {
        List<int> removeTitle = new List<int>();
        removeTitle.Add(121);
        removeTitle.Add(122);
        removeTitle.Add(123);
        removeTitle.Add(124);
        removeTitle.Add(125);
        removeTitle.Add(126);
        removeTitle.Add(127);
        removeTitle.Add(220);

        foreach (var titleId in removeTitle)
        {
            if (saveData.hasTitleDic.ContainsKey(titleId))
            {
                saveData.hasTitleDic.Remove(titleId);
            }
        }

        if (removeTitle.Contains( GetCurrentTitleId() ))
        {
            SetCurrentTitleId(0);
        }
    }


    public override void Load()
    {

    }

    public override void Save()
    {
        
    }
}
