using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using BackEnd;
using LitJson;
using Google.MiniJSON;
using UnityEngine.Events;
using CodeStage.AntiCheat.ObscuredTypes;

public enum QuestType
{
    Daily,
    Weekly,
    Endless
}
public enum QuestRewardType
{
    Gold,
    Dia
}
[DatabaseDependency(typeof(QuestInfoDatabase))]
public class QuestDB : WritableDatabase, IDatabaseLoad
{
    [System.Serializable]
    public class SaveData
    {
        public Dictionary<ObscuredInt,ObscuredInt> playerQuestData = new Dictionary<ObscuredInt, ObscuredInt>();
    }

    private SaveData saveData;

    public Dictionary<ObscuredInt,ObscuredInt> PlayerQuestData
    {
        get
        {
            return saveData.playerQuestData;
        }
    }



    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get { return progress; }
        set { progress = value; }
    }

    public QuestDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("QuestDB");
        //ResetWeeklyMisson();
    }

    public void ResetDailyMisson()
    {
        for(int i=0;i<DatabaseCenter.Get<QuestInfoDatabase>().QuestDataDic.Count;i++)
        {
            QuestData questData = DatabaseCenter.Get<QuestInfoDatabase>().GetQuestData(i+1);
            if(questData.questType == QuestType.Daily)
            {
                saveData.playerQuestData[questData.id] = 0;
            }
        
        }
    }
    public void ResetWeeklyMisson()
    {
        for(int i=0;i<DatabaseCenter.Get<QuestInfoDatabase>().QuestDataDic.Count;i++)
        {
            QuestData questData = DatabaseCenter.Get<QuestInfoDatabase>().GetQuestData(i+1);
            if(questData.questType == QuestType.Weekly)
            {
                saveData.playerQuestData[questData.id] = 0;
            }
        
        }
    }
    public void ResetEndlessMisson()
    {
        for(int i=0;i<DatabaseCenter.Get<QuestInfoDatabase>().QuestDataDic.Count;i++)
        {
            QuestData questData = DatabaseCenter.Get<QuestInfoDatabase>().GetQuestData(i+1);
            if(questData.questType == QuestType.Endless)
            {
                saveData.playerQuestData[questData.id] = 0;
            }
        
        }
    }
    public override void Load()
    {
        
    }

    public override void Save()
    {
        
    }
}
