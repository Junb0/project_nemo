using UnityEngine.Purchasing;
using System;
using System.Collections.Generic;
using System.Linq;
using UniRx;

public enum BuyLimitResetType
{
    None = 0,
    Daily = 1,
    Weekly = 2,
    Monthly = 3,
}

[System.Serializable]
public class IAPProductInfo
{
    [CSVColumn] public ProductType productType;
    [CSVColumn] public string productId;
    [CSVColumn] public string productName;
    [CSVColumn] public int efficiency;
    [CSVColumn] public int buyLimit;
    [CSVColumn] public string package_name;
    [CSVColumn] public BuyLimitResetType buyLimitReset = BuyLimitResetType.None;
}

public class IAPRewardItem
{
    //productId,rewardId,rewardAmount
    [CSVColumn] public string productId;
    [CSVColumn] public int rewardId;
    [CSVColumn] public int rewardAmount;
}

public class PurchaseFactory
{
    private IAPProductInfo[] iAPProductInfos;
    public IAPProductInfo[] IAPProductInfos
    {
        get { return iAPProductInfos; }
    }

    private Dictionary<string, List<ItemArgs>> iAPRewardItems = new Dictionary<string, List<ItemArgs>>();


    public PurchaseFactory()
    {
        iAPProductInfos = TableManager.Get<IAPProductInfo>("Table/iap_product_infos").ToArray();
        List<IAPRewardItem> rewardItems = TableManager.Get<IAPRewardItem>("Table/iap_product_rewards").ToList();

        foreach (IAPRewardItem rewardItem in rewardItems)
        {
            if (!iAPRewardItems.ContainsKey(rewardItem.productId))
            {
                iAPRewardItems.Add(rewardItem.productId, new List<ItemArgs>());
            }

            ItemArgs itemArgs = new ItemArgs(rewardItem.rewardId, rewardItem.rewardAmount);
            iAPRewardItems[rewardItem.productId].Add(itemArgs);
        }
    }

    public List<ItemArgs> GetRewardItems(string id)
    {
        if (iAPRewardItems == null || iAPRewardItems.Count == 0)
        {
            return null;
        }

        if (!iAPRewardItems.ContainsKey(id))
        {
            return null;
        }

        if(iAPRewardItems[id].Count == 0)
        {
            return null;
        }

        return iAPRewardItems[id];
    }

    public IAPProductInfo GetPurchase(string id)
    {
        if (iAPProductInfos == null || iAPProductInfos.Length == 0)
        {
            return null;
        }

        IAPProductInfo productInfo = iAPProductInfos.FirstOrDefault(x => x.productId == id);
        if (productInfo == null)
        {
            return null;
        }

        return productInfo;
    }

    public MemberShipType? GetMemberShipType(string productId)
    {
        if(productId == "membership_vip")
        {
            return MemberShipType.VIP;
        }
        else if (productId == "plant_pass")
        {
            return MemberShipType.Garden;
        }
        else if (productId == "noads")
        {
            return MemberShipType.NoAdsPermanent;
        }
        else if(productId == "membership_noads")
        {
            return MemberShipType.NoAds;
        }
        else if(productId == "membership_village_royal")
        {
            return MemberShipType.VillageRoyal;
        }

        return null;
    }

    public IAPProductInfo[] GetIAPProductInfosToResetBuyLimit(BuyLimitResetType resetType)
    {
        if (iAPProductInfos == null || iAPProductInfos.Length == 0)
        {
            return null;
        }

        return iAPProductInfos.Where(x => x.buyLimitReset == resetType).ToArray();
    }
}