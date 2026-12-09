using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class TraningTicketData : GoodsDataBase
{

}
public class TraningTicketDB : GoodsDBBase<TraningTicketData>
{
    public TraningTicketDB()
    {
        data = new TraningTicketData();
        data.value = LoadData("ttk");
    
        data.OnChanged.Subscribe((value) =>
        {
            // SaveData("ttk");
        });
    }
}
