using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using System.Numerics;
using UniRx;

public class AnotherWorldEventSystem : IInitializable
{
    [System.Serializable]
    public class AnotherWorldCurrencySaveData
    {
        public int nowVersion = 1;
    }
    private AnotherWorldBonusStatSystem anotherWorldBonusStatSystem;
    public AnotherWorldBonusStatSystem BonusStatSystem
    {
        get { return anotherWorldBonusStatSystem; }
    }
    private AnotherWorldTraitSystem anotherWorldTraitSystem;
    public AnotherWorldTraitSystem TraitSystem
    {
        get { return anotherWorldTraitSystem; }
    }
    private AnotherWorldStageSystem anotherWorldStageSystem;
    public AnotherWorldStageSystem StageSystem
    {
        get { return anotherWorldStageSystem; }
    }
    private SMEventCoinShopSystem sMEventCoinShopSystem;
    public SMEventCoinShopSystem CoinShopSystem
    {
        get { return sMEventCoinShopSystem; }
    }
    [Inject] private PeriodicResetHandler _periodicResetHandler;

    private static AnotherWorldEventSystem instance;
    public static AnotherWorldEventSystem Instance
    {
        get { return instance; }
    }

    public static string REDDOT_BASE = "AW/";
    public static int SAVE_VERSION = 4;
    
    public void Initialize()
    {
        instance = this;
        // anotherWorldBonusStatSystem = new AnotherWorldBonusStatSystem(SAVE_VERSION);
        anotherWorldStageSystem = new AnotherWorldStageSystem(_periodicResetHandler, false, SAVE_VERSION);
        // anotherWorldTraitSystem = new AnotherWorldTraitSystem(SAVE_VERSION);

        // sMEventCoinShopSystem = new SMEventCoinShopSystem(10 + SAVE_VERSION, 1);

        // VersionResetCheck();

        // anotherWorldTraitSystem.SetNowStage(anotherWorldStageSystem.GetLastClearStage());

        // CreatePass();

        // if(IsActivePass())
        // {
        //     anotherWorldStageSystem.SetActivePass();
        // }

        // anotherWorldStageSystem.OnClearStage.Subscribe(stage =>
        // {
        //     anotherWorldTraitSystem.SetNowStage(stage);
        //     _pass.SetLevel(stage);
        //     anotherWorldTraitSystem.CheckRedDot();
        // });

        // _pass.OnActivateAdvanced.Subscribe(_ =>
        // {
        //     anotherWorldStageSystem.SetActivePass();
        // });

        _periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "AW_Ticket", ResetTicket);
    }

    public void VersionResetCheck()
    {
        AnotherWorldCurrencySaveData saveData = SaveDataManager.Instance.Get<AnotherWorldCurrencySaveData>("AW_Curen");
        if(saveData.nowVersion < SAVE_VERSION)
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            itemsDB.SetItem(AnotherWorldStageSystem.TICKET_ID, AnotherWorldStageSystem.TICKET_MAX);
            itemsDB.SetItem(124, 0);
            itemsDB.SetItem(125, 0);

            for(int i = 105; i <= 113; i++)
            {
                itemsDB.SetItem(i, 0);
            }
            saveData.nowVersion = SAVE_VERSION;
        }
    }

    public void ResetTicket()
    {
        // if(IsActivePass())
        // {
        //     AnotherWorldStageSystem.TICKET_MAX = AnotherWorldStageSystem.PASS_ACTIVE_TICKET_MAX;
        // }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger currentTicket = itemsDB.GetItem(AnotherWorldStageSystem.TICKET_ID).value;
        if(currentTicket < AnotherWorldStageSystem.TICKET_MAX)
        {
            itemsDB.AddItem(AnotherWorldStageSystem.TICKET_ID, AnotherWorldStageSystem.TICKET_MAX - currentTicket);
        }
    }


    public void CreatePass()
    {
        List<PassNodeData> passNodeDataList = TableManager.Get<PassNodeData>("Table/another_world_pass");
        Pass.SaveData saveData = SaveDataManager.Instance.Get<Pass.SaveData>("another_world_pass" + SAVE_VERSION);

        List<PassNode> passNodes = new List<PassNode>();
        foreach (var node in passNodeDataList)
        {
            passNodes.Add(new PassNode(node));
        }
        // _pass = _passFactory.Create(60, 1, passNodes, saveData);

        // _pass.LinkRedDot(REDDOT_BASE + "pass");
        // _pass.SetLevel(anotherWorldStageSystem.GetLastClearStage());
    }

    public NemoInfoDatabase.NemoStatData GetNemoStat(int nemoId)
    {
        NemoInfoDatabase.NemoStatData hapStat = NemoStatGetter.GetNemoHapStat(nemoId, -1, -1, anotherWorldTraitSystem.GetAddStats());
        NemoInfoDatabase.NemoStatData bonusStats = anotherWorldBonusStatSystem.GetAddStats();
        NemoInfoDatabase.NemoStatData totalStats = hapStat;
        totalStats.hp += hapStat.hp * bonusStats.hp / 100f;
        totalStats.damage += hapStat.damage * bonusStats.damage / 100f;
        
        if(totalStats.size == 0)
        {
            totalStats.size = 1;
        }

        totalStats.finalDamage = totalStats.finalDamage / 100f + 1;

        return totalStats;
    }

    // public bool IsActivePass()
    // {
    //     return _pass.IsPremiumActivated 
    //     || _pass.IsAdvancedActivated;
    // }

    public List<ItemArgs> OnActivePassPremium()
    {
        List<ItemArgs> itemArgsList = new List<ItemArgs>();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemArgsList.Add(new ItemArgs(AnotherWorldStageSystem.TICKET_ID, 3));
        itemArgsList.Add(new ItemArgs(125, 500));

        itemsDB.AddItem(itemArgsList);

        // _pass.ActivateAdvanced();
        // _pass.ActivatePremium();

        return itemArgsList;
    }

    public ItemArgs GetActiveCost()
    {
        return new ItemArgs(28, 13000);
    }

    public bool IsCostEnoughForPass()
    {
        ItemArgs cost = GetActiveCost();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger currentAmount = itemsDB.GetItem(cost.id).value;

        return currentAmount >= cost.value;
    }

    public List<ItemArgs> OnPurchasePass()
    {
        List<ItemArgs> itemArgsList = new List<ItemArgs>();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemArgs cost = GetActiveCost();

        if(IsCostEnoughForPass())
        {
            itemsDB.AddItem(cost.id, -cost.value);
            itemArgsList.AddRange(OnActivePassPremium());
        }

        return itemArgsList;
    }
}
