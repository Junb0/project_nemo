using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using Zenject;

[System.Serializable]
public class JustFreeItemData
{
    [CSVColumn] public string id;
    [CSVColumn] public int max_count;
    [CSVColumn] public string package_name;
}

[System.Serializable]
public class JustFreeItemSaveData
{
    public Dictionary<string, int> justFreeItemCounts = new Dictionary<string, int>();
}

[System.Serializable]
public class JustFreeItemElement
{
    [CSVColumn] public string id;
    [CSVColumn] public int item_id;
    [CSVColumn] public BigInteger item_count;
}

public class JustFreeItemSystem
{
    public JustFreeItemSaveData justFreeItemSaveData;
    private Dictionary<string, JustFreeItemData> justFreeItemDataDict = new Dictionary<string, JustFreeItemData>();
    private Dictionary<string, List<ItemArgs>> justFreeItemElementDict = new Dictionary<string, List<ItemArgs>>();

    public JustFreeItemSystem()
    {
        justFreeItemSaveData = SaveDataManager.Instance.Get<JustFreeItemSaveData>("JustFree");

        var justFreeItemDataList = TableManager.Get<JustFreeItemData>("Table/just_free_item_data");
        foreach (var data in justFreeItemDataList)
        {
            justFreeItemDataDict.Add(data.id, data);
        }

        var justFreeItemElementList = TableManager.Get<JustFreeItemElement>("Table/just_free_item_element");
        foreach (var element in justFreeItemElementList)
        {
            if (!justFreeItemElementDict.ContainsKey(element.id))
            {
                justFreeItemElementDict.Add(element.id, new List<ItemArgs>());
            }
            justFreeItemElementDict[element.id].Add(new ItemArgs(element.item_id, element.item_count));
        }
    }

    public bool IsCanGetJustFreeItem(string id)
    {
        if (!justFreeItemDataDict.ContainsKey(id))
            return false;

        int maxCount = justFreeItemDataDict[id].max_count;
        int currentCount = 0;
        
        if(!justFreeItemSaveData.justFreeItemCounts.ContainsKey(id))
            justFreeItemSaveData.justFreeItemCounts[id] = 0;
        else
           currentCount = justFreeItemSaveData.justFreeItemCounts[id];

        return currentCount < maxCount;
    }

    public List<ItemArgs> ClaimJustFreeItem(string id)
    {
        if (!IsCanGetJustFreeItem(id))
            return null;

        if (!justFreeItemElementDict.ContainsKey(id))
            return null;

        if (!justFreeItemSaveData.justFreeItemCounts.ContainsKey(id))
            justFreeItemSaveData.justFreeItemCounts.Add(id, 0);

        justFreeItemSaveData.justFreeItemCounts[id] += 1;

        List<ItemArgs> rewardedItems = justFreeItemElementDict[id];
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(rewardedItems);

        return rewardedItems;
    }

    public int GetMaxClaimCount(string id)
    {
        if (!justFreeItemDataDict.ContainsKey(id))
            return 0;

        return justFreeItemDataDict[id].max_count;
    }

    public int GetCurrentClaimCount(string id)
    {
        if (!justFreeItemSaveData.justFreeItemCounts.ContainsKey(id))
            return 0;

        return justFreeItemSaveData.justFreeItemCounts[id];
    }

    public string GetPackageName(string id)
    {
        if (!justFreeItemDataDict.ContainsKey(id))
            return string.Empty;

        return justFreeItemDataDict[id].package_name;
    }

    public List<ItemArgs> GetJustFreeItemElements(string id)
    {
        if (!justFreeItemElementDict.ContainsKey(id))
            return new List<ItemArgs>();

        return justFreeItemElementDict[id];
    }
}
