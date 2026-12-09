using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using LitJson;
using BackEnd;
using System.Linq;
using BigNumber;
using System.Numerics;
using CodeStage.AntiCheat.ObscuredTypes;

[System.Serializable]
public class ItemsData
{
    public ObscuredBigInteger value;
}

public class ItemArgs
{
    public int id;
    public BigInteger value;

    public ItemArgs(int id, BigInteger value)
    {
        this.id = id;
        this.value = value;
    }

    public static ItemArgs operator +(ItemArgs a, ItemArgs b)
    {
        if(a.id != b.id)
        {
            Debug.LogError("ItemArgs Add Error : Different ID");
            return null;
        }
        return new ItemArgs(a.id, a.value + b.value);
    }

    public static ItemArgs operator -(ItemArgs a, ItemArgs b)
    {
        if(a.id != b.id)
        {
            Debug.LogError("ItemArgs Subtract Error : Different ID");
            return null;
        }
        return new ItemArgs(a.id, a.value - b.value);
    }
}

[DatabaseDependency(typeof(ItemInfoDatabase))]
public class ItemsDB : WritableDatabase, IDatabaseLoad
{
    [System.Serializable]
    public class SaveData
    {
        public Dictionary<int, ItemsData> dataDic = new Dictionary<int, ItemsData>();
    }

    private SaveData saveData;

    public ItemsDB()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("ItemsDB");
    }

    public ItemsData GetItem(int id)
    {
        if(saveData.dataDic.ContainsKey(id))
        {
        }
        else
        {
            ItemsData item = new ItemsData();
            item.value = 0;
            saveData.dataDic.Add(id, item);
        }
        return saveData.dataDic[id];
    }

    public Subject<Unit> OnTaskDone => new Subject<Unit>();
    private float progress = 0;
    public float Progress
    {
        get{ return progress; }
        set{ progress = value; }
    }
    public Subject<int> OnChangedItemValue = new Subject<int>();
    public Subject<int> OnChangedItemValueWithSave = new Subject<int>();

    public Subject<ItemArgs> OnUseItem = new Subject<ItemArgs>();

    private ItemParser itemParser = new ItemParser();

    public ItemArgs[] AddItem(int id, BigInteger value, bool isAutoSave = true, bool isMissionCall = true)
    {
        List<ItemArgs> resultList = new List<ItemArgs>();

        ItemArgs itemArgs = new ItemArgs(id, value);
        itemArgs = itemParser.ParseItem(itemArgs);

        id = itemArgs.id;
        value = itemArgs.value;
        resultList.Add(itemArgs);

        if(id >= 5000)
        {
            UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
            userEquipmentDB.AddEquipmentData(id, (int)value);
            EventBroadcaster.Broadcast
                (new FlowDot.Events.MissionEvent(MissionType.Get_equipment, (int)1, id));
            return resultList.ToArray();
        }

        if(NemoPieceItem.TryGetNemoId(id, out int pieceNemoId))
        {
            DatabaseCenter.Get<UserNemoDB>().AddPeice(pieceNemoId, (int)value);
            if(isAutoSave)
            {
                OnChangedItemValueWithSave.OnNext(id);
            }
            return resultList.ToArray();
        }

        if(id >= 1000 && id < 2000)
        {
            UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();

            for(int i = 0; i < value; ++i)
            {
                userNemoDB.GetNemo(id);
            }
        }

        // if((BigInteger)GetItem(id).value + value < 0)
        // {
        //     return resultList.ToArray();
        // }

        GetItem(id).value += (ObscuredBigInteger)value;
        
        if(isAutoSave)
        {
            OnChangedItemValueWithSave.OnNext(id);
        }
        OnChangedItemValue.OnNext(id);

        OnUseItem.OnNext(new ItemArgs(id, value));

        if(isMissionCall)
        {
            try
            {
                if(value > 0)
                {
                    EventBroadcaster.Broadcast
                        (new FlowDot.Events.MissionEvent(MissionType.Get_item, (int)value, id));
                }
                else if(value < 0)
                {
                    EventBroadcaster.Broadcast
                        (new FlowDot.Events.MissionEvent(MissionType.Use_item, (int)(-value), id));
                }
            }
            catch
            {
                
            }
        }
        return resultList.ToArray();
    }

    public ItemArgs[] AddItem(List<ItemArgs> itemArgs, bool isMissionCall = true)
    {
        List<ItemArgs> resultList = new List<ItemArgs>();
        for(int i = 0; i < itemArgs.Count; ++i)
        {
            if(itemArgs[i] == null)
            {
                continue;
            }
            resultList.AddRange(AddItem(itemArgs[i].id, itemArgs[i].value, true, isMissionCall));
        }
        return resultList.ToArray();
    }

    public void AddItem(Dictionary<int, int> items)
    {
        foreach(KeyValuePair<int, int> item in items)
        {
            if(item.Key >= 5000)
            {
                UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
                userEquipmentDB.AddEquipmentData(item.Key);
                continue;
            }
            GetItem(item.Key).value += item.Value;

            OnChangedItemValue.OnNext(item.Key);
            if(item.Value > 0)
            {
                EventBroadcaster.Broadcast
                    (new FlowDot.Events.MissionEvent(MissionType.Get_item, (int)item.Value, item.Key));
            }
            else if(item.Value < 0)
            {
                EventBroadcaster.Broadcast
                    (new FlowDot.Events.MissionEvent(MissionType.Use_item, (int)(-item.Value), item.Key));
            }
        }
    }

    public void SetItem(int id, BigInteger value)
    {
        GetItem(id).value = value;
        OnChangedItemValue.OnNext(id);
    }

    public bool AddItem(KeyValuePair<int, int>[] values)
    {
        bool isCanAdd = true;

        foreach(KeyValuePair<int, int> item in values)
        {
            if(GetItem(item.Key).value + item.Value < 0)
            {
                isCanAdd = false;
                break;
            }
        }

        if(!isCanAdd)
        {
            return false;
        }

        Param param = new Param();
        foreach(KeyValuePair<int, int> item in values)
        {
            GetItem(item.Key).value += item.Value;
            param.Add("id_"+item.Key.ToString(), GetItem(item.Key).value);
            // SaveData(item.Key.ToString());

            OnChangedItemValue.OnNext(item.Key);
        }
        return true;
    }

    public void AddItem(KeyValuePair<int, ItemsData>[] data)
    {
        Param param = new Param();
        foreach(KeyValuePair<int, ItemsData> item in data)
        {
            if(item.Key >= 5000)
            {
                UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
                userEquipmentDB.AddEquipmentData(item.Key);
                continue;
            }
            GetItem(item.Key).value += item.Value.value;
            param.Add("id_"+item.Key.ToString(), GetItem(item.Key).value);
            // SaveData(item.Key.ToString());

            OnChangedItemValue.OnNext(item.Key);
        }
    }
    
    public Dictionary<int, ItemsData> GetAllItems()
    {
        return saveData.dataDic;
    }

    public override void Load()
    {

    }   

    public override void Save()
    {
        
    }
}
