using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using System.Numerics;
public class PVPTicketResetSystem : IInitializable
{
    public readonly static int PVP_TICKET_MAX = 5;
    public readonly static int PVP_RELOAD_MAX = 3;

    public static int GetMaxTicketCount()
    {
        return PVP_TICKET_MAX;
    }
    
    public static int GetMaxReloadTicketCount()
    {
        return PVP_RELOAD_MAX;
    }

    [Inject] private PeriodicResetHandler periodicResetHandler;

    public void Initialize()
    {
        periodicResetHandler.AddResetCallback(ResetPeriod.Daily, "PVPReset", ResetAll);
    }

    public void ResetAll()
    {
        ResetTicket();
        ResetReloadTicket();
    }

    public void ResetTicket()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger pvpTicketCount = itemsDB.GetItem(31).value;

        int left = GetMaxTicketCount() - (int)pvpTicketCount;
        if (left <= 0)
        {
            return; // 이미 최대치에 도달했음
        }

        itemsDB.AddItem(31, left);
    }

    public void ResetReloadTicket()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger pvpReloadCount = itemsDB.GetItem(33).value;

        int left = GetMaxReloadTicketCount() - (int)pvpReloadCount;
        if (left <= 0)
        {
            return; // 이미 최대치에 도달했음
        }

        itemsDB.AddItem(33, left);
    }
}
