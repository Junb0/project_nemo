using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using BackEnd;
using LitJson;

[DatabaseDependency(typeof(LabTreeInfoDatabase), typeof(OutGameValueInfoDatabase))]
public class LabTreeDB : WritableDatabase, IDatabaseLoad
{
    [System.Serializable]
    public class LabTreeData
    {
        public int labTreeId;
        public int labTreeLevel;
    }
    
    [System.Serializable]
    public class SaveData
    {
        public Dictionary<int, LabTreeData> labTreeData = new Dictionary<int, LabTreeData>();
    }

    private SaveData saveData;
    public readonly Subject<int> OnLabTreeLevelUp = new Subject<int>();
    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }

    public LabTreeDB()
    {
        // saveData = SaveDataManager.Instance.Get<SaveData>("LabTreeDB");
    }

    public int GetTotalLevel()
    {
        int totalLevel = 0;
        foreach(var data in saveData.labTreeData)
        {
            totalLevel += data.Value.labTreeLevel;
        }

        return totalLevel;
    }

    public void InitOutGameValue()
    {
        OutGameValueInfoDatabase outGameValueInfoDatabase = DatabaseCenter.Get<OutGameValueInfoDatabase>();
        LabTreeInfoDatabase labTreeInfoDatabase = DatabaseCenter.Get<LabTreeInfoDatabase>();
        int[] labTreeIds = labTreeInfoDatabase.GetLapTreeIds();

        for(int i = 0; i < labTreeIds.Length; ++i)
        {
            LabTreeInfoDatabase.LabTreeInfo labTreeInfo = labTreeInfoDatabase.GetLabTreeInfo(labTreeIds[i]);
            LabTreeData labTreeData = this.saveData.labTreeData[labTreeIds[i]];

            if(labTreeData.labTreeLevel == 0)
            {
            }
            else
            {
                OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
                OutGameValueDatabase.OutGameValueData data = new OutGameValueDatabase.OutGameValueData();
                
                data.value1 = labTreeInfo.GetLabTreeLevelData(labTreeData.labTreeLevel).labTreeStatValue;
                outGameValueDatabase.AddValue(labTreeInfo.outGameValueType, labTreeInfo.GetHashCode(), data);
            }
        }
    }

    public void RefreshOutGameData(int id)
    {
        LabTreeInfoDatabase labTreeInfoDatabase = DatabaseCenter.Get<LabTreeInfoDatabase>();
        LabTreeInfoDatabase.LabTreeInfo labTreeInfo = labTreeInfoDatabase.GetLabTreeInfo(id);
        LabTreeData labTreeData = this.saveData.labTreeData[id];

        if(labTreeData.labTreeLevel == 0)
        {
        }
        else
        {
            OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
            OutGameValueDatabase.OutGameValueData data = new OutGameValueDatabase.OutGameValueData();
            
            data.value1 = labTreeInfo.GetLabTreeLevelData(labTreeData.labTreeLevel).labTreeStatValue;
            outGameValueDatabase.AddValue(labTreeInfo.outGameValueType, labTreeInfo.GetHashCode(), data);
        }
    }

    public void ResetTreeLevel()
    {

    }

    public int GetLabTreeLevel(int labTreeId)
    {
        if(saveData.labTreeData.ContainsKey(labTreeId))
        {
            return saveData.labTreeData[labTreeId].labTreeLevel;
        }

        return 0;
    }

    public bool AddLabTreeLevel(int labTreeId)
    {
        if (saveData.labTreeData.ContainsKey(labTreeId))
        {
            saveData.labTreeData[labTreeId].labTreeLevel += 1;

            OnLabTreeLevelUp.OnNext(labTreeId);

            RefreshOutGameData(labTreeId);
            return true;
        }

        return false;
    }

    public override void Load()
    {
        
    }

    public override void Save()
    {
        
    }
}
