using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using BackEnd;
using UniRx;
using System;

public class IAPRewardHandler : IDisposable
{
    [Inject] private PurchaseFactory purchaseFactory;
    [Inject] private MemberShipSystem memberShipSystem;
    [Inject] private LevelPassSystem levelPassSystem;
    // [Inject] private GuaidMissionSystem guaidMissionSystem;
    [Inject] private LimitTimePackageSystem limitTimePackageSystem;
    [Inject] private AnotherWorldEventSystem anotherWorldEventSystem;

    private List<ItemArgs> rewardViewItems = new List<ItemArgs>();
    public List<ItemArgs> RewardViewItems => rewardViewItems;

    private CompositeDisposable disposables = new CompositeDisposable();

    public Subject<Unit> OnPurchaseSubject = new Subject<Unit>();

    public IAPRewardHandler()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.OnChangedItemValue.Subscribe(id =>
        {
            if(id == 200)
            {
                AttendanceSystem.SaveData attend = SaveDataManager.Instance.Get<AttendanceSystem.SaveData>("Attendance/All");
                attend.isBuyAnyIAP = true;
                SaveDataManager.Instance.SaveImmediately();

                if(AttendanceSystem.Instance != null)
                {
                    AttendanceSystem.Instance.CheckAttendanceLock();
                }
            }

            if(id == 201) //vip활성화
            {
                ActiveMembership("membership_vip");
            }

            if(id == 202) //원예의 달인 활성화
            {
                ActiveMembership("plant_pass");
            }

            if(id == 203) //광고제거 멤버쉽 활성화
            {
                ActiveMembership("membership_noads");
            }

            if(id == 204) //평생 광고제거 활성화
            {
                ActiveMembership("noads");
            }

            if(id == 205) 
            {
                ActiveMembership("membership_village_royal");
            }
        }).AddTo(disposables);
    }

    public void Dispose()
    {
        disposables.Dispose();
    }

    public void ClearList()
    {
        rewardViewItems.Clear();
    }

    public bool OnPurchase(string productId)
    {
        if(ActiveMembership(productId))
        {
            return true;
        }
        if (OnClaimLevelPass(productId))
        {
            return true;
        }
        if(OnGuaidPurchase(productId))
        {
            return true;
        }

        OnClaimPackage(productId);
        return true;
    }

    public bool OnGuaidPurchase(string productId)
    {
        if(productId == "guaid_mission_premium")
        {
            // guaidMissionSystem.ActivatePremium();
            SaveDataManager.Instance.SaveImmediately();
            return true;
        }

        return false;
    }
        
    public void OnClaimPackage(string productId)
    {
        List<ItemArgs> itemArgs = purchaseFactory.GetRewardItems(productId);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemArgs[] rewards = itemsDB.AddItem(itemArgs);
        SaveDataManager.Instance.SaveImmediately();
        rewardViewItems.AddRange(rewards);

        try
        {
            PuchaseButton.PackageSaveData packageSaveData = SaveDataManager.Instance.Get<PuchaseButton.PackageSaveData>(productId);
            packageSaveData.buyCount += 1;
            limitTimePackageSystem.DisablePackage(productId);
        }
        catch (System.Exception e)
        {
            Backend.GameLog.InsertLogV2("iap_error", new Param().Add("error", e.Message));
        }

        OnPurchaseSubject.OnNext(Unit.Default);


        // OnPurchaseSubject.OnNext(Unit.Default);

        // ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        // itemRewardPopup.SetReward(itemArgs);
        LogRewardItem(productId);

    }
    public void LogRewardItem(string productID)
    {
        List<ItemArgs> itemArgs = purchaseFactory.GetRewardItems(productID);
        if (itemArgs == null)
        {
            Debug.Log("No reward items found for product ID: " + productID);
            return;
        }

        Param param = new Param();
        param.Add("product_id", productID);
        foreach (var itemArg in itemArgs)
        {
            param.Add("item" + itemArg.id.ToString(), itemArg.value.ToString());
        }
        Backend.GameLog.InsertLogV2("iap_reward_p", param);

        Debug.Log("LogRewardItem: " + productID + " - " + itemArgs.Count + " items logged.");
    }

    public bool OnClaimLevelPass(string productId)
    {
        if(productId == "stage_pass")
        {
            levelPassSystem.BuyPass(LevelPassSystem.PassType.stage);
            SaveDataManager.Instance.SaveImmediately();
            LogRewardItem(productId);
            return true;
        }

        if(productId == "stage_pass_world2")
        {
            levelPassSystem.BuyPassWorld2(LevelPassSystem.PassType.stage);
            SaveDataManager.Instance.SaveImmediately();
            LogRewardItem(productId);
            return true;
        }

        if(productId == "another_world_pass_1")
        {
            List<ItemArgs> itemArgsList = anotherWorldEventSystem.OnActivePassPremium();
            SaveDataManager.Instance.SaveImmediately();
            rewardViewItems.AddRange(itemArgsList);
            LogRewardItem(productId);
            return true;
        }

        return false;
    }

    public bool ActiveMembership(string productId)
    {
        MemberShipType? memeberShipType = purchaseFactory.GetMemberShipType(productId);
        if(memeberShipType == null)
        {
            return false;
        }

        MemberShip targetMemberShip = memberShipSystem.GetMemberShip(memeberShipType.Value);
        List<ItemArgs> reward = targetMemberShip.ActiveMemberShip(30);
        SaveDataManager.Instance.SaveImmediately();
        rewardViewItems.AddRange(reward);
        LogRewardItem(productId);
        return true;
    }
}
