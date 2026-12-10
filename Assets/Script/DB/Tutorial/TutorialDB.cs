using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class TutorialDB : WritableDatabase, IDatabaseLoad
{
    [System.Serializable]
    public class TutorialSaveData
    {
        public List<int> clearedTutorialIdList = new List<int>();
    }

    private TutorialSaveData _tutorialSaveData = new TutorialSaveData();
    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }

    public Subject<int> OnTutorialEnd = new Subject<int>();

    public TutorialDB()
    {
        _tutorialSaveData = SaveDataManager.Instance.Get<TutorialSaveData>("TutorialDB");
    }

    public bool IsClearedTutorial(int tutorialId)
    {
        if (SteamMode.Enabled) return true; // 스팀판: 모바일 튜토리얼은 모두 끝난 것으로(docs/steam/PLAN.md 2-10)
        if(_tutorialSaveData.clearedTutorialIdList == null)
        {
            return false;
        }
        return _tutorialSaveData.clearedTutorialIdList.Contains(tutorialId);
    }

    public void SetClearedTutorial(int tutorialId)
    {
        if(_tutorialSaveData.clearedTutorialIdList == null)
        {
            _tutorialSaveData.clearedTutorialIdList = new List<int>();
        }
        if(_tutorialSaveData.clearedTutorialIdList.Contains(tutorialId) == false)
        {
            _tutorialSaveData.clearedTutorialIdList.Add(tutorialId);
            AnalyticsLog.Event("tutorial_step", new AnalyticsLog.Parameter("tutorial_id", (long)tutorialId));
        }

        SaveDataManager.Instance.Save();
        OnTutorialEnd.OnNext(tutorialId);
    }

    
    public override void Load()
    {
    }

    public override void Save()
    {
    }
}
