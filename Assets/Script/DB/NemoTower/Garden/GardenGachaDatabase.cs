using UnityEngine;
using System.Collections.Generic;
using System.Numerics;

[DatabaseDependency(typeof(GardenGachaInfoDatabase))]
public class GardenGachaDatabase : Database
{
    private ItemArgs DoGachaResult()
    {
        List<GardenGachaInfoDatabase.GardenGachaInfo> gardenGachaInfos = TableManager.Get<GardenGachaInfoDatabase.GardenGachaInfo>("Table/garden_shop_gacha");

        int totalRatio = 0;
        foreach (GardenGachaInfoDatabase.GardenGachaInfo info in gardenGachaInfos)
        {
            totalRatio += info.ratio;
        }

        int randomValue = Random.Range(0, totalRatio);
        int currentRatio = 0;

        foreach (GardenGachaInfoDatabase.GardenGachaInfo info in gardenGachaInfos)
        {
            currentRatio += info.ratio;
            if (randomValue < currentRatio)
            {
                return new ItemArgs(info.item_id, info.item_amount);
            }
        }

        return null; // Should never reach here
    }

    public List<ItemArgs> DoGacha(int count)
    {
        ItemArgs cost = GetCost(count);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger nowAmount = itemsDB.GetItem(cost.id).value;

        if(nowAmount < cost.value)
        {
            return null;
        }

        List<ItemArgs> results = new List<ItemArgs>();
        for (int i = 0; i < count; i++)
        {
            results.Add(DoGachaResult());
        }
        Debug.Log("NOW: " + nowAmount);
        itemsDB.AddItem(cost.id, -cost.value); // Deduct the cost
        Debug.Log("AFTER: " + itemsDB.GetItem(cost.id).value);
        itemsDB.AddItem(results);
        return results;
    }

    public ItemArgs GetCost(int count = 1)
    {
        return new ItemArgs(50, 25000000000 * count); // Example cost, can be changed as needed
    }

    public bool CanDoGacha(int count)
    {
        ItemArgs cost = GetCost(count);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger nowAmount = itemsDB.GetItem(cost.id).value;

        return nowAmount >= cost.value;
    }

    public int CanGachaCount(int min = 1, int max = 10)
    {
        ItemArgs cost = GetCost(1);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger nowAmount = itemsDB.GetItem(cost.id).value;

        int count = (int)(nowAmount / cost.value);
        return Mathf.Clamp(count, min, max);
    }
}
