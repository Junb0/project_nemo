using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using CodeStage.AntiCheat.ObscuredTypes;

public enum MemberShipType
{
    VIP,
    NoAds,
    NoAdsPermanent,
    Garden,
    VillageRoyal
}

public class MemberShipData
{
    public List<ItemArgs> dayRewards = new List<ItemArgs>();
    public List<ItemArgs> activateRewards = new List<ItemArgs>();
    public MemberShipType memberShipType;
    public bool isPermanent;
    public bool isRuby = false;
    public ItemArgs rubyPrice;
}

[System.Serializable]
public class MemberShipSaveData
{
    public System.DateTime endTime = System.DateTime.MinValue;
    public ObscuredBool hasDailyReward = false;
    public ObscuredBool isPermanentActive = false;
}

public class MemberShip
{
    private MemberShipSaveData memberShipSaveData;
    private MemberShipData memberShipData;
    public MemberShipData MemberShipData
    {
        get { return memberShipData; }
    }

    public Subject<Unit> OnActiveMemberShip = new Subject<Unit>();
    public Subject<Unit> OnClaimDailyReward = new Subject<Unit>();

    public MemberShip(MemberShipData memberShipData, PeriodicResetHandler periodicResetHandler)
    {
        this.memberShipData = memberShipData;
        this.memberShipSaveData = SaveDataManager.Instance.Get<MemberShipSaveData>("Member" + memberShipData.memberShipType.ToString());
    
        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "Mem/"+memberShipData.memberShipType.ToString(),
        () => { 
            memberShipSaveData.hasDailyReward = false;
            RestoreRedDot();
        });
        RestoreRedDot();
    }

    public void RestoreRedDot()
    {
        if(IsActive())
        {
            if(!IsClaimedDailyReward())
            {
                RedDotController.ActiveRedDot("MemberShip/" + memberShipData.memberShipType.ToString());
            }
            else
            {
                RedDotController.DisableRedDot("MemberShip/" + memberShipData.memberShipType.ToString());
            }
        }
    }

    public List<ItemArgs> ClaimDailyReward()
    {
        memberShipSaveData.hasDailyReward = true;
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(memberShipData.dayRewards);

        SaveDataManager.Instance.Save();
        OnClaimDailyReward.OnNext(Unit.Default);
        RestoreRedDot();
    
        return memberShipData.dayRewards;
    }

    public System.DateTime GetEndTime()
    {
        if (memberShipSaveData.endTime == System.DateTime.MinValue)
        {
            return System.DateTime.MaxValue; // No end time set, return max value
        }
        return memberShipSaveData.endTime;
    }


    public virtual bool IsActive()
    {
        if (memberShipData.isPermanent)
        {
            if( memberShipSaveData.isPermanentActive)
            {
                return true;
            }
            return false;
        }

        System.DateTime now = BackEndManager.Instance.GetCurrentServerTime();
        if (memberShipSaveData.endTime < now)
        {
            return false;
        }
        return true;
    }

    public virtual List<ItemArgs> ActiveMemberShip(int addDay)
    {
        List<ItemArgs> rewards = new List<ItemArgs>();
        
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(memberShipData.activateRewards);
        rewards.AddRange(memberShipData.activateRewards);

        if (memberShipData.isPermanent)
        {
            memberShipSaveData.isPermanentActive = true;
            OnActiveMemberShip.OnNext(Unit.Default);
            RestoreRedDot();
            return rewards;
        }

        if(IsActive())
        {
            memberShipSaveData.endTime = memberShipSaveData.endTime.AddDays(addDay);
        }
        else
        {
            memberShipSaveData.endTime = BackEndManager.Instance.GetCurrentServerTime().AddDays(addDay);
        }

        OnActiveMemberShip.OnNext(Unit.Default);

        RestoreRedDot();
        return rewards;
    }

    public bool IsClaimedDailyReward()
    {
        if(memberShipData.dayRewards == null)
        {
            return true;
        }

        if(memberShipData.dayRewards.Count == 0)
        {
            return true;
        }

        return memberShipSaveData.hasDailyReward;
    }
}

