using System.Collections.Generic;
using System.Numerics;
using UniRx;
using UnityEngine;
using BackEnd;

public class PresetDatabase : Database
{
    [System.Serializable]
    public class SaveData
    {
        public List<PresetSlotData> presetSlotDatas = new List<PresetSlotData>();
    }

    [System.Serializable]
    public class PresetSlotData
    {
        public int[] nemoIds;
        public Dictionary<int, EquipPresetData[]> equipPresetDatas = new Dictionary<int, EquipPresetData[]>();
        public Subject<int> OnNemoIdChanged = new Subject<int>();
        public void SetNemoId(int index, int nemoId)
        {
            if(index < 0 || index >= nemoIds.Length)
                return;
            nemoIds[index] = nemoId;

            OnNemoIdChanged.OnNext(index);
        }
    }

    [System.Serializable]
    public class EquipPresetData
    {
        public int primaryKey;
        public int targetLevel = 1;

        public Subject<int> OnTargetLevelChanged = new Subject<int>();
        public Subject<int> OnPrimaryKeyChanged = new Subject<int>();

        public void SetPrimaryKey(int primaryKey)
        {
            this.primaryKey = primaryKey;
            targetLevel = 1;
            OnPrimaryKeyChanged.OnNext(primaryKey);
            OnTargetLevelChanged.OnNext(targetLevel);
        }

        public void SetTargetLevel(int level)
        {
            if(level < 1)
            {
                level = 1;
            }

            if(level >= 100)
            {
                level = 100;
            }
            
            targetLevel = level;
            OnTargetLevelChanged.OnNext(level);
        }
    }

    private SaveData saveData;
    public SaveData CurrentSaveData => saveData;

    public Subject<PresetSlotData> OnAddPresetSlotData = new Subject<PresetSlotData>();
    private EquipmentLevelController equipmentLevelController = new EquipmentLevelController();

    public Subject<Unit> ApplyDeckCompletedSubject = new Subject<Unit>();
    public Subject<Unit> OnTryMaxLevelOver = new Subject<Unit>();

    public struct EquipLevelAddAction
    {
        public PresetSlotData presetSlotData;
        public EquipPresetData targetData;
        public int addLevel;
    }

    public Stack<EquipLevelAddAction> equipLevelAddActions = new Stack<EquipLevelAddAction>();
    public Subject<Unit> OnUndoAddEquipLevel = new Subject<Unit>();

    public PresetDatabase()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("PresetDatabase");

