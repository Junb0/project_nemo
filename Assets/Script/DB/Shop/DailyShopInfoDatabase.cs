using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopElementInfo
{
    [CSVColumn] public string name;
    [CSVColumn] public int priceType;
    [CSVColumn] public int priceCount;

    [CSVColumn] public int itemType;
    [CSVColumn] public int itemCount;
}

public class DailyShopElementInfo : ShopElementInfo
{
    [CSVColumn] public int id;
    [CSVColumn] public int limitCount;
    [CSVColumn] public string tagText;
}

public class DailyShopInfoDatabase : Database
{
    private DailyShopElementInfo[] _dailyShopElementInfos;

    public DailyShopElementInfo[] DailyShopElementInfos
    {
        get
        {
            return _dailyShopElementInfos;
        }
    }
    public DailyShopInfoDatabase()
    {
        _dailyShopElementInfos = TableManager.Get<DailyShopElementInfo>("Table/daily_shop").ToArray();
    }

    public DailyShopElementInfo GetDailyShopElementInfo(int id)
    {
        for(int i = 0; i < _dailyShopElementInfos.Length; i++)
        {
            if(_dailyShopElementInfos[i].id == id)
            {
                return _dailyShopElementInfos[i];
            }
        }

        return null;
    }

    public int GetRandomId()
    {
        int randomIndex = Random.Range(0, _dailyShopElementInfos.Length);
        return _dailyShopElementInfos[randomIndex].id;
    }
}
