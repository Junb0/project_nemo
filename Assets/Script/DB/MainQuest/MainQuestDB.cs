using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using BackEnd;

[DatabaseDependency(typeof(MainQuestInfoDatabase), typeof(ItemsDB),
typeof(StageDB), typeof(UserEquipmentDB), typeof(GardenDatabase), typeof(UserNemoDB), typeof(UserDeckDB))]
public class MainQuestDB : Database, IDatabaseLoad
{
    [System.Serializable]
    public class MainQuestSaveData
    {
        public int currentId = 1;
        public int progress = 0;
    }

    private MainQuestSaveData saveData;
    public MainQuestSaveData SaveData => saveData;
    private MainQuestInfoDatabase.MainQuestInfoData currentQuestInfo;

    private MainQuestInitObserver _observer;

    public Subject<int> OnChangeProgress = new Subject<int>();
    public Subject<int> OnClearQuest = new Subject<int>();

    private System.DateTime _lastSaveTime;
    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }

    public MainQuestDB()
    {
        EventBroadcaster.GetSubject<FlowDot.Events.QuestAction>().Subscribe(OnQuestAction);
        
        saveData = SaveDataManager.Instance.Get<MainQuestSaveData>("MainQuestDB");

        if(saveData.currentId == 0)
        {
            saveData.currentId = 1;
        }
        currentQuestInfo = DatabaseCenter.Get<MainQuestInfoDatabase>().GetMainQuestInfo(saveData.currentId);
    }

    public void SetLastSaveTime()
    {
        _lastSaveTime = System.DateTime.Now;
    }
    public bool IsCanSave()
    {
        return System.DateTime.Now - _lastSaveTime > System.TimeSpan.FromSeconds(30);
    }


    public void OnQuestAction(FlowDot.Events.QuestAction questAction)
    {
        if(questAction.goalType == currentQuestInfo.mainQuestGoalType)
        {
            if(_observer != null)
            {
                _observer.Observe(saveData);
                OnChangeProgress.OnNext(saveData.progress);
            }
            else
            {
                if(questAction.countingSetting == FlowDot.Events.QuestAction.CountingSetting.Add)
                {
                    saveData.progress += questAction.count;
                    OnChangeProgress.OnNext(saveData.progress);
                }
                else
                {
                    saveData.progress = questAction.count;
                    OnChangeProgress.OnNext(saveData.progress);
                }
            }
            if(IsCanSave())
            {
                SetLastSaveTime();
            }
        }
    }

    public List<ItemArgs> SetClear(bool immediateClear = false)
    {
        List<ItemArgs> itemArgs = new List<ItemArgs>();
        itemArgs.Add(new ItemArgs(currentQuestInfo.mainquestReward, currentQuestInfo.mainquestRewardAmount));
        if(immediateClear)
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            itemsDB.AddItem(currentQuestInfo.mainquestReward, currentQuestInfo.mainquestRewardAmount);

            OnClearQuest.OnNext(currentQuestInfo.mainquestId);

            SetNewQuest(currentQuestInfo.mainquestId + 1);
            return itemArgs;
        }
        if(saveData.progress >= currentQuestInfo.mainQuestGoalValue)
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            itemsDB.AddItem(currentQuestInfo.mainquestReward, currentQuestInfo.mainquestRewardAmount);

            OnClearQuest.OnNext(currentQuestInfo.mainquestId);

            SetNewQuest(currentQuestInfo.mainquestId + 1);
        }
        return itemArgs;
    }

    public void SetNewQuest(int id, bool initProgress = true)
    {
        if(_observer != null)
        {
            _observer = null;
        }
        saveData.currentId = id;
        if(initProgress)
        {
            saveData.progress = 0;
        }
        currentQuestInfo = DatabaseCenter.Get<MainQuestInfoDatabase>().GetMainQuestInfo(id);

        if(currentQuestInfo != null)
        {
            if(currentQuestInfo.observingBeforeAccept)
            {
                _observer = CreateObserver(currentQuestInfo.mainQuestGoalType);
                if(_observer != null)
                    _observer.Observe(saveData);
            }
        }
    }

    public MainQuestInitObserver CreateObserver(MainQuestInfoDatabase.MainQuestGoalType goalType)
    {
        switch(goalType)
        {
            case MainQuestInfoDatabase.MainQuestGoalType.ClearedStage:
                return new MainQuestFuncObserver((x) => 
                {
                    StageDB stageDB = DatabaseCenter.Get<StageDB>();
                    x.progress = stageDB.GetLastClearWorldAndStage().Item2;
                });
            case MainQuestInfoDatabase.MainQuestGoalType.GetNormalEquipment:
                return new MainQuestFuncObserver((x) => 
                {
                    UserEquipmentDB equipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
                    x.progress = equipmentDB.GetEquipmentCount(0);
                });
            case MainQuestInfoDatabase.MainQuestGoalType.GardenPlant0Level:
                return new MainQuestFuncObserver((x) => 
                {
                    GardenDatabase gardenDB = DatabaseCenter.Get<GardenDatabase>();
                    x.progress = gardenDB.GetPlantData(0).saveData.level;
                });
            case MainQuestInfoDatabase.MainQuestGoalType.HavePowerNemo:
                return new MainQuestFuncObserver((x) => 
                {
                    UserNemoDB nemoDB = DatabaseCenter.Get<UserNemoDB>();
                    x.progress = nemoDB.GetMaxPower();
                });
            case MainQuestInfoDatabase.MainQuestGoalType.AllNemoInDeck:
                return new MainQuestFuncObserver((x) => 
                {
                    UserDeckDB deckDB = DatabaseCenter.Get<UserDeckDB>();
                    UserDeckDB.DeckData deckData = deckDB.GetDeckData(UserDeckDB.DeckType.Stage_1);
                    x.progress = deckData.nemoPosition.Count / 5;
                });
        }

        return null;
    }

}

public abstract class MainQuestInitObserver
{

    public abstract void Observe(MainQuestDB.MainQuestSaveData mainQuestSaveData);
}

public class MainQuestFuncObserver : MainQuestInitObserver
{
    public System.Action<MainQuestDB.MainQuestSaveData> action;
    public MainQuestFuncObserver(System.Action<MainQuestDB.MainQuestSaveData> action)
    {
        this.action = action;
    }
    public override void Observe(MainQuestDB.MainQuestSaveData mainQuestSaveData)
    {
        action?.Invoke(mainQuestSaveData);
    }
}