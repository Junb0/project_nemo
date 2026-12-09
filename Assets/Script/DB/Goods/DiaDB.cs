using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class DiaData : GoodsDataBase
{

}
public class DiaDB : GoodsDBBase<DiaData>
{
    public DiaDB()
    {
        data = new DiaData();
        data.value = LoadData("dia");
    
        data.OnChanged.Subscribe((value) =>
        {
            // SaveData("dia");
        });
    }
}
