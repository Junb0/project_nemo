using UnityEngine;
using System.Collections.Generic;

public class OneYearEventSystem
{
    public List<ItemArgs> attendanceRewardList = new List<ItemArgs>(){ new ItemArgs(115, 10), new ItemArgs(155, 5)};

    public int EventId { get; private set; }
    private PeriodicResetHandler periodicResetHandler;


    public OneYearEventSystem(int eventId, PeriodicResetHandler periodicResetHandler)
    {
        EventId = eventId;
        this.periodicResetHandler = periodicResetHandler;
    }

}
