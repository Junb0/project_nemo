using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LitJson;
using UniRx;

public class SeasonPassDB : WritableDatabase
{
    [System.Serializable]
    public class PassData
    {
        public int id;
        public int nowPoint;
        public int lastRewardedIndex = -1; // 마지막으로 획득한 reward의 index
        public int payLastRewaredIndex = -1; // 마지막으로 획득한 pay reward의 index
        public bool isPay = false;
    }

    [System.Serializable]
    public class SaveData
    {
        public Dictionary<int, PassData> passDataDic = new Dictionary<int, PassData>();
    }

    private SaveData saveData;

    public Subject<int> OnPayPassSubject = new Subject<int>();
    public Subject<int> OnAddPointSubject = new Subject<int>();

    public override void Load()
    {
    }

    public void BuyPass(int id)
    {
        saveData.passDataDic[id].isPay = true;

        OnPayPassSubject.OnNext(id);
    }

    public void AddPoint(int passID, int point)
    {
        saveData.passDataDic[passID].nowPoint += point;

        OnAddPointSubject.OnNext(passID);
    }

    public override void Save()
    {
        // throw new System.NotImplementedException();
    }
}
