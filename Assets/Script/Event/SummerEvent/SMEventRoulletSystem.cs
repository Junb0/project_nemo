using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Numerics;
using System.Linq;

public class SMEventRoulletSystem : ISMEvent
{
    public class RoulletData
    {
        //id,item_id,amount,count,rate
        [CSVColumn] public int id;
        [CSVColumn] public int item_id;
        [CSVColumn] public BigInteger amount;
        [CSVColumn] public int count;
        [CSVColumn] public float rate;
    }

    [System.Serializable]
    public class SaveData
    {
        public Dictionary<int, RoulletSaveElement> coinShopSaveData = new Dictionary<int, RoulletSaveElement>();
    }

    public class RoulletSaveElement
    {
        public int getCount;
    }
    
    public int ID { get; private set; }

    private int roulletCostId;

    private SaveData saveData;
    private Dictionary<int, RoulletData> roulletData = new Dictionary<int, RoulletData>();
    public Dictionary<int, RoulletData> RoulletDatas => roulletData;

    public SMEventRoulletSystem(int id, int roulletCostId)
    {
        ID = id;
        this.roulletCostId = roulletCostId;

        Init(id);
    }

    public void Init(int id)
    {
        ID = id;

        saveData = SaveDataManager.Instance.Get<SaveData>("sm_event_roullet_" + id);
        var roulletDataList = TableManager.Get<RoulletData>("Table/event_roullet_summer_" + id);
        foreach (var data in roulletDataList)
        {
            if (!roulletData.ContainsKey(data.id))
            {
                roulletData.Add(data.id, data);
            }
        }
    }

    public RoulletData GetRoulletData(int id)
    {
        if (roulletData.ContainsKey(id))
        {
            return roulletData[id];
        }
        return null; // Return null if the id is not found
    }

    public ItemArgs GetClaim(out int resultId)
    {
        resultId = GetRandomId();
        if (resultId == -1)
        {
            return null; // No available roullet data
        }

        if (!roulletData.ContainsKey(resultId))
        {
            return null; // Invalid id
        }

        RoulletData data = roulletData[resultId];
        
        if (GetRoulletGetCount(resultId) >= data.count)
        {
            return null; // Already claimed maximum count
        }

        AddGetCount(resultId); // Increment the get count for the roullet data

        ItemArgs itemArgs = new ItemArgs(data.item_id, data.amount);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(data.item_id, data.amount); // Add the item to the player's inventory
        SaveDataManager.Instance.SaveImmediately();

        return itemArgs; // Return the item args for the claimed item
    }

    public void AddGetCount(int id)
    {
        if (roulletData.ContainsKey(id))
        {
            if (!saveData.coinShopSaveData.ContainsKey(id))
            {
                saveData.coinShopSaveData[id] = new RoulletSaveElement();
            }
            saveData.coinShopSaveData[id].getCount++;
        }
    }

    public int GetRandomId()
    {
        RoulletData[] canRoulletData = roulletData.Values
            .Where(data => GetRoulletGetCount(data.id) < data.count)
            .ToArray();

        if (canRoulletData.Length == 0)
        {
            return -1; // No available roullet data
        }

        float totalRate = canRoulletData.Sum(data => data.rate);
        float randomValue = Random.Range(0f, totalRate);
        float cumulativeRate = 0f;
        foreach (var data in canRoulletData)
        {
            cumulativeRate += data.rate;
            if (randomValue <= cumulativeRate)
            {
                return data.id; // Return the id of the selected roullet data
            }
        }

        return -1; // Fallback in case of unexpected behavior
    }
    
    public bool IsDone()
    {
        foreach (var data in roulletData.Values)
        {
            if (GetRoulletGetCount(data.id) < data.count)
            {
                return false; // If any roullet data is not done, return false
            }
        }
        return true; // All roullet data is done
    }
    public bool IsCanRoulleting(int id)
    {
        if (roulletData.ContainsKey(id))
        {
            RoulletData data = roulletData[id];
            
            int getCount = GetRoulletGetCount(id);
            if (getCount < data.count)
            {
                return true;
            }

        }
        return false;
    }

    public int GetRoulletGetCount(int id)
    {
        if(saveData.coinShopSaveData.ContainsKey(id))
        {
            return saveData.coinShopSaveData[id].getCount;
        }

        return 0;
    }

    public bool IsDone(int id)
    {
        if (roulletData.ContainsKey(id))
        {
            RoulletData data = roulletData[id];
            return GetRoulletGetCount(id) >= data.count;
        }
        return false; // If the id is not found, consider it not done
    }

    public void ResetRoullet()
    {
        saveData.coinShopSaveData.Clear();
    }
}