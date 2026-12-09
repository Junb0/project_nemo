using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemParser
{
    public ItemArgs ParseItem(ItemArgs itemArgs)
    {
        if(itemArgs.id == 64)
        {
            // Parse legendary equipment
            return ParseEquipment(3, (int)itemArgs.value);
        }
        else if(itemArgs.id == 65)
        {
            // Parse relic equipment
            return ParseEquipment(4, (int)itemArgs.value);
        }

        return itemArgs;
    }

    public ItemArgs ParseEquipment(int grade, int level)
    {
        EquipmentInfoDatabase equipmentDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentInfoDatabase.EquipmentInfoData[] equipmentInfoDatas = equipmentDatabase.GetEquipmentInfoDataToGrade(grade);

        if (equipmentInfoDatas.Length > 0)
        {
            // Return the first equipment info data as an example
            return new ItemArgs(equipmentInfoDatas[Random.Range(0, equipmentInfoDatas.Length)].id, level);
        }
        else
        {
            Debug.LogError("No equipment data found for grade: " + grade);
            return null;
        }
    }
}
