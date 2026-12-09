using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SMEventStageSystem : ISMEvent
{
    [System.Serializable]
    public class SaveData
    {
        public List<int> clearedIndex = new List<int>();
    }
    public int ID { get; private set; }

    private SaveData saveData;
    public SMEventStageSystem(int id)
    {
        Init(id);
    }
    public void Init(int id)
    {
        ID = id;
        
        saveData = SaveDataManager.Instance.Get<SaveData>("SMEventStageSystem"+ ID);
    }

    public bool IsCleared(int index)
    {
        return saveData.clearedIndex.Contains(index);
    }

    public void SetCleared(int index)
    {
        if (!saveData.clearedIndex.Contains(index))
        {
            saveData.clearedIndex.Add(index);
        }
    }
}
