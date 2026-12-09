using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Numerics;
using Zenject;
public class PvpMonthReset : IInitializable
{
    [Inject] private PeriodicResetHandler periodicResetHandler;
    [Inject] private PvpRankSystem pvpRankSystem;
    
    public void Initialize()
    {
        Debug.Log("PVP Month Reset initialized.");
        periodicResetHandler.AddResetCallback(ResetPeriod.Monthly, "PvpMonthReset", AddAll);
    }
    public void AddAll()
    {
        NewPvpDB newPvpDB = DatabaseCenter.Get<NewPvpDB>();
        newPvpDB.RewardReset();
        pvpRankSystem.ResetData();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.SetItem(31, 5);

        SaveDataManager.Instance.SaveImmediately();

        Debug.Log("PVP Month Reset completed.");
    }
}
