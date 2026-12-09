using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using BackEnd;
using LitJson;
using System.Globalization;

[DatabaseDependency(typeof(ItemsDB), typeof(PlayerLevelDB), typeof(PlayerLevelInfoDatabase), typeof(StaminaTimeDatabase))]
public class LoginTimeDatabase : WritableDatabase, IDatabaseLoad
{
    [System.Serializable]
    public class SaveData
    {
        public System.DateTime lastLoginDay;
    }

    private SaveData saveData;

    private CultureInfo culture = new CultureInfo("en-US");
    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }

    public LoginTimeDatabase()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("LoginTime");
        saveData.lastLoginDay = BackEndManager.Instance.GetCurrentServerTime();
    }

    public void CheckTime(System.DateTime lastLoginDay)
    {
        System.DateTime currentTime = BackEndManager.Instance.GetCurrentServerTime();

        AddTimeItems(currentTime - lastLoginDay);

        if(currentTime.Year != lastLoginDay.Year || currentTime.Month != lastLoginDay.Month || currentTime.Day != lastLoginDay.Day)
        {
            SetDayReset();
        }

        StaminaTimeDatabase staminaTimeDatabase = DatabaseCenter.Get<StaminaTimeDatabase>();
        staminaTimeDatabase.ReLogin(currentTime);
    }

    public void SetDayReset()
    {

    }

    public void AddTimeItems(System.TimeSpan distanceTime)
    {
        
    }
    public override void Save()
    {
        
    }
    public override void Load()
    {
    }
}