        if(saveData.presetSlotDatas.Count == 0)
        {
            for(int i = 0; i < 3; i++)
            {
                PresetSlotData data = CreatePresetSlotData();
                AddPresetSlotData(data);
            }
        }
    }

    public PresetSlotData CreatePresetSlotData()
    {
        PresetSlotData data = new PresetSlotData();
        data.nemoIds = new int[5] { 0, 0, 0, 0, 0};

        for(int i = 0; i < 5; i++)
        {
            EquipPresetData[] equipDatas = new EquipPresetData[2];
            for(int j = 0; j < 2; j++)
            {
                equipDatas[j] = new EquipPresetData()
                {
                    primaryKey = 0,
                    targetLevel = 0
                };
            }
            data.equipPresetDatas.Add(i, equipDatas);
        }

        return data;
    }

    public void AddPresetSlotData(PresetSlotData data)
    {
        saveData.presetSlotDatas.Add(data);
        OnAddPresetSlotData.OnNext(data);
    }

    public Dictionary<int, ItemArgs> GetUseableEquipCurrency()
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        EquipmentData[] allEquipments = userEquipmentDB.EquipmentDatas.ToArray();

        Dictionary<int, ItemArgs> currencyDict = new Dictionary<int, ItemArgs>();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        foreach(var equipmentData in allEquipments)
        {
            List<ItemArgs> upgradeCurrencies = userEquipmentDB.GetLevelResetReward(equipmentData);
            foreach(var currency in upgradeCurrencies)
            {
                if(currencyDict.ContainsKey(currency.id))
                {
                    currencyDict[currency.id].value += currency.value;
                }
                else
                {
                    currencyDict.Add(currency.id, new ItemArgs(currency.id, currency.value));
                }
            }
        }

        if(currencyDict.ContainsKey(30))
        {
            BigInteger stoneCount = itemsDB.GetItem(30).value;
            currencyDict[30].value += stoneCount;
        }
        else
        {
            BigInteger stoneCount = itemsDB.GetItem(30).value;
            currencyDict.Add(30, new ItemArgs(30, stoneCount));
        }

        if(currencyDict.ContainsKey(11))
        {
            BigInteger coinCount = itemsDB.GetItem(11).value;
            currencyDict[11].value += coinCount;
        }
        else
        {
            BigInteger coinCount = itemsDB.GetItem(11).value;
            currencyDict.Add(11, new ItemArgs(11, coinCount));
        }

        return currencyDict;
    }

    public Dictionary<int, ItemArgs> GetUsedEquipCurrency(PresetSlotData slotData)
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();

        Dictionary<int, ItemArgs> currencyDict = new Dictionary<int, ItemArgs>();

        for(int i = 0; i < slotData.nemoIds.Length; i++)
        {
            PresetDatabase.EquipPresetData[] equipPresetDatas = slotData.equipPresetDatas[i];

            for(int j = 0; j < equipPresetDatas.Length; j++)
            {
                PresetDatabase.EquipPresetData equipPresetData = equipPresetDatas[j];
                if(equipPresetData != null)
                {
                    EquipmentData equipmentData = userEquipmentDB.GetEquipmentDataByPrimaryKey(equipPresetData.primaryKey);
                    if(equipmentData == null)
                    {
                        continue;
                    }
                    int grade = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId).grade;
                    Dictionary<int, ItemArgs> upgradeCurrencies = equipmentInfoDatabase.GetLevelUpCost(1, equipPresetData.targetLevel, grade);
                    foreach(var currency in upgradeCurrencies)
                    {
                        if(currencyDict.ContainsKey(currency.Key))
                        {
                            currencyDict[currency.Key].value += currency.Value.value;
                        }
                        else
                        {
                            currencyDict.Add(currency.Key, new ItemArgs(currency.Value.id, currency.Value.value));
                        }
                    }
                }
            }
        }

        return currencyDict;
    }

    public bool IsEnoughCurrency(Dictionary<int, ItemArgs> requiredCurrencies, Dictionary<int, ItemArgs> availableCurrencies)
    {
        foreach(var required in requiredCurrencies)
        {
            if(!availableCurrencies.ContainsKey(required.Key))
            {
                return false;
            }

            if(availableCurrencies[required.Key].value < required.Value.value)
            {
                return false;
            }
        }
        return true;
    }

    public void ApplyDeck(PresetSlotData slotData)
    {
        var beforeCurrency = GetUseableEquipCurrency();

        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();

        UserDeckDB.DeckType deckType = MenuDeckFormation.OPENED_DECK_TYPE;

        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();

        EquipmentData[] allEquipments = userEquipmentDB.EquipmentDatas.ToArray();
        foreach(var equipmentData in allEquipments)
        {
            userEquipmentDB.ResetLevel(equipmentData, false);
            userEquipmentDB.Unequip(equipmentData, false);
        }

        for(int i = 0; i < slotData.nemoIds.Length; i++)
        {
            int nemoId = slotData.nemoIds[i];
            PresetDatabase.EquipPresetData[] equipPresetDatas = slotData.equipPresetDatas[i];

            for(int j = 0; j < equipPresetDatas.Length; j++)
            {
                PresetDatabase.EquipPresetData equipPresetData = equipPresetDatas[j];
                if(equipPresetData != null)
                {
                    EquipmentData equipmentData = userEquipmentDB.GetEquipmentDataByPrimaryKey(equipPresetData.primaryKey);
                    if(equipmentData == null)
                    {
                        continue;
                    }
                    equipmentLevelController.SetEuqipmentData(equipmentData);
                    while(equipmentData != null && equipmentData.level < equipPresetData.targetLevel)
                    {
                        if(!equipmentLevelController.LevelUp(1, false))
                        {
                            break;
                        }
                    }

                    if(equipmentData != null)
                    {
                        // equipmentData.equipmentingNemo = nemoId;
                        userEquipmentDB.Equip(nemoId, equipmentData, j);
                    }
                }
            }
        }

        var afterCurrency = GetUseableEquipCurrency();

        ApplyDeckCompletedSubject.OnNext(Unit.Default);
        ApplyLog(beforeCurrency, afterCurrency);
    }

    public void ApplyLog(Dictionary<int, ItemArgs> beforeCurrency, Dictionary<int, ItemArgs> afterCurrency)
    {
        string beforeCurrencyStr = "";
        foreach(var currency in beforeCurrency)
        {
            beforeCurrencyStr += string.Format("Id:{0} Value:{1} ", currency.Key, currency.Value.value);
        }
        string afterCurrencyStr = "";
        foreach(var currency in afterCurrency)
        {
            afterCurrencyStr += string.Format("Id:{0} Value:{1} ", currency.Key, currency.Value.value);
        }

        Param param = new Param();
        param.Add("beforeCurrency", beforeCurrencyStr);
        param.Add("afterCurrency", afterCurrencyStr);
        Backend.GameLog.InsertLogV2("ApplyPresetDeck", param);

        Debug.Log("Before Currency:" + beforeCurrencyStr);
        Debug.Log("After Currency:" + afterCurrencyStr);

        int discount = 0;
        foreach(var before in beforeCurrency)
        {
            if(afterCurrency.ContainsKey(before.Key))
            {
                BigInteger diff = before.Value.value - afterCurrency[before.Key].value;
                if(diff > 0)
                {
                    discount += (int)diff;
                }
            }
            else
            {
                discount += (int)before.Value.value;
            }
        }

        if(discount != 0)
        {
            Debug.LogError("프리셋 변경 시 재화 변경 이상:" + discount);
            Backend.GameLog.InsertLogV2("PresetError", new Param()
            {
                { "discount", discount }
            });
        }
    }

    public void AddEquipLevel(PresetSlotData presetSlotData, EquipPresetData targetSlot, int addLevel)
    {
        if(targetSlot == null)
        {
            return;
        }

        if(targetSlot.primaryKey == 0)
        {
            return;
        }

        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentData equipmentData = DatabaseCenter.Get<UserEquipmentDB>().GetEquipmentDataByPrimaryKey(targetSlot.primaryKey);
        var info = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);
        if(targetSlot.targetLevel + addLevel > info.maxLevel)
        {
            // targetSlot.SetTargetLevel(info.maxLevel);
            OnTryMaxLevelOver.OnNext(Unit.Default);
            return;
        }

        EquipLevelAddAction action = new EquipLevelAddAction()
        {
            presetSlotData = presetSlotData,
            targetData = targetSlot,
            addLevel = addLevel
        };
        equipLevelAddActions.Push(action);
        targetSlot.SetTargetLevel(targetSlot.targetLevel + addLevel);

        if(IsEnoughCurrency(
            GetUsedEquipCurrency(presetSlotData),
            GetUseableEquipCurrency()))
        {
            return;
        }
        else
        {
            UndoAddEquipLevel();
            return;
        }
    }

    public void UndoAddEquipLevel()
    {
        if(equipLevelAddActions.Count > 0)
        {
            EquipLevelAddAction action = equipLevelAddActions.Pop();
            action.targetData.SetTargetLevel(action.targetData.targetLevel - action.addLevel);
            OnUndoAddEquipLevel.OnNext(Unit.Default);
        }
    }
}
