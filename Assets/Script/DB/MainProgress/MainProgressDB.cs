using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

[DatabaseDependency(typeof(MainQuestDB))]
public class MainProgressDB : Database
{
    private int mainProgress = 0;
    public int MainProgress
    {
        get
        {
            return mainProgress;
        }
    }
    private MainQuestDB mainQuestDB;

    public Subject<int> OnUnlockMainProgress = new Subject<int>();

    public MainProgressDB()
    {
        mainQuestDB = DatabaseCenter.Get<MainQuestDB>();

        SetMainProgress();

        mainQuestDB.OnClearQuest.Subscribe(id =>
        {
            MainQuestInfoDatabase mainQuestInfoDatabase = DatabaseCenter.Get<MainQuestInfoDatabase>();
            MainQuestInfoDatabase.MainQuestInfoData data = mainQuestInfoDatabase.GetMainQuestInfo(id);
            if(data.userProgress > mainProgress)
            {
                mainProgress = data.userProgress;
                OnUnlockMainProgress.OnNext(data.userProgress);
            }
        });
    }

    public void SetMainProgress()
    {
        MainQuestInfoDatabase mainQuestInfoDatabase = DatabaseCenter.Get<MainQuestInfoDatabase>();
        int currentQuset = mainQuestDB.SaveData.currentId;

        for(int i = 0; i < currentQuset; ++i)
        {
            MainQuestInfoDatabase.MainQuestInfoData data = mainQuestInfoDatabase.GetMainQuestInfo(i);

            if(data == null)
            {
                continue;
            }
            if(data.userProgress > mainProgress)
            {
                mainProgress = data.userProgress;
            }
        }
    }
}
