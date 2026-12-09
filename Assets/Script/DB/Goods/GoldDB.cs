using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using LitJson;
using UniRx;

public class GoldData : GoodsDataBase
{

}
public class GoldDB : GoodsDBBase<GoldData>
{
    public GoldDB()
    {
        data = new GoldData();
        data.value = LoadData("gold");
        
        data.OnChanged.Subscribe((value) =>
        {
            // SaveData("gold");
        });
    }
}
