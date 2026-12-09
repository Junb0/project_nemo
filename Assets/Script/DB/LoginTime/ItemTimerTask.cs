using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System;

public class ItemTimerTask
{
    [System.Serializable]
    public class SaveData
    {
        public System.DateTime countingStartTime = System.DateTime.MinValue;
    }
    private System.TimeSpan callActionDistance;
    private System.Action<int> timeCall;
    
    private bool isCounting = false;
    public bool IsCounting => isCounting;

    public Subject<Unit> OnCounting = new Subject<Unit>();

    private System.Func<bool> isStopCounting;
    private System.Action resetAction;
    private SaveData saveData;

    public TimeSpan LeftTime
    {
        get
        {
            System.TimeSpan timeSpan = BackEndManager.Instance.GetCurrentServerTime() - saveData.countingStartTime;
            return callActionDistance - timeSpan;
        }
    }

    public ItemTimerTask(string saveKey, System.TimeSpan callActionDistance, System.Action<int> timeCall,
        System.Func<bool> isStopCounting, System.Action resetAction)
    {
        saveData = SaveDataManager.Instance.Get<SaveData>(saveKey);

        this.callActionDistance = callActionDistance;
        this.timeCall = timeCall;
        this.isStopCounting = isStopCounting;
        this.resetAction = resetAction;

        if(saveData.countingStartTime == System.DateTime.MinValue)
        {
            saveData.countingStartTime = BackEndManager.Instance.GetCurrentServerTime();
            resetAction?.Invoke();
        }
    }

    public void SetTimeCallDistance(System.TimeSpan timeSpan)
    {
        callActionDistance = timeSpan;
    }

    public void CheckNowTime(System.DateTime nowTime)
    {
        if(IsStopCouting())
        {
            saveData.countingStartTime = nowTime;
            return;
        }
        System.TimeSpan timeSpan = nowTime - saveData.countingStartTime;

        if(timeSpan >= callActionDistance)
        {   
            int totalSeconds = (int)timeSpan.TotalSeconds;

            int addCount = (int)(totalSeconds / callActionDistance.TotalSeconds);
            saveData.countingStartTime = nowTime - System.TimeSpan.FromSeconds(totalSeconds % (int)callActionDistance.TotalSeconds);

            timeCall(addCount);
        }
        
        OnCounting.OnNext(Unit.Default);
    }

    public void Reset()
    {
        resetAction();
    }

    public bool IsStopCouting()
    {
        return isStopCounting();
    }
}
