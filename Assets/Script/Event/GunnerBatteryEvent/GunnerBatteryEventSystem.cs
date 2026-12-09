using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System;
using System.Numerics;
using Zenject;

public class GunnerBatteryEventSystem : ISMEvent, IDisposable
{
    public class GunnerEventInfo
    {
        //스태미나를 addBatteryUnit 만큼 소모할 때마다 트리거됨
        public int addBatteryUnit = 2;
        //addBatteryUnit 만큼 스태미나를 소모할 때마다 addCoinMultiplier 만큼 코인을 획득함
        public int addCoinMultiplier = 1;
        //addBatteryUnit 만큼 스태미나를 소모할 때마다 addBatteryPercent 만큼 배터리가 충전됨
        public int addBatteryPercent = 1;
    }

    [System.Serializable]
    public class GunnerEventSaveData
    {
        public int useStamina = 0;
        public int saveVersion = 0;
    }

    private SMEventCoinShopSystem smEventCoinShopSystem;
    public SMEventCoinShopSystem CoinShopSystem => smEventCoinShopSystem;
    public int ID { get; private set; }

    private GunnerEventSaveData saveData;

    private GunnerEventInfo gunnerEventInfo;
    public GunnerEventInfo EventInfo => gunnerEventInfo;

    private CompositeDisposable disposable = new CompositeDisposable();

    private int coinId;
    public int CoinId => coinId;

    private int nowSaveVersion = 2;

    public GunnerBatteryEventSystem(int id, int coinId, int saveVersion) 
    {
        this.coinId = coinId;
        nowSaveVersion = saveVersion;
        Init(id);
    }

    public void Init(int id)
    {
        ID = id;
        // Additional initialization logic can be added here
        smEventCoinShopSystem = new SMEventCoinShopSystem(id, coinId);
        gunnerEventInfo = new GunnerEventInfo();

        saveData 
            = SaveDataManager.Instance.Get<GunnerEventSaveData>("BatteryEv");
    
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        disposable.Add(itemsDB.OnUseItem.Subscribe((itemArgs) =>
        {
            if (itemArgs.id == 16)
            {
                int item = (int)itemArgs.value;
                item = Mathf.Abs(item);
                UseItem(item);
            }
        }));
        

        if(saveData.saveVersion < nowSaveVersion)
        {
            Debug.Log("saveVer : " + saveData.saveVersion + " nowVer : " + nowSaveVersion);
            Debug.Log("GunnerBatteryEventSystem Init ResetSaveData");
            saveData.saveVersion = nowSaveVersion;
            itemsDB.SetItem(coinId, 0);
            smEventCoinShopSystem.ResetPurchaseCount();
            saveData.useStamina = 0;
            SaveDataManager.Instance.Save();
        }
    }

    [Inject]
    public void Inject(PeriodicResetHandler periodicResetHandler)
    {
        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "UseBattery" + ID, ResetSaveData);
    }


    public void ResetSaveData()
    {
        Debug.Log("GunnerBatteryEventSystem ResetSaveData");
        saveData.useStamina = 0;
    }

    public void Dispose()
    {
        disposable.Clear();
    }
    
    //addBatteryUnit 만큼 스태미나를 소모할 때마다 배터리가 충전되고,
    //addBatteryPercent 만큼 배터리가 충전됩니다.
    public void UseItem(int count)
    {
        int getMaxUseStamina = GetMaxUseStamina();
        int beforeUnit = saveData.useStamina / gunnerEventInfo.addBatteryUnit * gunnerEventInfo.addCoinMultiplier;
        saveData.useStamina += count;
        if(saveData.useStamina > getMaxUseStamina)
        {
            saveData.useStamina = getMaxUseStamina;
        }
        int afterUnit = saveData.useStamina / gunnerEventInfo.addBatteryUnit * gunnerEventInfo.addCoinMultiplier;


        if (beforeUnit < afterUnit)
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            itemsDB.AddItem(114, afterUnit - beforeUnit);
        }
    }

    public int GetBattery()
    {
        int unit = saveData.useStamina / gunnerEventInfo.addBatteryUnit;
        return unit * gunnerEventInfo.addBatteryPercent;
    }

    public int MaxBattery()
    {
        return 100; // Assuming the maximum battery is 100%
    }

    public int GetMaxUseStamina()
    {
        return MaxBattery() / gunnerEventInfo.addBatteryPercent * gunnerEventInfo.addBatteryUnit;
    }

    public void RestoreRedDot()
    {

    }
}
