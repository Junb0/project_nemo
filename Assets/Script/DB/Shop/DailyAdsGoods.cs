using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class DailyAdsGoods
{
    [System.Serializable]
    public class DailyAdsGoodsData
    {
        public int getCount = 0;
    }
    
    private ShopElementInfo shopElementInfo;
    public ShopElementInfo ShopElementInfo => shopElementInfo;
    private string key;
    public string Key => key;
    
    private DailyAdsGoodsData dailyAdsGoodsData;
    public int GetCount => dailyAdsGoodsData.getCount;
    private int defaultGetCount;
    private int maxAdsCount = 2;
    public int MaxAdsCount => maxAdsCount;
    public DailyAdsGoods(ShopElementInfo shopElementInfo, string key, int defaultGetCount = 0, int maxAdsCount = 2)
    {
        this.shopElementInfo = shopElementInfo;
        this.key = key;
        this.defaultGetCount = defaultGetCount;
        this.maxAdsCount = maxAdsCount;

        dailyAdsGoodsData = SaveDataManager.Instance.Get<DailyAdsGoodsData>(key);
        RestoreRedDot();
    }

    public void Initialize(PeriodicResetHandler periodicResetHandler)
    {
        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, key, ResetCount);
    }

    public void RestoreRedDot()
    {
        string redDotKey = "Shop/Package/" + Key;
        if(dailyAdsGoodsData.getCount >= 1)
        {
            RedDotController.DisableRedDot(redDotKey);
        }
        else
        {
            RedDotController.ActiveRedDot(redDotKey);
        }
    }

    public void ResetCount()
    {
        dailyAdsGoodsData.getCount = 0;

        if(dailyAdsGoodsData.getCount < defaultGetCount)
        {
            dailyAdsGoodsData.getCount = defaultGetCount;
        }
        RestoreRedDot();
    }
    
    public ItemArgs DoPurchase()
    {
        ItemArgs itemArgs = new ItemArgs(shopElementInfo.itemType, shopElementInfo.itemCount);
        dailyAdsGoodsData.getCount++;

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(new List<ItemArgs>{ itemArgs });
        RestoreRedDot();

        return itemArgs;
    }

    public static DailyAdsGoods CreateGold()
    {
        ShopElementInfo shopElementInfo = new ShopElementInfo
        {
            name = "2000 골드",
            priceType = 0,
            priceCount = 0,
            itemType = 11,
            itemCount = 2000
        };
        return new DailyAdsGoods(shopElementInfo, "GoldAdsGoods");
    }

    public static DailyAdsGoods CreateDia()
    {
        ShopElementInfo shopElementInfo = new ShopElementInfo
        {
            name = "100 다이아",
            priceType = 0,
            priceCount = 0,
            itemType = 12,
            itemCount = 100
        };
        return new DailyAdsGoods(shopElementInfo, "DiaAdsGoods");
    }
    public static DailyAdsGoods CreatePVPTicket()
    {
        ShopElementInfo shopElementInfo = new ShopElementInfo
        {
            name = "아레나 입장티켓 2장",
            priceType = 0,
            priceCount = 0,
            itemType = 31,
            itemCount = 2
        };
        return new DailyAdsGoods(shopElementInfo, "PVPTicketAdsGoods", 1);
    }
    public static DailyAdsGoods CreateTreasureTicket()
    {
        ShopElementInfo shopElementInfo = new ShopElementInfo
        {
            name = "보물 뽑기 티켓 1장",
            priceType = 0,
            priceCount = 0,
            itemType = 19,
            itemCount = 1
        };
        return new DailyAdsGoods(shopElementInfo, "TreasureTicketAdsGoods", 0, 1);
    }
    public static DailyAdsGoods CreateTimeTicket()
    {
        ShopElementInfo shopElementInfo = new ShopElementInfo
        {
            name = "시간 가속권(1분) 10장",
            priceType = 0,
            priceCount = 0,
            itemType = 44,
            itemCount = 10
        };
        return new DailyAdsGoods(shopElementInfo, "TimeTicketAdsGoods", 0, 1);
    }
}
