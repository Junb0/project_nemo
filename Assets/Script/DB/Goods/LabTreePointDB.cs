using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class LabTreePointData : GoodsDataBase
{

}
public class LabTreePointDB : GoodsDBBase<LabTreePointData>
{
    public LabTreePointDB()
    {
        data = new LabTreePointData();
        data.value = LoadData("labtp");
    
        data.OnChanged.Subscribe((value) =>
        {
            // SaveData("labtp");
        });
    }
}
