using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using LitJson;
using BackEnd;

public enum GoodsType
{
    Dia,
    Gold,
    PlayerExp,
    NemoExp,
    Ruby,
    Box,
    TrainingTicket,
}
public class GoodsDataBase
{
    public int value;
    public Subject<int> OnChanged = new Subject<int>();

    public void Add(int value)
    {
        this.value += value;
        OnChanged.OnNext(this.value);
    }
}
public abstract class GoodsDBBase<T> : WritableDatabase where T : GoodsDataBase
{
    protected T data;
    public T Data
    {
        get
        {
            return data;
        }
    }

    public override void Load()
    {
        
    }   

    public override void Save()
    {
        
    }

    public int LoadData(string dataKey)
    {
        return 0;
        // JsonData jsonData = BackEndManager.Instance.GetAuthenticatedRow("Goods");
        // if (jsonData == null)
        // {
        //     return 0;
        // }

        // if (jsonData.Keys.Contains(dataKey))
        // {
        //     return int.Parse(jsonData[dataKey]["N"].ToString());
        // }
        // else
        // {
        //     return 0;
        // }
    }
}