public class MemberShipSystem
{
    private PeriodicResetHandler periodicResetHandler;
    private Dictionary<MemberShipType, MemberShip> memberShips = new Dictionary<MemberShipType, MemberShip>();

    public List<MemberShip> MemberShips
    {
        get { return new List<MemberShip>(memberShips.Values); }
    }

    public MemberShipSystem(PeriodicResetHandler periodicResetHandler)
    {
        this.periodicResetHandler = periodicResetHandler;
        
        memberShips.Add(MemberShipType.VIP, CreateVIP());
        memberShips.Add(MemberShipType.NoAds, CreateNoAds());
        memberShips.Add(MemberShipType.NoAdsPermanent, CreateNoAdsPermanent());
        memberShips.Add(MemberShipType.Garden, CreateGarden());
        memberShips.Add(MemberShipType.VillageRoyal, CreateVillageRoyal());

        CheckNoAdsDB();
        CheckVIPDB();
        CheckVillageRoyalDB();

        memberShips[MemberShipType.VIP].OnActiveMemberShip.Subscribe(_ =>
        {
            CheckVIPDB();
        });
        memberShips[MemberShipType.NoAds].OnActiveMemberShip.Subscribe(_ =>
        {
            CheckNoAdsDB();
        });
        memberShips[MemberShipType.NoAdsPermanent].OnActiveMemberShip.Subscribe(_ =>
        {
            CheckNoAdsDB();
        });
        memberShips[MemberShipType.VillageRoyal].OnActiveMemberShip.Subscribe(_ =>
        {
            CheckVillageRoyalDB();

            OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
            float maxAdd = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.HourglassMaxCountUp).value1;
            int maxTicket = (int)(100f + maxAdd);

            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            int nowTicket = (int)itemsDB.GetItem(43).value;

            int targetTicket = nowTicket + 100;
            if(targetTicket > maxTicket)
            {
                targetTicket = maxTicket;
            }
            itemsDB.SetItem(43, targetTicket);
        });

        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "MembershipCheck", CheckAll);
    }

    public void CheckAll()
    {
        CheckNoAdsDB();
        CheckVIPDB();
        CheckVillageRoyalDB();
    }

    public void CheckNoAdsDB()
    {
        MemberShip noAdsMemberShip = GetMemberShip(MemberShipType.NoAds);
        MemberShip noAdsPermanentMemberShip = GetMemberShip(MemberShipType.NoAdsPermanent);

        if(noAdsMemberShip.IsActive() || noAdsPermanentMemberShip.IsActive())
        {
            AdsDB adsDB = DatabaseCenter.Get<AdsDB>();
            adsDB.SetNoAds(true);
        }
        else
        {
            AdsDB adsDB = DatabaseCenter.Get<AdsDB>();
            adsDB.SetNoAds(false);
        }
    }

    public void CheckVIPDB()
    {
        MemberShip vipMemberShip = GetMemberShip(MemberShipType.VIP);
        if (!vipMemberShip.IsActive())
        {
            NemoLevelSuccessionDB nemoLevelSuccessionDB = DatabaseCenter.Get<NemoLevelSuccessionDB>();
            nemoLevelSuccessionDB.ResetVIPNemo(); // VIP가 비활성화되면 VIP 네모 초기화
        }
    }

    public void CheckVillageRoyalDB()
    {
        MemberShip villageRoyalMemberShip = GetMemberShip(MemberShipType.VillageRoyal);
        //모래시계 최대 100개 추가
        //획득량 2배
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        
        if (villageRoyalMemberShip.IsActive())
        {
            outGameValueDatabase.AddValue(OutGameValueDatabase.OutGameValueType.HourglassMaxCountUp,
                villageRoyalMemberShip.GetHashCode(), new OutGameValueDatabase.OutGameValueData { value1 = 100 });

            outGameValueDatabase.AddValue(OutGameValueDatabase.OutGameValueType.BuildElementResultPerUp,
                villageRoyalMemberShip.GetHashCode(), new OutGameValueDatabase.OutGameValueData { value1 = 3f });   
        }
        else
        {
            outGameValueDatabase.RemoveValue(OutGameValueDatabase.OutGameValueType.HourglassMaxCountUp, villageRoyalMemberShip.GetHashCode());
            outGameValueDatabase.RemoveValue(OutGameValueDatabase.OutGameValueType.BuildElementResultPerUp, villageRoyalMemberShip.GetHashCode());
        }
    }

    public MemberShip CreateVIP()
    {
        MemberShipData memberShipData = new MemberShipData();
        memberShipData.memberShipType = MemberShipType.VIP;
        memberShipData.dayRewards.Add(new ItemArgs(12, 200));
        memberShipData.dayRewards.Add(new ItemArgs(11, 10000));
        memberShipData.dayRewards.Add(new ItemArgs(19, 1));
        memberShipData.dayRewards.Add(new ItemArgs(34, 20));
        memberShipData.isPermanent = false;

        MemberShip memberShip = new MemberShip(memberShipData, periodicResetHandler);
        return memberShip;
    }

    public MemberShip CreateVillageRoyal()
    {
        MemberShipData memberShipData = new MemberShipData();
        memberShipData.memberShipType = MemberShipType.VillageRoyal;
        memberShipData.dayRewards.Add(new ItemArgs(44, 30));
        memberShipData.isPermanent = false;
        memberShipData.isRuby = true;
        memberShipData.rubyPrice = new ItemArgs(28, 6000);

        MemberShip memberShip = new MemberShip(memberShipData, periodicResetHandler);
        return memberShip;
    }

    public MemberShip CreateNoAds()
    {
        MemberShipData memberShipData = new MemberShipData();
        memberShipData.memberShipType = MemberShipType.NoAds;
        memberShipData.isPermanent = false;

        MemberShip memberShip = new MemberShip(memberShipData, periodicResetHandler);
        return memberShip;
    }

    public MemberShip CreateNoAdsPermanent()
    {
        MemberShipData memberShipData = new MemberShipData();
        memberShipData.memberShipType = MemberShipType.NoAdsPermanent;
        memberShipData.activateRewards.Add(new ItemArgs(5004, 1));
        memberShipData.isPermanent = true;

        MemberShip memberShip = new MemberShip(memberShipData, periodicResetHandler);
        return memberShip;
    }

    public MemberShip CreateGarden()
    {
        MemberShipData memberShipData = new MemberShipData();
        memberShipData.memberShipType = MemberShipType.Garden;
        memberShipData.isPermanent = true;

        MemberShip memberShip = new MemberShip(memberShipData, periodicResetHandler);
        return memberShip;
    }

    public MemberShip GetMemberShip(MemberShipType memberShipType)
    {
        if (memberShips.ContainsKey(memberShipType))
        {
            return memberShips[memberShipType];
        }
        return null;
    }

    public bool IsActiveMemberShip(MemberShipType memberShipType)
    {
        if (memberShips.ContainsKey(memberShipType))
        {
            return memberShips[memberShipType].IsActive();
        }
        return false;
    }

    public bool IsCanAllClaimDailyReward()
    {
        foreach (var memberShip in memberShips.Values)
        {
            if(!memberShip.IsActive())
            {
                continue;
            }
            if (!memberShip.IsClaimedDailyReward())
            {
                return true;
            }
        }
        return false;
    }
    
    public List<ItemArgs> GetViewClaimAllDailyRewards()
    {
        List<ItemArgs> allRewards = new List<ItemArgs>();
        foreach (var memberShip in memberShips.Values)
        {
            if(!memberShip.IsActive())
            {
                continue;
            }

            if (!memberShip.IsClaimedDailyReward())
            {
                allRewards.AddRange(memberShip.MemberShipData.dayRewards);
            }
        }
        return allRewards;
    }

    public List<ItemArgs> ClaimAllDailyRewards()
    {
        List<ItemArgs> allRewards = new List<ItemArgs>();
        foreach (var memberShip in memberShips.Values)
        {
            if(!memberShip.IsActive())
            {
                continue;
            }
            if (!memberShip.IsClaimedDailyReward())
            {
                allRewards.AddRange(memberShip.ClaimDailyReward());
            }
        }
        return allRewards;
    }
}
