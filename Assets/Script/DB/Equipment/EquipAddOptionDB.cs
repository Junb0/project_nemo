using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using BackEnd;
using System.Linq;

[DatabaseDependency(typeof(UserEquipmentDB), typeof(EquipmentInfoDatabase), typeof(EquipAddOptionInfoDatabase))]
public class EquipAddOptionDB : Database
{
    public ItemArgs GetCostArgs(int lockCount)
    {
        switch(lockCount)
        {
            case 0:
                return new ItemArgs(34, 10);
            case 1:
                return new ItemArgs(34, 30);
            case 2:
                return new ItemArgs(34, 70);
        }
        return new ItemArgs(34, 30);
    }

    public void Restore(EquipmentData equipmentData, bool[] isLock)
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        int grade = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId).grade;

        if(grade < 5)
        {
            return;
        }

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger nowCurrency = itemsDB.GetItem(34).value;

        int lockCount = isLock.Select(b => b ? 1 : 0).Sum();
        ItemArgs cost = GetCostArgs(lockCount);

        if(nowCurrency < cost.value)
        {
            return;
        }

        itemsDB.AddItem(34, -cost.value);

        List<EquipmentOptionInfo> beforeOptions = new List<EquipmentOptionInfo>();
        if(equipmentData.optionInfos != null)
        {
            EquipmentOptionInfo[] options = equipmentData.optionInfos;
            for(int i = 0; i < options.Length; ++i)
            {
                beforeOptions.Add(new EquipmentOptionInfo(options[i].id, options[i].optionGrade));
            }
        }

        EquipAddOptionInfoDatabase equipAddOptionInfoDatabase = DatabaseCenter.Get<EquipAddOptionInfoDatabase>();

        EquipmentOptionInfo[] equipmentOptionInfos = new EquipmentOptionInfo[3];
        for (int i = 0; i < 3; i++)
        {
            if (isLock[i] == false)
            {
                EquipmentOptionInfo randomOption = equipAddOptionInfoDatabase.GetRandomAddOption();
                equipmentOptionInfos[i] = randomOption;
                // equipmentData.optionInfos[i] = randomOption;
            }
            else
            {
                equipmentOptionInfos[i] = equipmentData.optionInfos[i];
            }
        }

        equipmentData.SetOption(equipmentOptionInfos);

        SaveDataManager.Instance.SaveImmediately();
        Log(beforeOptions.ToArray(), equipmentData.optionInfos, cost.value);
    }

    public void Log(EquipmentOptionInfo[] before, EquipmentOptionInfo[] after, BigInteger usecost)
    {
        Param param = new Param();
        if(before != null)
        {
            for(int i = 0; i < before.Length; ++i)
            {
                param.Add("before_option_id" + i, before[i].id);
                param.Add("before_option_grade" + i, before[i].optionGrade);
            }
        }

        if(after != null)
        {
            for (int i = 0; i < after.Length; ++i)
            {
                param.Add("after_option_id" + i, after[i].id);
                param.Add("after_option_grade" + i, after[i].optionGrade);
            }
        }

        param.Add("use_cost", usecost);

        Backend.GameLog.InsertLogV2("equip_roll", param);
    }
}
