using UnityEngine;
using System;
using System.Collections.Generic;
using UniRx;
using BackEnd;
using System.Numerics;
public class ItemTableLogManager
{
    // private DateTime lastUpdateTime = DateTime.MinValue;
    // private Dictionary<int, BigInteger> itemTableLog = new Dictionary<int, BigInteger>();

    private PlayerDataManager playerDataManager;
    public ItemTableLogManager()
    {
        playerDataManager = SaveDataManager.Instance.RemoteSaveDataSaver as PlayerDataManager;

        if(playerDataManager == null)
        {
            Debug.LogError("ItemTableLogManager: PlayerDataManager is null");
            return;
        }

        playerDataManager.OnSaveSuccess.Take(1).Subscribe(_ =>
        {
            Param param = new Param();
            param.Add("data", playerDataManager.AllData.ToString());
            Backend.GameLog.InsertLogV2("UserCloudData", param);
        });



        // SaveDataManager.Instance.OnSaveSuccess.Subscribe(_ =>
        // {
        //     if(lastUpdateTime != DateTime.MinValue && DateTime.Now - lastUpdateTime < TimeSpan.FromMinutes(3))
        //     {
        //         return;
        //     }
        //     lastUpdateTime = DateTime.Now;
            
        //     ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        //     var allItems = itemsDB.GetAllItems();

        //     Param param = new Param();
        //     foreach (var item in allItems)
        //     {
        //         if (itemTableLog.ContainsKey(item.Key))
        //         {
        //             if (itemTableLog[item.Key] != item.Value.value)
        //             {
        //                 param.Add($"id_{item.Key}", itemTableLog[item.Key].ToString() + "->" + item.Value.value.ToString());
        //                 itemTableLog[item.Key] = item.Value.value;
        //             }
        //         }
        //         else
        //         {
        //             param.Add($"id_{item.Key}", item.Value.value.ToString());
        //             itemTableLog.Add(item.Key, item.Value.value);
        //         }
        //     }
        //     Backend.GameLog.InsertLogV2("ItemTableLog", param);
        // });
    }

    public void InsertLog()
    {

    }
}