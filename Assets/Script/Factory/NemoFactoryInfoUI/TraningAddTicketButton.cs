using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TraningAddTicketButton : UpgradeButtonBase
{
    [SerializeField] private NemoTrainingUI nemoTraningUI;
    private TraningTicketDB traningTicketDB;

    public void Start()
    {
        traningTicketDB = DatabaseCenter.Get<TraningTicketDB>();
    }

    public override void OnClick()
    {
        // if(traningTicketDB.Data.value <= nemoTraningUI.AddTicketCount)
        // {
        //     return;
        // }

    }
}
