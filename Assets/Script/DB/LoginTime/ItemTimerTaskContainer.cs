using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using LitJson;
using BackEnd;
using System.Globalization;
using System.Numerics;
using Zenject;
using System;

public class ItemTimerTaskStarer : IInitializable
{
    [Inject] private ItemTimerTaskContainer itemTimerTaskContainer;

    public void Initialize()
    {
        itemTimerTaskContainer.StartTask();
    }
}

public class ItemTimerTaskContainer : ITickable, IInitializable, IDisposable
{
    [Inject] private DatabaseLoader databaseLoader;
    private List<ItemTimerTask> itemTimerTasks = new List<ItemTimerTask>();
    private CultureInfo culture = new CultureInfo("en-US");

    private ItemTimerTask staminaTimerTask;
    public ItemTimerTask StaminaTimerTask => staminaTimerTask;

    private ItemTimerTask anotherTicket;
    public ItemTimerTask PvpTicketTimerTask => anotherTicket;

    private ItemTimerTask pvpReloadTimerTask;
    public ItemTimerTask PvpReloadTimerTask => pvpReloadTimerTask; 


    private int tickCount = 0;

    private CompositeDisposable compositeDisposable = new CompositeDisposable();

    private bool isTasking = false;

    public ItemTimerTaskContainer()
    {
    }

    public void Dispose()
    {
        foreach (var itemTimerTask in itemTimerTasks)
        {
            itemTimerTask.OnCounting.Dispose();
        }
        itemTimerTasks.Clear();
        compositeDisposable.Dispose();
    }

    public void Initialize()
    {
        // databaseLoader.OnTaskDone.Subscribe(_ =>
        // {
        //     StartTask();
        // });
    }

    public void StartTask()
    {
        if (isTasking) return;
        isTasking = true;

        staminaTimerTask = CreateStaminaTimerTask();
        anotherTicket = CreateAnotherTicketTimerTask();
        // pvpReloadTimerTask = CreatePvpReloadTimerTask();
        itemTimerTasks.Add(staminaTimerTask);
        itemTimerTasks.Add(anotherTicket);
        // itemTimerTasks.Add(pvpReloadTimerTask);
        // itemTimerTasks.Add(GetPlantTimerTask());

        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        compositeDisposable.Add(outGameValueDatabase.OnChangeValue
            .Where(type => type == OutGameValueDatabase.OutGameValueType.StaminaRechargeTime)
            .Subscribe(_ =>
            {
                float staminaRechargeTime = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.StaminaRechargeTime).value1;
                System.TimeSpan rechargeTimeSpan = System.TimeSpan.FromSeconds(staminaRechargeTime);

                if(rechargeTimeSpan >= System.TimeSpan.FromMinutes(3))
                {
                    rechargeTimeSpan = System.TimeSpan.FromMinutes(3);
                }
                System.TimeSpan resultTimeSpan = System.TimeSpan.FromMinutes(5) - rechargeTimeSpan;
                staminaTimerTask.SetTimeCallDistance(resultTimeSpan);
            }));

        compositeDisposable.Add(outGameValueDatabase.OnChangeValue
            .Where(type => type == OutGameValueDatabase.OutGameValueType.HourglassReduceConst)
            .Subscribe(_ =>
            {
                int reduceSecond = (int)(outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.HourglassReduceConst).value1);
                System.TimeSpan resultTimeSpan = System.TimeSpan.FromMinutes(5 - reduceSecond / 60f);
                anotherTicket.SetTimeCallDistance(resultTimeSpan);
            }));
    }

    public void Tick()
    {
        var now = BackEndManager.Instance.GetCurrentServerTime();
        foreach (var itemTimerTask in itemTimerTasks)
        {
            itemTimerTask.CheckNowTime(now);
        }
    }
    public ItemTimerTask CreateAnotherTicketTimerTask()
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        int reduceSecond = (int)(outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.HourglassReduceConst).value1);
        System.TimeSpan resultTimeSpan = System.TimeSpan.FromMinutes(5 - reduceSecond / 60f);

        ItemTimerTask itemTimerTask = new ItemTimerTask("itemtimer_another_ticket", resultTimeSpan, (count) =>
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            float maxAdd = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.HourglassMaxCountUp).value1;
            int maxTicket = (int)(100f + maxAdd);
            BigInteger ticketCount = itemsDB.GetItem(43).value;

            int left = (int)(maxTicket - ticketCount);
            
            int addCount = left > count ? count : left;

            itemsDB.AddItem(43, addCount);
        },
        () =>
        {
            float maxAdd = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.HourglassMaxCountUp).value1;
            int maxTicket = (int)(100f + maxAdd);
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            BigInteger ticketCount = itemsDB.GetItem(43).value;

            return maxTicket <= ticketCount;
        },
        () =>
        {
            float maxAdd = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.HourglassMaxCountUp).value1;
            int maxTicket = (int)(100f + maxAdd);
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
            PlayerLevelInfoDatabase playerLevelInfoDatabase = DatabaseCenter.Get<PlayerLevelInfoDatabase>();
            BigInteger ticketCount = itemsDB.GetItem(43).value;

            itemsDB.SetItem(43, maxTicket);
            Debug.Log("AnotherTicketMMax " + maxTicket);
        });
        return itemTimerTask;
    }


    public ItemTimerTask CreateStaminaTimerTask()
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        float staminaRechargeTime = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.StaminaRechargeTime).value1;
        System.TimeSpan rechargeTimeSpan = System.TimeSpan.FromSeconds(staminaRechargeTime);
        System.TimeSpan resultTimeSpan = System.TimeSpan.FromMinutes(5) - rechargeTimeSpan;
        if(rechargeTimeSpan >= System.TimeSpan.FromMinutes(3))
        {
            rechargeTimeSpan = System.TimeSpan.FromMinutes(3);
        }

        ItemTimerTask itemTimerTask = new ItemTimerTask("itemtimer_stamina", resultTimeSpan, (count) =>
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            BigInteger staminaCount = itemsDB.GetItem(16).value;
            int maxStamina = DatabaseCenter.Get<PlayerLevelInfoDatabase>()
                .GetPlayerLevelInfo(DatabaseCenter.Get<PlayerLevelDB>().GetPlayerLevel()).maxStamina;

            int left = (int)(maxStamina - staminaCount);
            
            int addCount = left > count ? count : left;

            itemsDB.AddItem(16, addCount);
        },
        () =>
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            BigInteger staminaCount = itemsDB.GetItem(16).value;
            int maxStamina = DatabaseCenter.Get<PlayerLevelInfoDatabase>()
                .GetPlayerLevelInfo(DatabaseCenter.Get<PlayerLevelDB>().GetPlayerLevel()).maxStamina;

            return maxStamina <= staminaCount;
        },
        () =>
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            PlayerLevelDB playerLevelDB = DatabaseCenter.Get<PlayerLevelDB>();
            PlayerLevelInfoDatabase playerLevelInfoDatabase = DatabaseCenter.Get<PlayerLevelInfoDatabase>();
            BigInteger staminaCount = itemsDB.GetItem(16).value;

            int maxStamina = playerLevelInfoDatabase.GetPlayerLevelInfo(playerLevelDB.GetPlayerLevel()).maxStamina;
            itemsDB.SetItem(16, maxStamina);
            Debug.Log("ADD MAX " + maxStamina);
        });
        return itemTimerTask;
    }
}
