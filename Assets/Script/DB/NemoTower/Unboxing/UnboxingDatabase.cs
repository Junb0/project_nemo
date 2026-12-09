using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
using UniRx;

[DatabaseDependency(typeof(OutGameValueDatabase))]
public class UnboxingDatabase : Database, IDatabaseLoad
{
    public class UnboxingData
    {
        public DateTime lastPowerTime;
        public int power;
    }

    public class BoxData
    {
        public int id;
        public int hp;
    }

    private UnboxingData unboxingData;
    private BoxData[] boxes;
    
    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }

    // C# cutureInfo eu-ES
    public Subject<int> OnChangePower = new Subject<int>();
    private TimeSpan leftTime;
    public TimeSpan LeftTime
    {
        get{ return leftTime; }
    }

    public UnboxingDatabase()
    {
        unboxingData = SaveDataManager.Instance.Get<UnboxingData>("Unboxing");
        ReLoadUnboxingData();
    }

    public int GetPower()
    {
        return unboxingData.power;
    }

    public void UsePower()
    {
        unboxingData.power -= 1;
        OnChangePower.OnNext(unboxingData.power);
    }

    public TimeSpan PowerReLeftTime()
    {
        return leftTime;
    }

    public void ReLoadUnboxingData()
    {
        Debug.Log("T: " + unboxingData.lastPowerTime);
        if(unboxingData.lastPowerTime == System.DateTime.MinValue)
        {
            unboxingData.lastPowerTime = BackEndManager.Instance.GetCurrentServerTime() - TimeSpan.FromSeconds(180 * 100);
        }
        DateTime now = BackEndManager.Instance.GetCurrentServerTime();
        TimeSpan distance = now - unboxingData.lastPowerTime;
        float second = 180f - (PowerReSpeedPer() * 180f);
        int addPower = (int)(distance.TotalSeconds / second);
        int leftSecond = (int)(distance.TotalSeconds % second);
        leftTime = TimeSpan.FromSeconds(second) - TimeSpan.FromSeconds(leftSecond);

        if (addPower > 0)
        {
            unboxingData.power += addPower;
            unboxingData.lastPowerTime = now - TimeSpan.FromSeconds(leftSecond);

            int maxPower = GetMaxPower();
            if(unboxingData.power > maxPower)
            {
                unboxingData.power = maxPower;
            }

            OnChangePower.OnNext(unboxingData.power);
        }
    }
    public float PowerReSpeedPer()
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        OutGameValueDatabase.OutGameValueData data = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.UnboxingPowerTime);

        return data.value1 / 100f;
    }

    public int GetMaxPower()
    {
        OutGameValueDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
        OutGameValueDatabase.OutGameValueData data = outGameValueDatabase.GetValue(OutGameValueDatabase.OutGameValueType.UnboxingPowerMax);

        return (int)data.value1 + 100;
    }
    
    public void CheckFrame()
    {
        ReLoadUnboxingData();
    }

    public void Shoot()
    {
        if (unboxingData.power > 0)
        {
            unboxingData.power--;
        }
    }

    public void SetMap(BoxData[] boxes)
    {
        this.boxes = boxes;
        SaveMap();
    }

    public BoxData[] GetMap()
    {
        return boxes;
    }


    public void SaveMap()
    {
        PlayerPrefs.SetString("UnboxingMap", ToMapSaveString());
    }

    public void LoadMap()
    {
        LoadMapToSaveString(PlayerPrefs.GetString("UnboxingMap"));
    }

    public string ToMapSaveString()
    {
        string result = "";
        foreach (var box in boxes)
        {
            if(box != null) 
                result += box.id + "," + box.hp + ";";
        }
        return result;
    }

    public void LoadMapToSaveString(string saveString)
    {
        string[] boxStrings = saveString.Split(';');
        boxes = new BoxData[boxStrings.Length];
        int index = 0;
        foreach (var boxString in boxStrings)
        {
            string[] boxData = boxString.Split(',');
            if (boxData.Length == 2)
            {
                BoxData box = new BoxData();
                box.id = int.Parse(boxData[0]);
                box.hp = int.Parse(boxData[1]);
                boxes[index] = box;
            }

            index++;
        }
    }
}
