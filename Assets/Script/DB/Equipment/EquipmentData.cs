using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using OutGameValueType = OutGameValueDatabase.OutGameValueType;
using CodeStage.AntiCheat.ObscuredTypes;


[System.Serializable]
public class EquipmentOptionInfo
{
    public int id;
    public int optionGrade;

    public EquipmentOptionInfo()
    {
    }

    public EquipmentOptionInfo(int id, int optionGrade)
    {
        this.id = id;
        this.optionGrade = optionGrade;
    }
}

[System.Serializable]
public struct EquipmentGradeOptionInfo
{
    public OutGameValueType equipmentGradeOption;
    public float value;
}

[System.Serializable]
public class EquipmentPresetData
{
    public int equipmentingNemo;
    public int equipmentIndex;
}

[System.Serializable]
public class EquipmentData
{
    public ObscuredInt equipmentId;
    public EquipmentOptionInfo[] optionInfos;
    public ObscuredInt level;
    public int equipmentingNemo;
    public int equipmentIndex;
    public int smeltingLevel;
    public int primaryKey = 0;

    public static int MAX_LEVEL = 156;
    public static int MAX_SMELTING_LEVEL = 9;

    [System.NonSerialized] public Subject<int> OnChangeOption = new Subject<int>();
    [System.NonSerialized] public Subject<int> OnChangeLevel = new Subject<int>();
    [System.NonSerialized] public Subject<int> OnChangeGrade = new Subject<int>();
    [System.NonSerialized] public Subject<int> OnChangeSmelting = new Subject<int>();

    // public Dictionary<string, EquipmentPresetData> presetData = new Dictionary<string, EquipmentPresetData>();

    public EquipmentData()
    {

    }
    public EquipmentData(int equipmentId, int grade)
    {
        this.equipmentId = equipmentId;
        level = 1;
    }

    public void Equip(int nemoId, int index)
    {
        equipmentingNemo = nemoId;
        equipmentIndex = index;

        // presetData = presetData ?? new Dictionary<string, EquipmentPresetData>();

        // if(preset == null)
        // {
        //     preset = "Stage_1";
        // }

        // if (!presetData.ContainsKey(preset))
        // {
        //     presetData.Add(preset, new EquipmentPresetData { equipmentingNemo = nemoId, equipmentIndex = index });
        // }
        // else
        // {
        //     presetData[preset] = new EquipmentPresetData { equipmentingNemo = nemoId, equipmentIndex = index };
        // }
    }

    public void OnLevelUp()
    {
        if(level >= MAX_LEVEL)
        {
            return;
        }

        level++;

        OnChangeLevel.OnNext(level);
    }

    public bool IsSmeltingMaxLevel()
    {
        return smeltingLevel >= MAX_SMELTING_LEVEL;
    }
    public void OnSmeltingLevelUp()
    {
        if(smeltingLevel >= MAX_SMELTING_LEVEL)
        {
            return;
        }

        smeltingLevel++;
        OnChangeSmelting.OnNext(smeltingLevel);
    }

    public void OnResetSmeltingLevel()
    {
        smeltingLevel = 0;
        OnChangeSmelting.OnNext(smeltingLevel);
    }

    public void AddLevel(int addLevel, bool isNotify = true)
    {
        level += addLevel;
        if(level > MAX_LEVEL)
        {
            level = MAX_LEVEL;
        }
        if(isNotify)
        {
            OnChangeLevel.OnNext(level);
        }
    }

    public void ResetLevel(bool isNotify = true)
    {
        level = 1;
        if(isNotify)
        {
            OnChangeLevel.OnNext(level);
        }
    }

    public void OnGradeUp()
    {
        equipmentId++;
        OnChangeOption.OnNext(0);
        OnChangeGrade.OnNext(equipmentId);
    }

    public void SetOption(EquipmentOptionInfo[] optionInfos)
    {
        this.optionInfos = optionInfos;
        OnChangeOption.OnNext(0);
    }
}
