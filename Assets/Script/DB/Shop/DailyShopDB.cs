using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using UniRx;

[DatabaseDependency(typeof(DailyShopInfoDatabase))]
public class DailyShopDB : Database, IDatabaseLoad
{
    [System.Serializable]
    public class DailyShopData
    {
        public int recycleCount = 0;
        public bool[] isPurchased;
        public int[] purchaseIds;
    }

    private DailyShopData dailyShopData = new DailyShopData();
    public Subject<int> PurchaseSubject = new Subject<int>();
    public Subject<Unit> RecycleSubject = new Subject<Unit>();
    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }

    public DailyShopDB()
    {
        dailyShopData = SaveDataManager.Instance.Get<DailyShopData>("DailyShopDB");
    }


    public DailyShopElementInfo[] GetNowElements()
    {
        DailyShopElementInfo[] dailyShopElementInfos = new DailyShopElementInfo[5];

        DailyShopInfoDatabase dailyShopInfoDatabase = DatabaseCenter.Get<DailyShopInfoDatabase>();

        for(int i = 0; i < 5; i++)
        {
            dailyShopElementInfos[i] = dailyShopInfoDatabase.GetDailyShopElementInfo(dailyShopData.purchaseIds[i]);
            Debug.Log("NOW PU: " + dailyShopData.purchaseIds[i]);
        }

        return dailyShopElementInfos;
    }

    public int GetRecycleCount()
    {
        return dailyShopData.recycleCount;
    }
    public bool isPurchased(int index)
    {
        return dailyShopData.isPurchased[index];
    }

    public List<ItemArgs> Purchase(int index)
    {
        DailyShopInfoDatabase dailyShopInfoDatabase = DatabaseCenter.Get<DailyShopInfoDatabase>();
        DailyShopElementInfo dailyShopElementInfo = dailyShopInfoDatabase.GetDailyShopElementInfo(dailyShopData.purchaseIds[index]);
    
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        List<KeyValuePair<int, int>> values = new List<KeyValuePair<int, int>>();
        values.Add(new KeyValuePair<int, int>(dailyShopElementInfo.itemType, dailyShopElementInfo.itemCount));
        values.Add(new KeyValuePair<int, int>(dailyShopElementInfo.priceType, -dailyShopElementInfo.priceCount));

        ItemArgs addItemArgs = new ItemArgs(dailyShopElementInfo.itemType, dailyShopElementInfo.itemCount);

        if(itemsDB.AddItem(values.ToArray()))
        {
            dailyShopData.isPurchased[index] = true;
            PurchaseSubject.OnNext(index);
        }

        return new List<ItemArgs>() { addItemArgs };
    }

    public void Recycle()
    {
        dailyShopData.recycleCount++;
        ResetAll();

        RecycleSubject.OnNext(Unit.Default);
    }

    public void ResetAll()
    {
        DailyShopInfoDatabase dailyShopInfoDatabase = DatabaseCenter.Get<DailyShopInfoDatabase>();
        dailyShopData.purchaseIds = new int[5];
        dailyShopData.isPurchased = new bool[5];
        for(int i = 0; i < 5; i++)
        {
            dailyShopData.isPurchased[i] = false;
            int randomId = dailyShopInfoDatabase.GetRandomId();
            dailyShopData.purchaseIds[i] = randomId;
        }
    }

    public DailyShopElementInfo[] GetRandomPurchase()
    {
        DailyShopElementInfo[] dailyShopElementInfos = new DailyShopElementInfo[5];

        DailyShopInfoDatabase dailyShopInfoDatabase = DatabaseCenter.Get<DailyShopInfoDatabase>();

        for(int i = 0; i < 5; i++)
        {
            int randomId = Random.Range(1, dailyShopInfoDatabase.DailyShopElementInfos.Length);
        
            dailyShopElementInfos[i] = dailyShopInfoDatabase.GetDailyShopElementInfo(randomId);
        }

        return dailyShopElementInfos;
    }
}
