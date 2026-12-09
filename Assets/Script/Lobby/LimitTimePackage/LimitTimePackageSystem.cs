using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

[System.Serializable]
public class LimitTimePackageData
{
    //id	name	limit_min	package_id	purchase_limit
    [CSVColumn] public int id;
    [CSVColumn] public string name;
    [CSVColumn] public int limit_min; // Minimum purchase limit, 0 means no limit
    [CSVColumn] public string package_id; // ID of the package to be purchased
    [CSVColumn] public int purchase_limit; // Purchase limit, 0 means no limit
    [CSVColumn] public bool is_shop_item; // Indicates if the package is a shop item
    [CSVColumn] public int world; // World requirement for activation
    [CSVColumn] public int stage; // Stage requirement for activation
}

[System.Serializable]
public class LimitTimePackageSaveDataElement
{
    public int id;
    public System.DateTime endTime = System.DateTime.MinValue;
    public int purchaseCount = 0;
}

[System.Serializable]
public class LimitTimePackageSaveData
{
    public List<LimitTimePackageSaveDataElement> active = new List<LimitTimePackageSaveDataElement>();
    public List<int> appeared = new List<int>(); // List of package IDs that have appeared
}

public class LimitTimePackage
{
    private LimitTimePackageData limitTimePackageData;
    public LimitTimePackageData LimitTimePackageData
    {
        get { return limitTimePackageData; }
    }

    private LimitTimePackageSaveDataElement limitTimePackageSaveDataElement;
    public LimitTimePackageSaveDataElement LimitTimePackageSaveDataElement
    {
        get { return limitTimePackageSaveDataElement; }
    }

    public LimitTimePackage(LimitTimePackageData limitTimePackageData, LimitTimePackageSaveDataElement limitTimePackageSaveDataElement)
    {
        this.limitTimePackageData = limitTimePackageData;
        this.limitTimePackageSaveDataElement = limitTimePackageSaveDataElement;
    }

    public System.TimeSpan GetRemainingTime()
    {
        return limitTimePackageSaveDataElement.endTime - BackEndManager.Instance.GetCurrentServerTime();
    }
}

public class LimitTimePackageSystem : ITickable, IInitializable
{
    private Dictionary<int, LimitTimePackageData> limitTimePackages = new Dictionary<int, LimitTimePackageData>();
    private List<LimitTimePackage> activeLimitTimePackage = new List<LimitTimePackage>();
    public List<LimitTimePackage> ActiveLimitTimePackage
    {
        get { return activeLimitTimePackage; }
    }

    private LimitTimePackageSaveData limitTimePackageSaveData;

    private float tickTimer = 0;

    [Inject] private PurchaseFactory purchaseFactory;
    [Inject] private IAPManager iAPManager;
    [Inject] private ShopItemSystem shopItemSystem;

    public Subject<LimitTimePackage> OnActivePackage = new Subject<LimitTimePackage>();
    public Subject<string> OnDisablePackage = new Subject<string>();

    public LimitTimePackageSystem()
    {
        List<LimitTimePackageData> limitTimePackageDataList = TableManager.Get<LimitTimePackageData>("Table/limittime_package");
        limitTimePackageSaveData = SaveDataManager.Instance.Get<LimitTimePackageSaveData>("LimitPackage");

        foreach (var data in limitTimePackageDataList)
        {
            limitTimePackages.Add(data.id, data);
        }
        
        foreach (var saveData in limitTimePackageSaveData.active)
        {
            if (limitTimePackages.TryGetValue(saveData.id, out LimitTimePackageData limitTimePackageData))
            {
                LimitTimePackage limitTimePackage = new LimitTimePackage(limitTimePackageData, saveData);
                activeLimitTimePackage.Add(limitTimePackage);
            }
        }

        CheckAllLimit();
    }

    public void Initialize()
    {
        shopItemSystem.OnPurchaseShopItem.Subscribe(packageId =>
        {
            DisablePackage(packageId);
        });

    }

