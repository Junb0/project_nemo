using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using LitJson;
using System.Globalization;
using System.Runtime.CompilerServices;
using UniRx;
using System.Numerics;


[DatabaseDependency(typeof(ItemsDB), typeof(PlayerLevelDB), typeof(PlayerLevelInfoDatabase))]
public class StaminaTimeDatabase : WritableDatabase, IDatabaseLoad
{
    public class StaminaTimer
    {
        public System.DateTime countingStartTime;
    }

    private StaminaTimer staminaTimer;

    public static System.TimeSpan ADD_STAMINA_TIME = new System.TimeSpan(0, 10, 0);
    private CultureInfo culture = new CultureInfo("en-US");

    private bool isCounting = false;
    public bool IsCounting => isCounting;
    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }

    public Subject<Unit> OnCounting = new Subject<Unit>();

    private System.DateTime lastNow;

    public void CheckNowTime(System.DateTime nowTime)
    {
        lastNow = nowTime;
        System.TimeSpan timeSpan = nowTime - staminaTimer.countingStartTime;

        if(timeSpan >= ADD_STAMINA_TIME)
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            itemsDB.AddItem(16, 1);

            staminaTimer.countingStartTime = nowTime;
            SaveStaminCountingStartTime(staminaTimer.countingStartTime);

            if(IsFullStamina())
            {
                isCounting = false;
            }
        }

        OnCounting.OnNext(Unit.Default);
    }

    public string GetLeftTimeText()
    {
        System.TimeSpan timeSpan = lastNow - staminaTimer.countingStartTime;
        System.TimeSpan leftTime = ADD_STAMINA_TIME - timeSpan;

        if(IsFullStamina())
        {
            return "FULL";
        }

        return string.Format("{0:D2}:{1:D2}", leftTime.Minutes, leftTime.Seconds);
    }

    public void SaveStaminCountingStartTime(System.DateTime countingStartTime)
    {
    }

    public override void Load()
    {
    }

    public void RegistSubject()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        
        itemsDB.OnChangedItemValue.Where(id => id == 16).Subscribe((id) =>
        {
            if(!isCounting && !IsFullStamina())
            {
                StartCounting(BackEndManager.Instance.GetCurrentServerTime());
            }
        });
    }

    public void StartCounting(System.DateTime countingStartTime)
    {
        isCounting = true;
        staminaTimer.countingStartTime = countingStartTime;
        SaveStaminCountingStartTime(staminaTimer.countingStartTime);
    }

    public bool IsFullStamina()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
        PlayerLevelInfoDatabase playerLevelInfoDatabase = DatabaseCenter.Get<PlayerLevelInfoDatabase>();
        BigInteger staminaCount = itemsDB.GetItem(16).value;

        int maxStamina = playerLevelInfoDatabase.GetPlayerLevelInfo(playerLevelDB.GetPlayerLevel()).maxStamina;

        return maxStamina <= staminaCount;
    }

    public override void Save()
    {
        
    }

    public void ResetStamina()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        int maxStamina = DatabaseCenter.Get<PlayerLevelInfoDatabase>()
            .GetPlayerLevelInfo(DatabaseCenter.Get<PlayerLevelDB>().GetPlayerLevel()).maxStamina;

        itemsDB.SetItem(16, maxStamina);
        
        isCounting = false;
    }

    public void ReLogin(System.DateTime now)
    {
        System.TimeSpan distance = now - staminaTimer.countingStartTime;
        AddDormancyStamina(distance);

        
        if(IsFullStamina())
        {
            isCounting = false;
            return;
        }
        isCounting = true;
    }

    public void AddDormancyStamina(System.TimeSpan distanceTime)
    {
        int totalSeconds = (int)distanceTime.TotalSeconds;

        int AddStamina = (int)(totalSeconds / ADD_STAMINA_TIME.TotalSeconds);
        int leftTime = totalSeconds % (int)ADD_STAMINA_TIME.TotalSeconds;

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger staminaCount = itemsDB.GetItem(16).value;

        int maxStamina = DatabaseCenter.Get<PlayerLevelInfoDatabase>()
            .GetPlayerLevelInfo(DatabaseCenter.Get<PlayerLevelDB>().GetPlayerLevel()).maxStamina;

        if(maxStamina <= staminaCount)
        {
            return;
        }

        if(maxStamina <= staminaCount + AddStamina)
        {
            itemsDB.SetItem(16, maxStamina);
        }
        else
        {
            itemsDB.SetItem(16, staminaCount + AddStamina);
            System.DateTime startCoutingTime = BackEndManager.Instance.GetCurrentServerTime() - System.TimeSpan.FromSeconds(leftTime);
            StartCounting(startCoutingTime);
        }   
    }
}
