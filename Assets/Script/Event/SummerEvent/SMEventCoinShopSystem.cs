using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using UniRx;
using UnityEngine;

public class SMEventCoinShopSystem : ISMEvent, IDisposable
{
    public class CoinShopData
    {
        //id,item_id,amount,cost_id,cost_amount,count
        [CSVColumn] public int id;
        [CSVColumn] public int item_id;
        [CSVColumn] public BigInteger amount;
        [CSVColumn] public int cost_id;
        [CSVColumn] public BigInteger cost_amount;
        [CSVColumn] public int count;
        [CSVColumn] public int page;
    }

    [System.Serializable]
    public class SaveData
    {
        public Dictionary<int, CoinShopSaveElement> coinShopSaveData = new Dictionary<int, CoinShopSaveElement>();
    }
    
    public class CoinShopSaveElement
    {
        public int buyCount;
    }

    public int ID { get; protected set; }
    public virtual string saveName => "sm_event_coin_";
    public virtual string tableName => "Table/event_coin_shop_summer_";

    private int CoinId;

    private Dictionary<int, CoinShopData> coinShopData;
    public Dictionary<int, CoinShopData> CoinShopDatas => coinShopData;
    private SaveData saveData;

    private string RedDotPath = "EventCoinShop_";
    private CompositeDisposable disposable = new CompositeDisposable();

    public SMEventCoinShopSystem(int id, int coinId)
    {
        ID = id;
        RedDotPath = "EventCoinShop_" + ID;
        CoinId = coinId;

        Init(id);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        disposable.Add(itemsDB.OnUseItem.Subscribe((itemArgs) =>
        {
            if (itemArgs.id == CoinId)
            {
                RestoreRedDot();
            }
        }));
        RestoreRedDot();
    }

    public void SetRedDotPath(string path)
    {
        this.RedDotPath = path;
    }

    public void Dispose()
    {
        disposable.Dispose();
    }

    public CoinShopData[] GetPageData(int page)
    {
        return coinShopData.Values.Where(data => data.page == page).ToArray();
    }


    public void Init(int id)
    {
        ID = id;

        saveData = SaveDataManager.Instance.Get<SaveData>(saveName + id);

        coinShopData = new Dictionary<int, CoinShopData>();
        
        var coinShopDataList = TableManager.Get<CoinShopData>( tableName + id);
        foreach (var data in coinShopDataList)
        {
            if (!coinShopData.ContainsKey(data.id))
            {
                coinShopData.Add(data.id, data);
            }
        }
    }

    public void AddPurchaseCount(int id, int count)
    {
        if (!saveData.coinShopSaveData.ContainsKey(id))
        {
            saveData.coinShopSaveData.Add(id, new CoinShopSaveElement());
        }

        saveData.coinShopSaveData[id].buyCount += count;
    }

    public int GetPurchaseCount(int id)
    {
        if (saveData.coinShopSaveData.ContainsKey(id))
        {
            return saveData.coinShopSaveData[id].buyCount;
        }
        return 0; // If not purchased yet, return 0
    }

    public CoinShopData GetCoinShopData(int id)
    {
        if (coinShopData.ContainsKey(id))
        {
            return coinShopData[id];
        }
        return null;
    }

    public void RestoreRedDot()
    {
        int[] ids = coinShopData.Keys.ToArray();

        for(int i = 0; i < ids.Length; i++)
        {
            if (IsCanPurchase(ids[i]))
            {
                RedDotController.ActiveRedDot(RedDotPath);
                return; // If any item can be purchased, set red dot
            }
        }

        RedDotController.DisableRedDot(RedDotPath);
    }

    public bool IsCanPurchase(int id)
    {

        if(IsBuyCountEnough(id))
        {
            if(IsCostEnough(id))
            {
                return true;
            }
        }

        return false; // Item not found
    }

    public bool IsBuyCountEnough(int id)
    {
        if (coinShopData.ContainsKey(id))
        {
            CoinShopData data = coinShopData[id];
            if (saveData.coinShopSaveData.ContainsKey(id))
            {
                return saveData.coinShopSaveData[id].buyCount < data.count;
            }
            return true; // If not purchased yet, can purchase
        }
        return false; // Item not found
    }

    public bool IsCostEnough(int id)
    {
        if (coinShopData.ContainsKey(id))
        {
            CoinShopData data = coinShopData[id];
            ItemsDB itemDB = DatabaseCenter.Get<ItemsDB>();
            BigInteger currentCoinAmount = itemDB.GetItem(data.cost_id).value;

            return data.cost_amount <= currentCoinAmount;
        }
        return false; // Item not found
    }

    public List<ItemArgs> PurchaseItem(int id)
    {
        if(IsCanPurchase(id) == false)
        {
            return null;
        }

        List<ItemArgs> itemArgsList = new List<ItemArgs>();
        ItemsDB itemDB = DatabaseCenter.Get<ItemsDB>();

        if (coinShopData.ContainsKey(id))
        {
            CoinShopData data = coinShopData[id];
            
            BigInteger currentCoinAmount = itemDB.GetItem(data.cost_id).value;

            if(data.cost_amount <= currentCoinAmount)
            {
                itemDB.AddItem(data.item_id, data.amount);
                itemDB.AddItem(data.cost_id, -data.cost_amount);

                itemArgsList.Add(new ItemArgs(data.item_id, data.amount));    
                AddPurchaseCount(id, 1);
            }
        }

        return itemArgsList;
    }

    public void ResetPurchaseCount()
    {
        saveData.coinShopSaveData.Clear();
        RestoreRedDot();
    }
}
