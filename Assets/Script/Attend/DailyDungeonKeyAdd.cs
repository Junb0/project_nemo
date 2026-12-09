using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Numerics;
using Zenject;

public class DailyDungeonKeyAdd : IInitializable
{
    [Inject] private PeriodicResetHandler periodicResetHandler;

    public void Initialize()
    {
        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "DailyDungeonKeyAdd", AddAll);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        itemsDB.OnChangedItemValue.Subscribe((key) =>
        {
            if(key == 40 || key == 41 || key == 42)
            {
                RestoreRedDot();
            }
        });
        RestoreRedDot();
    }

    public void AddAll()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        int[] key = {40, 41, 42};
        for(int i = 0; i < key.Length; i++)
        {
            BigInteger keyCount = itemsDB.GetItem(key[i]).value;
            if(itemsDB.GetItem(key[i]).value < 2)
            {
                itemsDB.AddItem(key[i], 2 - keyCount);
            }
        }

        RestoreRedDot();

        DailyDungeonDB dailyDungeonDB = DatabaseCenter.Get<DailyDungeonDB>();
        dailyDungeonDB.ResetAds();
    }

    public void RestoreRedDot()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        int[] key = {40, 41, 42};
        for(int i = 0; i < key.Length; i++)
        {
            if(itemsDB.GetItem(key[i]).value > 2)
            {
                RedDotController.ActiveRedDot("Adventure/Dungeon/" + key[i]);
            }
            else
            {
                RedDotController.DisableRedDot("Adventure/Dungeon/" + key[i]);
            }
        }
    }
}
