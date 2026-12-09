using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using Zenject;
using BackEnd;
using LitJson;
using UniRx;
public class SummerEventSystem : ISMEvent
{
    public int ID { get; private set; }

    private int eventCurrencyId;
    private int eventCoinId;
    private int punchKingTicketId;

    // private SMEventQuestSystem smEventQuestSystem;
    // public SMEventQuestSystem QuestSystem => smEventQuestSystem;
    // private SMEventCoinShopSystem smEventCoinShopSystem;
    // public SMEventCoinShopSystem CoinShopSystem => smEventCoinShopSystem;
    // private SMEventRoulletSystem smEventRoulletSystem;
    // public SMEventRoulletSystem RoulletSystem => smEventRoulletSystem;
    private SMEventStageRankSystem smEventStageRankSystem;
    public SMEventStageRankSystem StageRankSystem => smEventStageRankSystem;
    private SMEventStageSystem smEventStageSystem;
    public SMEventStageSystem StageSystem => smEventStageSystem;


    private SMEventRankScoreRewardSystem smEventRankScoreRewardSystem;
    public SMEventRankScoreRewardSystem RankScoreRewardSystem => smEventRankScoreRewardSystem;

    public SummerEventSystem(int id, int eventCurrencyId, int eventCoinId, int punchKingTicketId)
    {
        ID = id;
        this.eventCurrencyId = eventCurrencyId;
        this.eventCoinId = eventCoinId;
        this.punchKingTicketId = punchKingTicketId;

        // smEventCoinShopSystem = new SMEventCoinShopSystem(id, eventCoinId);
        // smEventRoulletSystem = new SMEventRoulletSystem(id, eventCurrencyId);
        smEventStageSystem = new SMEventStageSystem(id);
        smEventRankScoreRewardSystem = new SMEventRankScoreRewardSystem(id, 6);

        var bro = Backend.Chart.GetChartContents("194357");

        if (!bro.IsSuccess())
        {
            Debug.LogError(bro.ToString());
            return;
        }
        JsonData json = bro.FlattenRows();
        string key = json[0]["key"].ToString();

        smEventStageRankSystem = new SMEventStageRankSystem("SummerEventStage", key, 6);

        smEventStageRankSystem.OnChangeScoreSaveData.Subscribe(_ =>
        {
            smEventRankScoreRewardSystem.SetScore((int)smEventStageRankSystem.GetMyScore());
        });
        smEventRankScoreRewardSystem.SetScore((int)smEventStageRankSystem.GetMyScore());
    }

    [Inject]
    public void Inject(MissionFactory missionFactory ,PeriodicResetHandler periodicResetHandler)
    {
        // smEventQuestSystem = new SMEventQuestSystem(ID, eventCurrencyId, missionFactory, periodicResetHandler);
        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "SMEventTicket" + ID, ResetTicket);
    }

    public void ResetTicket()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger punchKingTicketValue = itemsDB.GetItem(punchKingTicketId).value;

        if(punchKingTicketValue < 3)
        {
            itemsDB.AddItem(punchKingTicketId, 3 - punchKingTicketValue);
        }
    }


    public void Init(int id)
    {
        ID = id;
        // Additional initialization logic can be added here
    }
}
