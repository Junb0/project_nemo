using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using BackEnd;
using UniRx;
using UnityEngine;
using Zenject;

[System.Serializable]
public class ShopItemData
{
    [CSVColumn] public string productId;
    [CSVColumn] public int efficiency;
    [CSVColumn] public int buyLimit;
    [CSVColumn] public int cost_id;
    [CSVColumn] public BigInteger cost_amount;
    [CSVColumn] public string package_name;
    [CSVColumn] public BuyLimitResetType buyLimitReset = BuyLimitResetType.None;
    [CSVColumn] public bool link_iap_buycount = false;
    [CSVColumn] public int group_id = 0;
}

[System.Serializable]
public class ShopItemSaveData
{
    public Dictionary<string, int> shopItemCounts = new Dictionary<string, int>();
}

[System.Serializable]
public class ShopItemElement
{
    [CSVColumn] public string productId;
    [CSVColumn] public int rewardId;
    [CSVColumn] public BigInteger rewardAmount;
}

public class ShopItemSystem
{
    public ShopItemSaveData shopItemSaveData = new ShopItemSaveData();
    private Dictionary<string, ShopItemData> shopItemDataDict = new Dictionary<string, ShopItemData>();
    private Dictionary<string, List<ItemArgs>> shopItemElementDict = new Dictionary<string, List<ItemArgs>>();
   
    public Subject<string> OnPurchaseShopItem = new Subject<string>();
   
