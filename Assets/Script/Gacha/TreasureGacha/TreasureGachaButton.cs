using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using System.Numerics;
using BackEnd;
using UniRx;
public class TreasureGachaButton : GachaButton
{
    public override void SetCostState()
    {
        TreasureDB treasureDB = DatabaseCenter.Get<TreasureDB>();
        int[] gachableTreasures = treasureDB.GetGachableTreasureIds();
        
        if(defaultCount > gachableTreasures.Length)
        {
            defaultCount = gachableTreasures.Length;
            defaultCostCount = 500 * defaultCount;
        }

        if(gachableTreasures.Length == 0)
        {
            gameObject.SetActive(false);
            return;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger overlayCost = itemsDB.GetItem(overlayCostId).value;
        if(isUseOverlayCostMin)
        {
            if(overlayCost >= overlayCostMin && overlayCost <= defaultCount)
            {
                SetOverlayCost();
                return;
            }
        }

        if(itemsDB.GetItem(overlayCostId).value >= defaultCount)
        {
            SetOverlayCost();
        }
        else
        {
            SetDefaultCost();
        }
    }

    public override void DoGacha(int gachaCount)
    {
        TreasureInfoDatabase treasureInfoDatabase = DatabaseCenter.Get<TreasureInfoDatabase>();
        TreasureDB treasureDB = DatabaseCenter.Get<TreasureDB>();
        List<int> gachaResult = new List<int>();

        int stageIndex = 0;
        if(constResult == null)
        {
        }
        else
        {
            gachaResult.AddRange(constResult);
            stageIndex += constResult.Length;

            for(int i = 0; i < constResult.Length; ++i)
            {
                treasureDB.AddTreasure(constResult[i], 1);
            }
        }

        for (int i = stageIndex; i < gachaCount; ++i)
        {
            int[] gachableTreasures = treasureDB.GetGachableTreasureIds();
            int randomIndex = Random.Range(0, gachableTreasures.Length);
            treasureDB.AddTreasure(gachableTreasures[randomIndex], 1);
            gachaResult.Add(gachableTreasures[randomIndex]);
        }

        if(isWaitingSave)
        {
            BackEndSaveWaiter.Instance.WaitCall(() =>
            {
                GameObject popup = popupAgent.PushPopup("Popup/TreasureGacha");
                TreasureGachaPopup gachaPopup = popup.GetComponent<TreasureGachaPopup>();
                gachaPopup.StartReady(gachaResult.ToArray());
            });
        }
        else
        {
            GameObject popup = popupAgent.PushPopup("Popup/TreasureGacha");
            TreasureGachaPopup gachaPopup = popup.GetComponent<TreasureGachaPopup>();
            gachaPopup.StartReady(gachaResult.ToArray());
        }

        SaveDataManager.Instance.SaveImmediately();
        Observable.Timer(System.TimeSpan.FromSeconds(0.5f)).Subscribe(_ =>
        {
            SaveDataManager.Instance.SaveImmediately();
        });
        
        LogTreasure(gachaResult.ToArray());
    }

    public void LogTreasure(int[] gachaResult)
    {
        Param param = new Param();
        for (int i = 0; i < gachaResult.Length; ++i)
        {
            param.Add("item" + i, gachaResult[i]);
        }
        Backend.GameLog.InsertLogV2("TreasureGacha", param);
    }
}
