using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using Zenject;
using BackEnd;

public class EquipmentGachaData
{
    [CSVColumn] public int id;
    [CSVColumn] public float grade_1;
    [CSVColumn] public float grade_2;
    [CSVColumn] public float grade_3;
    [CSVColumn] public float grade_4;
    [CSVColumn] public float grade_5;

    public int DoRandomGrade()
    {
        float maxRatio = grade_1 + grade_2 + grade_3 + grade_4 + grade_5;
        float randomValue = Random.Range(0, maxRatio);
        if (randomValue < grade_1)
        {
            return 0;
        }
        else if (randomValue < grade_1 + grade_2)
        {
            return 1;
        }
        else if (randomValue < grade_1 + grade_2 + grade_3)
        {
            return 2;
        }
        else if (randomValue < grade_1 + grade_2 + grade_3 + grade_4)
        {
            return 3;
        }
        else
        {
            return 4;
        }
    }

    public int[] RandomGacha(int count)
    {
        int[] result = new int[count];

        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();

        for (int i = 0; i < count; ++i)
        {
            var equips = equipmentInfoDatabase.GetEquipmentInfoDataToGrade(DoRandomGrade());
            int randomIndex = Random.Range(0, equips.Length);
            result[i] = equips[randomIndex].id;
        }

        return result;
    }
}


public class EquipmentGachaSystem
{
    private Dictionary<int, EquipmentGachaData> equipmentGachaDataDic = new Dictionary<int, EquipmentGachaData>();

    public EquipmentGachaSystem()
    {
        EquipmentGachaData[] equipment = TableManager.Get<EquipmentGachaData>("Table/equipment_gacha").ToArray();

        for (int i = 0; i < equipment.Length; ++i)
        {
            EquipmentGachaData data = equipment[i];
            if (data.id > 0)
            {
                equipmentGachaDataDic.Add(data.id, data);
            }
        }
    }

    public EquipmentGachaData GetEquipmentGachaData(int id)
    {
        if (equipmentGachaDataDic.ContainsKey(id))
        {
            return equipmentGachaDataDic[id];
        }
        else
        {
            Debug.LogError($"EquipmentGachaData with id {id} not found.");
            return null;
        }
    }

    public int[] DoGacha(EquipmentGachaData equipmentGachaData, int gachaCount)
    {
        int[] result = equipmentGachaData.RandomGacha(gachaCount);

        ItemsDB userItemsDB = DatabaseCenter.Get<ItemsDB>();
        for (int i = 0; i < result.Length; ++i)
        {
            userItemsDB.AddItem(result[i], 1);
        }

        return result;
    }
}


public class EquipmentGachaButton : GachaButton
{
    [Inject] private EquipmentGachaSystem equipmentGachaSystem;
    public override void DoGacha(int gachaCount)
    {
        int[] gachaResult;
         
        if(constResult == null)
        {
            gachaResult = equipmentGachaSystem.DoGacha(equipmentGachaSystem.GetEquipmentGachaData(gahcaId), gachaCount);
        }
        else
        {
            gachaResult = constResult;
            ItemsDB userItemsDB = DatabaseCenter.Get<ItemsDB>();
            List<ItemArgs> items = new List<ItemArgs>();
            for (int i = 0; i < gachaResult.Length; ++i)
            {
                items.Add(new ItemArgs(gachaResult[i], 1));
            }
            userItemsDB.AddItem(items);
        }

        List<ShopDrawMenu.CapsuleData> capsuleDatas = new List<ShopDrawMenu.CapsuleData>();

        for (int i = 0; i < gachaResult.Length; ++i)
        {
            capsuleDatas.Add(new ShopDrawMenu.CapsuleData(false, gachaResult[i], 0, ShopDrawMenu.CapsuleData.CapculeType.Equipment));
        }
        EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Equipment_gacha, gachaCount));
        
        if(isWaitingSave)
        {
            BackEndSaveWaiter.Instance.WaitCall(() =>
            {
                shopDrawMenu = popupAgent.PushPopup("Popup/ShopDraw", false, false).GetComponent<ShopDrawMenu>();
                shopDrawMenu.Initialize(gachaResult, capsuleDatas.ToArray());
            });
        }
        else
        {
            shopDrawMenu = popupAgent.PushPopup("Popup/ShopDraw", false, false).GetComponent<ShopDrawMenu>();
            shopDrawMenu.Initialize(gachaResult, capsuleDatas.ToArray());
        }

        SaveDataManager.Instance.SaveImmediately();
        Observable.Timer(System.TimeSpan.FromSeconds(0.5f)).Subscribe(_ =>
        {
            SaveDataManager.Instance.SaveImmediately();
        });

        LogEquipment(gachaResult);
    }

    public void LogEquipment(int[] gachaResult)
    {
        Param param = new Param();
        for (int i = 0; i < gachaResult.Length; ++i)
        {
            param.Add("item" + i, gachaResult[i]);
        }
        Backend.GameLog.InsertLogV2("EquipGacha", param);
    }
}
