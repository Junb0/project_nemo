using UnityEngine;
using System.Collections.Generic;
using BigNumber;
using BackEnd;

[DatabaseDependency(typeof(UserEquipmentDB))]
public class EquipmentSmeltingInfoDatabse : Database
{
    [System.Serializable]
    public class SmeltingInfoData
    {
        //smelting_level,upgrade_cost,effect
        [CSVColumn] public int smelting_level;
        [CSVColumn] public int upgrade_cost;
        [CSVColumn] public float effect;
    }

    public static int SMELTING_STONE_ID = 36;
    public static int SMELTING_STONE_REWARD_COUNT = 30;

    private Dictionary<int, SmeltingInfoData> smeltingInfoDic = new Dictionary<int, SmeltingInfoData>();

    public EquipmentSmeltingInfoDatabse()
    {
        List<SmeltingInfoData> smeltingInfoList = TableManager.Get<SmeltingInfoData>("Table/equipment_smelting_info");
        foreach(SmeltingInfoData smeltingInfo in smeltingInfoList)
        {
            smeltingInfoDic.Add(smeltingInfo.smelting_level, smeltingInfo);
        }
    }

    public ItemArgs GetSmeltingCost(int smeltingLevel)
    {
        if(smeltingInfoDic.ContainsKey(smeltingLevel) == false)
        {
            return null;
        }

        SmeltingInfoData smeltingInfo = smeltingInfoDic[smeltingLevel];
        ItemArgs costItem = new ItemArgs(SMELTING_STONE_ID, smeltingInfo.upgrade_cost);
        return costItem;
    }

    public bool IsEnoughSmeltingStone(EquipmentData equipmentData)
    {
        ItemArgs costItem = GetSmeltingCost(equipmentData.smeltingLevel);
        if(costItem == null)
        {
            return false;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemsData itemData = itemsDB.GetItem(costItem.id);
        if(itemData.value < costItem.value)
        {
            return false;
        }

        return true;
    }
    
    public bool IsCanSmelting(EquipmentData equipmentData)
    {
        if(equipmentData.smeltingLevel >= EquipmentData.MAX_SMELTING_LEVEL)
        {
            return false;
        }

        if(IsEnoughSmeltingStone(equipmentData) == false)
        {
            return false;
        }

        return true;
    }

    public void SmeltingLevelUpEquip(EquipmentData equipmentData)
    {
        if(IsCanSmelting(equipmentData) == false)
        {
            return;
        }

        ItemArgs costItem = GetSmeltingCost(equipmentData.smeltingLevel);
        if(costItem == null)
        {
            return;
        }

        if(equipmentData.IsSmeltingMaxLevel())
        {
            return;
        }
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(costItem.id, -costItem.value);

        equipmentData.OnSmeltingLevelUp();

        Param param = new Param();
        param.Add("smeltingLevel", equipmentData.smeltingLevel);
        Backend.GameLog.InsertLogV2("equipment_smelting", param);
    }

    public float GetSmeltingEffect(int smeltingLevel)
    {
        if(smeltingInfoDic.ContainsKey(smeltingLevel) == false)
        {
            return 0f;
        }

        SmeltingInfoData smeltingInfo = smeltingInfoDic[smeltingLevel];
        float effectValue = smeltingInfo.effect;
        return effectValue;
    }

    public List<ItemArgs> GrindEquipment(EquipmentData equipmentData)
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        if(userEquipmentDB.EquipmentDatas.Contains(equipmentData) == false)
        {
            return new List<ItemArgs>();
        }

        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentInfoDatabase.EquipmentInfoData equipmentInfo = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);


        if(equipmentInfo.grade != 5)
        {
            return new List<ItemArgs>();
        }

        List<ItemArgs> rewards = new List<ItemArgs>();

        Param param = new Param();
        param.Add("equipmentId", equipmentData.equipmentId.ToString());
        param.Add("smeltingLevel", equipmentData.smeltingLevel);
        param.Add("level", equipmentData.level.ToString());
        param.Add("primaryKey", equipmentData.primaryKey);

        ItemArgs rewardSmeltingStone = GetGrindReturnSmeltingStone(equipmentData);
        rewards.Add(rewardSmeltingStone);

        rewards.AddRange(userEquipmentDB.ResetLevel(equipmentData));

        userEquipmentDB.RemoveEquipment(equipmentData);

        for(int i = 0; i < rewards.Count; i++)
        {
            ItemArgs reward = rewards[i];
            param.Add($"reward_{i}_id", reward.id);
            param.Add($"reward_{i}_value", reward.value);
        }

        Backend.GameLog.InsertLogV2("equipment_try_grind", param);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(rewardSmeltingStone.id, rewardSmeltingStone.value);

        Backend.GameLog.InsertLogV2("equipment_grind", param);

        return rewards;
    }

    public bool IsCanGrind(EquipmentData equipmentData)
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentInfoDatabase.EquipmentInfoData equipmentInfo = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);

        if(equipmentInfo.grade != 5)
        {
            return false;
        }

        return true;
    }

    public ItemArgs GetGrindSmeltingLevelReward(int smeltingLevel)
    {
        int returnCount = 0;

        for(int level = smeltingLevel - 1; level >= 0; level--)
        {
            ItemArgs costItem = GetSmeltingCost(level);
            if(costItem != null)
            {
                int smeltingStoneCount = (int)costItem.value;
                returnCount += smeltingStoneCount;
            }
        }

        ItemArgs returnItem = new ItemArgs(SMELTING_STONE_ID, returnCount);
        return returnItem;
    }

    public ItemArgs GetGrindReturnSmeltingStone(EquipmentData equipmentData)
    {
        int returnCount = 0;
        int defaultReturnCount = SMELTING_STONE_REWARD_COUNT;

        int nowSmeltingLevel = equipmentData.smeltingLevel;
        returnCount += (int)GetGrindSmeltingLevelReward(nowSmeltingLevel).value;

        returnCount += defaultReturnCount;

        ItemArgs returnItem = new ItemArgs(SMELTING_STONE_ID, returnCount);
        return returnItem;
    }

    public bool IsMaxSmeltingLevel(int smeltingLevel)
    {
        return smeltingLevel >= EquipmentData.MAX_SMELTING_LEVEL;
    }

    public ItemArgs GetSmeltingResetRewards(EquipmentData equipmentData)
    {
        ItemArgs rewardItem = GetGrindSmeltingLevelReward(equipmentData.smeltingLevel);

        return rewardItem;
    }

    public ItemArgs SmeltingReset(EquipmentData equipmentData)
    {
        if(IsCanSmeltingReset(equipmentData) == false)
        {
            return new ItemArgs(0, 0);
        }
        ItemArgs cost = GetSmeltingResetCost();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemArgs rewards = GetSmeltingResetRewards(equipmentData);
        itemsDB.AddItem(cost.id, -cost.value);
        equipmentData.OnResetSmeltingLevel();
        itemsDB.AddItem(rewards.id, rewards.value);

        return rewards;
    }

    public ItemArgs GetSmeltingResetCost()
    {
        ItemArgs costItem = new ItemArgs(12, 2000);
        return costItem;
    }

    public bool IsCanSmeltingReset(EquipmentData equipmentData)
    {
        if(equipmentData.smeltingLevel <= 0)
        {
            return false;
        }

        ItemArgs cost = GetSmeltingResetCost();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemsData itemData = itemsDB.GetItem(cost.id);
        if(itemData.value < cost.value)
        {
            return false;
        }

        return true;
    }
}
