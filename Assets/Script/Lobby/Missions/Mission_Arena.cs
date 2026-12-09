
using UniRx;
using UnityEngine;
using Zenject;

[Mission(MissionType.Arena_reach_tier)]
public class Mission_ArenaReachTier : Mission
{
    private PvpRankSystem pvpRankSystem;
    public Mission_ArenaReachTier(DiContainer di, MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        pvpRankSystem = di.Resolve<PvpRankSystem>();
        pvpRankSystem.OnRankDataSave.Subscribe(_ => 
        {
            SetProgress();
        }).AddTo(base._disposables);
        SetProgress();
    }

    public void SetProgress()
    {
        PvpTierData tierData = pvpRankSystem.GetMyTierData();
        SetProgress((int)pvpRankSystem.GetMyTierData().id);
    }

    public override string GetDescription()
    {
        PvpTierDatabase pvpTierDatabase = DatabaseCenter.Get<PvpTierDatabase>();
        int tierId = (int)_missionData.objective;
        PvpTierData tierData = pvpTierDatabase.pvpTierDataDic[tierId];
        return "아레나 티어 " + tierData.name + "달성";
    }

    public override string GetMissionPage()
    {
        return "Lobby_Arena";
    }
}

[Mission(MissionType.Hero_summon​)]
public class Mission_HeroSummon : Mission
{
    public Mission_HeroSummon(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
    }

    public override void Start()
    {
        
    }


    public override string GetMissionPage()
    {
        return "Lobby_Shop";
    }
}


[Mission(MissionType.Arena_win_count)]
public class Mission_ArenaWinCount : Mission
{
    public Mission_ArenaWinCount(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Arena_win_count)
            .Subscribe((mission) => 
            {
                if (mission.count > 0)
                {
                    AddProgress(mission.count);
                }
            }).AddTo(base._disposables);
    }

    public override void Start()
    {
    }

    public override string GetMissionPage()
    {
        return "Lobby_DailyDungeon";
    }

    public override string GetDescription()
    {
        return "아레나 " + _missionData.objective + "회 승리";
    }
}

[Mission(MissionType.Arena_play_count)]
public class Mission_ArenaPlayCount : Mission
{
    public Mission_ArenaPlayCount(MissionData missionData, SaveData saveData = null) : base(missionData, saveData)
    {
        EventBroadcaster.GetSubject<FlowDot.Events.MissionEvent>()
            .Where(x => x.missionType == MissionType.Arena_play_count)
            .Subscribe((mission) => 
            {
                if (mission.count > 0)
                {
                    AddProgress(mission.count);
                }
            }).AddTo(base._disposables);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        int arenaTicket = (int)itemsDB.GetItem(31).value;
        if(arenaTicket == 0)
        {
            SetProgress(this._missionData.objective);
        }
    }

    public override void Start()
    {
    }

    public override string GetMissionPage()
    {
        return "Lobby_DailyDungeon";
    }

    public override string GetDescription()
    {
        return "아레나 " + _missionData.objective + "회 플레이";
    }
}