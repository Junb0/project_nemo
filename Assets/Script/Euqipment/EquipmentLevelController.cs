using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Numerics;
using FlowDot.Events;

public class EquipmentLevelController
{
    private EquipmentData equipmentData;
    private EquipmentInfoDatabase.EquipmentInfoData equipmentInfoData;

    public void SetEuqipmentData(EquipmentData euqipmentData)
    {
        this.equipmentData = euqipmentData;
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        equipmentInfoData = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);
    }

    public bool LevelUp(int addLevel, bool isNotify = true)
    {
        if(IsCanLevelUp(addLevel) == false)
        {
            return false;
        }

        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        equipmentInfoData = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);
        EquipmentInfoDatabase.UpgradeCostData requireCount = GetCost(addLevel);
        
        if(equipmentInfoData.maxLevel <= equipmentData.level)
        {
            return false;
        }

        if(!IsCanLevelUp(requireCount))
        {
            return false;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(11, -requireCount.gold);
        itemsDB.AddItem(30, -requireCount.material);

        equipmentData.AddLevel(addLevel, isNotify);
    
        if(isNotify)
        {
            EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.ReinforceEquipment, addLevel));
        
            EventBroadcaster.Broadcast
                (new FlowDot.Events.MissionEvent(MissionType.Equipment_Level_up, addLevel));
        }
        return true;
    }
    public bool IsCanLevelUp(EquipmentInfoDatabase.UpgradeCostData costData)
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        equipmentInfoData = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);
        int nowLevel = equipmentData.level;
        if(nowLevel >= equipmentInfoData.maxLevel)
        {
            return false;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger goldCount = itemsDB.GetItem(11).value;
        BigInteger materialCount = itemsDB.GetItem(30).value;
        return goldCount >= costData.gold && materialCount >= costData.material;
    }

    public EquipmentInfoDatabase.UpgradeCostData GetCost(int addLevel)
    {
        int nextLevel = equipmentData.level + addLevel;

        BigInteger goldCount = 0;
        BigInteger materialCount = 0;

        for(int i = equipmentData.level; i < nextLevel; i++)
        {
            EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
            EquipmentInfoDatabase.UpgradeCostData requireCount = equipmentInfoDatabase.GetUpgradeCost(i, equipmentInfoData.grade);
            goldCount += requireCount.gold;
            materialCount += requireCount.material;
        }

        return new EquipmentInfoDatabase.UpgradeCostData(goldCount, materialCount);
    }

    public bool IsCanLevelUp(int addLevel)
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        equipmentInfoData = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);
        int nextLevel = equipmentData.level + addLevel;
        if(nextLevel > equipmentInfoData.maxLevel)
        {
            return false;
        }

        EquipmentInfoDatabase.UpgradeCostData requireCount = GetCost(addLevel);
        if(!IsCanLevelUp(requireCount))
        {
            return false;
        }

        return true;

    }
}