    public ShopItemSystem(PeriodicResetHandler periodicResetHandler)
    {
        shopItemSaveData = SaveDataManager.Instance.Get<ShopItemSaveData>("ShopItem");

        var shopItemDataList = TableManager.Get<ShopItemData>("Table/shop_item_data");
        foreach (var data in shopItemDataList)
        {
            shopItemDataDict.Add(data.productId, data);
        }

        var shopItemElementList = TableManager.Get<ShopItemElement>("Table/shop_item_element");
        foreach (var element in shopItemElementList)
        {
            if (!shopItemElementDict.ContainsKey(element.productId))
            {
                shopItemElementDict.Add(element.productId, new List<ItemArgs>());
            }
            shopItemElementDict[element.productId].Add(new ItemArgs(element.rewardId, element.rewardAmount));
        }

        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "ShopReset_Daily", () => {
            ResetBuyCounts(BuyLimitResetType.Daily);
        });
        periodicResetHandler.AddResetCallback(ResetPeriod.Weekly, "ShopReset_Weekly", () => {
            ResetBuyCounts(BuyLimitResetType.Weekly);
        });
        periodicResetHandler.AddResetCallback(ResetPeriod.Monthly, "ShopReset_Monthly", () => {
            ResetBuyCounts(BuyLimitResetType.Monthly);
        });

    }

    public void ResetBuyCounts(BuyLimitResetType resetType)
    {
        List<string> keysToReset = new List<string>();

        foreach (var kvp in shopItemDataDict)
        {
            if (kvp.Value.buyLimitReset == resetType)
            {
                keysToReset.Add(kvp.Key);
            }
        }

        foreach (var key in keysToReset)
        {
            if (shopItemSaveData.shopItemCounts.ContainsKey(key))
            {
                shopItemSaveData.shopItemCounts[key] = 0;
            }
        }
    }

    public bool IsCanGetShopItem(string id)
    {
        if (!shopItemDataDict.ContainsKey(id))
            return false;

        int maxCount = shopItemDataDict[id].buyLimit;
        int currentCount = 0;
        
        if(!shopItemSaveData.shopItemCounts.ContainsKey(id))
            shopItemSaveData.shopItemCounts[id] = 0;
        else
           currentCount = shopItemSaveData.shopItemCounts[id];

        return currentCount < maxCount;
    }

    public bool IsAlwaysAvailable(string id)
    {
        if (!shopItemDataDict.ContainsKey(id))
            return false;

        return shopItemDataDict[id].buyLimit == 0;
    }

    public List<ItemArgs> PurchaseItem(string id, int count)
    {
        if (!IsEnoughCost(id, count))
            return null;

        int leftCount = GetLeftCount(id);

        if (count > leftCount && !IsAlwaysAvailable(id))
            return null;
            
        if(IsAllClaimed(id))
            return null;

        if (!shopItemSaveData.shopItemCounts.ContainsKey(id))
            shopItemSaveData.shopItemCounts.Add(id, 0);

        shopItemSaveData.shopItemCounts[id] += count;

        List<ItemArgs> rewardedItems = GetShopItemElements(id, count);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        List<ItemArgs> costItems = GetCost(id, count);

        List<ItemArgs> viewReward = new List<ItemArgs>();

        foreach (var costItem in costItems)
        {
            itemsDB.AddItem(costItem.id, -costItem.value);
        }

        foreach (var rewardItem in rewardedItems)
        {
            viewReward.AddRange(itemsDB.AddItem(rewardItem.id, rewardItem.value));
        }

        SaveDataManager.Instance.SaveImmediately();
        OnPurchaseShopItem.OnNext(id);

        Param purchaseLogParam = new Param();
        purchaseLogParam.Add("product_id", id);
        purchaseLogParam.Add("count", count);
        string costLog = "";
        foreach (var costItem in costItems)
        {
            costLog += $"{costItem.id}:{costItem.value},";
        }
        purchaseLogParam.Add("cost", costLog.TrimEnd(','));
        string rewardLog = "";
        foreach (var rewardItem in rewardedItems)
        {
            rewardLog += $"{rewardItem.id}:{rewardItem.value},";
        }
        purchaseLogParam.Add("reward", rewardLog.TrimEnd(','));

        Backend.GameLog.InsertLogV2("shop_purchase", purchaseLogParam);

        return viewReward;
    }

    public int GetMaxClaimCount(string id)
    {
        if (!shopItemDataDict.ContainsKey(id))
            return 0;

        return shopItemDataDict[id].buyLimit;
    }

    public int GetCurrentClaimCount(string id)
    {
        if (!shopItemSaveData.shopItemCounts.ContainsKey(id))
            return 0;

        return shopItemSaveData.shopItemCounts[id];
    }

    public string GetPackageName(string id)
    {
        if (!shopItemDataDict.ContainsKey(id))
            return string.Empty;

        return shopItemDataDict[id].package_name;
    }

    public List<ItemArgs> GetShopItemElements(string id)
    {
        if (!shopItemElementDict.ContainsKey(id))
            return new List<ItemArgs>();

        return shopItemElementDict[id];
    }

    public List<ItemArgs> GetCost(string id)
    {
        if (!shopItemDataDict.ContainsKey(id))
            return new List<ItemArgs>();

        ShopItemData data = shopItemDataDict[id];
        List<ItemArgs> costItems = new List<ItemArgs>();
        costItems.Add(new ItemArgs(data.cost_id, data.cost_amount));
        return costItems;
    }

    public ShopItemData GetShopItemData(string id)
    {
        if (!shopItemDataDict.ContainsKey(id))
            return null;

        return shopItemDataDict[id];
    }

    public bool IsEnoughCost(string id, int count)
    {
        if (!shopItemDataDict.ContainsKey(id))
            return false;

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        
        List<ItemArgs> costItems = GetCost(id, count);

        foreach (var costItem in costItems)
        {
            BigInteger itemCount = itemsDB.GetItem(costItem.id).value;
            if (itemCount < costItem.value)
                return false;
        }

        return true;
        
    }

    public bool IsAllClaimed(string id)
    {
        if(IsAlwaysAvailable(id))
            return false;

        if (!shopItemDataDict.ContainsKey(id))
            return true;

        int maxCount = shopItemDataDict[id].buyLimit;
        int currentCount = 0;

        if (!shopItemSaveData.shopItemCounts.ContainsKey(id))
            shopItemSaveData.shopItemCounts.Add(id, 0);
        else
            currentCount = shopItemSaveData.shopItemCounts[id];

        return currentCount >= maxCount;
    }

    public List<ItemArgs> GetCost(string id, int count)
    {
        if (!shopItemDataDict.ContainsKey(id))
            return new List<ItemArgs>();

        ShopItemData data = shopItemDataDict[id];
        List<ItemArgs> costItems = new List<ItemArgs>();
        costItems.Add(new ItemArgs(data.cost_id, data.cost_amount * count));
        return costItems;
    }

    public List<ItemArgs> GetShopItemElements(string id, int count)
    {
        if (!shopItemElementDict.ContainsKey(id))
            return new List<ItemArgs>();

        List<ItemArgs> baseItems = shopItemElementDict[id];
        List<ItemArgs> totalItems = new List<ItemArgs>();

        foreach (var item in baseItems)
        {
            ItemInfoDatabase itemInfoDatabase = DatabaseCenter.Get<ItemInfoDatabase>();
            ItemInfoDatabase.ItemData itemData = itemInfoDatabase.GetItemData(item.id);
            if (itemData.isSingleItem)
            {
                for (int i = 0; i < count; i++)
                {
                    totalItems.Add(new ItemArgs(item.id, item.value));
                }
            }
            else
            {
                totalItems.Add(new ItemArgs(item.id, item.value * count));
            }
            // totalItems.Add(new ItemArgs(item.id, item.value * count)); // 기존 코드
        }

        return totalItems;
    }

    public int GetLeftCount(string id)
    {
        if (!shopItemDataDict.ContainsKey(id))
            return 0;

        int maxCount = shopItemDataDict[id].buyLimit;
        int currentCount = 0;

        if (!shopItemSaveData.shopItemCounts.ContainsKey(id))
            shopItemSaveData.shopItemCounts.Add(id, 0);
        else
            currentCount = shopItemSaveData.shopItemCounts[id];

        Debug.Log($"GetLeftCount - id: {id}, maxCount: {maxCount}, currentCount: {currentCount}");

        return Mathf.Max(0, maxCount - currentCount);
    }
    
    public List<ItemArgs> GetDeficientCost(string id, int count)
    {
        List<ItemArgs> deficientCosts = new List<ItemArgs>();

        if (!shopItemDataDict.ContainsKey(id))
            return deficientCosts;

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        
        List<ItemArgs> costItems = GetCost(id, count);

        foreach (var costItem in costItems)
        {
            BigInteger itemCount = itemsDB.GetItem(costItem.id).value;
            if (itemCount < costItem.value)
            {
                deficientCosts.Add(new ItemArgs(costItem.id, costItem.value - itemCount));
            }
        }

        return deficientCosts;
    }

    public List<ShopItemData> GetShopItemsByGroupId(int groupId)
    {
        return shopItemDataDict.Values.Where(item => item.group_id == groupId).ToList();
    }
}