    public Dictionary<int, LimitTimePackageData> LimitTimePackages => limitTimePackages;

    public void Tick()
    {
        tickTimer += Time.deltaTime;

        if (tickTimer >= 1f)
        {
            tickTimer = 0;
            CheckAllLimit();
        }
    }

    public void ActivePackage(int id)
    {
        if(limitTimePackageSaveData.appeared.Contains(id))
        {
            Debug.Log("Limit Time Package Id " + id + " has already appeared.");
            return;
        }

        if(activeLimitTimePackage.Exists(package => package.LimitTimePackageData.id == id))
        {
            Debug.Log("Limit Time Package Id " + id + " is already active.");
            // Package is already active
            return;
        }

        Debug.Log("Activate Limit Time Package Id : " + id);

        if (limitTimePackages.TryGetValue(id, out LimitTimePackageData limitTimePackageData))
        {
            LimitTimePackageSaveDataElement limitTimePackageSaveDataElement = new LimitTimePackageSaveDataElement
            {
                id = id,
                endTime = BackEndManager.Instance.GetCurrentServerTime().AddMinutes(limitTimePackageData.limit_min),
                purchaseCount = 0
            };
            LimitTimePackage limitTimePackage = new LimitTimePackage(limitTimePackageData, limitTimePackageSaveDataElement);
            activeLimitTimePackage.Add(limitTimePackage);

            limitTimePackageSaveData.active.Add(limitTimePackageSaveDataElement);
            OnActivePackage.OnNext(limitTimePackage);

            limitTimePackageSaveData.appeared.Add(id); // Add to appeared list
        }
    }

    public void CheckAllLimit()
    {
        System.DateTime now = BackEndManager.Instance.GetCurrentServerTime();
        
        LimitTimePackage[] cachePackages = activeLimitTimePackage.ToArray();
        for (int i = 0; i < cachePackages.Length; i++)
        {
            LimitTimePackage limitTimePackage = cachePackages[i];
            if (limitTimePackage.LimitTimePackageSaveDataElement.endTime < now)
            {
                DisablePackage(limitTimePackage.LimitTimePackageData.id);
            }
        }
    }

    public void DisablePackage(int id)
    {
        if(id == -1)
        {
            return;
        }
        for (int i = 0; i < activeLimitTimePackage.Count; i++)
        {
            if(activeLimitTimePackage[i] == null)
            {
                continue; // Skip null entries
            }

            if(activeLimitTimePackage[i].LimitTimePackageData == null)
            {
                continue; // Skip packages with null data
            }
            if (activeLimitTimePackage[i].LimitTimePackageData.id == id)
            {
                string key = activeLimitTimePackage[i].LimitTimePackageData.package_id;
                limitTimePackageSaveData.active.Remove(activeLimitTimePackage[i].LimitTimePackageSaveDataElement);
                activeLimitTimePackage.RemoveAt(i);
                --i;
                OnDisablePackage.OnNext(key);
            }
        }
    }

    public void DisablePackage(string packageId)
    {
        DisablePackage(GetPackageID(packageId));
    }

    public int GetPackageID(string packageId)
    {
        foreach (var package in limitTimePackages)
        {
            if (package.Value.package_id == packageId)
            {
                return package.Key;
            }
        }
        return -1; // Not found
    }

    public LimitTimePackage GetLimitTimePackage(int id)
    {
        foreach (var package in activeLimitTimePackage)
        {
            if (package.LimitTimePackageData.id == id)
            {
                return package;
            }
        }
        return null;
    }

    public LimitTimePackageData[] GetLimitTimePackageBeforeWorldStage(int world, int stage)
    {
        List<LimitTimePackageData> result = new List<LimitTimePackageData>();

        foreach (var package in limitTimePackages.Values)
        {
            if(package.world == 0 && package.stage == 0)
            {
                continue;
            }

            if(package.world == world && package.stage <= stage)
            {
                result.Add(package);
                continue;
            }

            if (package.world < world)
            {
                result.Add(package);
                continue;
            }
        }

        return result.ToArray();
    }
}
