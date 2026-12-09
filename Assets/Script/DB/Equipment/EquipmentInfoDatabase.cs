using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using OutGameValueType = OutGameValueDatabase.OutGameValueType;

public class EquipmentInfoDatabase : Database
{
    public struct EquipmentInfoData
    {
        public int id;
        public string name;
        public string description;
        public int grade;
        public int maxLevel;
        public int nemoLevel;
        public int[] availableOptions;
        public string image;
        public float attFactor;
        public EquipmentGradeOptionInfo equipmentGradeOptionInfo;
    }
//default	level_range	value_per_level	value_type
    public class UpgradeCostData
    {
        public BigInteger gold;
        public BigInteger material;

        public UpgradeCostData()
        {
            gold = 0;
            material = 0;
        }

        public UpgradeCostData(BigInteger gold, BigInteger material)
        {
            this.gold = gold;
            this.material = material;
        }
    }

    public class GradeData
    {
        public int grade;
        public float ratio;
        public int equipmentAdditionalOpencost;
        public int equipmentAdditionalRerollcost;
    }

    private Dictionary<int, EquipmentInfoData> equipData = new Dictionary<int, EquipmentInfoData>();
    private Dictionary<(int level, int grade), float> equipStat = new Dictionary<(int level, int grade), float>();
    private Dictionary<(int level, int grade), UpgradeCostData> equipUpgradeCost = new Dictionary<(int level, int grade), UpgradeCostData>();

    private Dictionary<int, GradeData> gradeData = new Dictionary<int, GradeData>();
    public EquipmentInfoDatabase()
    {
        LoadEquipmentData();
        LoadEquipmentStat();
        LoadGradeData();
        Debug.Log("EquipmentInfoDatabase");
    }

    public EquipmentInfoData GetEquipmentInfo(int id)
    {
        if(equipData.ContainsKey(id) == false)
        {
            return new EquipmentInfoData();
        }
        return equipData[id];
    }

    public EquipmentInfoData[] GetEquipmentInfoDataToGrade(int grade)
    {
        List<EquipmentInfoData> result = new List<EquipmentInfoData>();
        foreach(var data in equipData)
        {
            if(data.Value.grade == grade)
            {
                result.Add(data.Value);
            }
        }
        return result.ToArray();
    }

    public float GetEquipmentStat(int level, int grade)
    {
        if(equipStat.ContainsKey((level, grade)) == false)
        {
            return 0f;
        }
        return equipStat[(level, grade)];
    }

    public float GetEquipmentAttack(int equipmentId, int level, int grade, int smeltingLevel)
    {
        EquipmentInfoData equipmentInfoData = GetEquipmentInfo(equipmentId);
        EquipmentSmeltingInfoDatabse smeltingInfoDatabase = DatabaseCenter.Get<EquipmentSmeltingInfoDatabse>();
        if(equipmentInfoData.id == 0)
        {
            return 0f;
        }

        float ratio = smeltingInfoDatabase.GetSmeltingEffect(smeltingLevel);
        return GetEquipmentStat(level, grade) * equipmentInfoData.attFactor * (1 + ratio);
    }

    public float GetEquipmentHP(int equipmentId, int level, int grade, int smeltingLevel)
    {
        EquipmentInfoData equipmentInfoData = GetEquipmentInfo(equipmentId);
        EquipmentSmeltingInfoDatabse smeltingInfoDatabase = DatabaseCenter.Get<EquipmentSmeltingInfoDatabse>();

        if(equipmentInfoData.id == 0)
        {
            return 0f;
        }
        float ratio = smeltingInfoDatabase.GetSmeltingEffect(smeltingLevel);
        return (GetEquipmentStat(level, grade) * (1 - equipmentInfoData.attFactor) * 42) * (1 + ratio);
    }

    public float GetEquipmentStat(EquipmentData equipmentData)
    {
        EquipmentInfoData equipmentInfoData = GetEquipmentInfo(equipmentData.equipmentId);
        return GetEquipmentStat(equipmentData.level, equipmentInfoData.grade);
    }

    public UpgradeCostData GetUpgradeCost(int level, int grade)
    {
        if(equipUpgradeCost.ContainsKey((level, grade)) == false)
        {
            return new UpgradeCostData();
        }
        return equipUpgradeCost[(level, grade)];
    }

    public void LoadEquipmentStat()
    {
        var table = ReadResource("Table/equipment_level");
        
        for(int i = 0; i < table.Count; ++i)
        {
            int level = GetInt(table[i], "equipment_level");
            for(int j = 0; j < UserEquipmentDB.MAX_GRADE + 1; ++j)
            {
                float stat = GetFloat(table[i], "equipment_attk_" + (j + 1));
                // string upgradeCost = GetString(table[i], "equiment_upgradecost_" + (j + 1));
                int gold = GetInt(table[i], "equiment_upgradecost_" + (j + 1) + "_" + 1);
                int material = GetInt(table[i], "equiment_upgradecost_" + (j + 1) + "_" + 2);

                // if(string.IsNullOrWhiteSpace(upgradeCost) == true)
                // {
                //     equipStat.Add((level, j), stat);
                //     continue;
                // }
                UpgradeCostData upgradeCostData = new UpgradeCostData();

                upgradeCostData.gold = gold;
                upgradeCostData.material = material;
                equipStat.Add((level, j), stat);
                equipUpgradeCost.Add((level, j), upgradeCostData);
            }

        }
    }

    public GradeData GetGradeData(int grade)
    {
        if(gradeData.ContainsKey(grade) == false)
        {
            return new GradeData();
        }
        return gradeData[grade];
    }

    public EquipmentGradeOptionInfo[] GetFullGradeOptionInfos(int id)
    {
        List<EquipmentGradeOptionInfo> result = new List<EquipmentGradeOptionInfo>();
        EquipmentInfoData eqData = equipData[id];

        int grade = eqData.grade;
        int startId = id - grade;

        for(int i = startId; i < startId + UserEquipmentDB.MAX_GRADE + 1; ++i)
        {
            if(equipData.ContainsKey(i) == false)
            {
                continue;
            }

            result.Add(equipData[i].equipmentGradeOptionInfo);
        }

        return result.ToArray();
    }

    public EquipmentGradeOptionInfo[] GetEquipmentGradeOptionInfos(int id)
    {
        List<EquipmentGradeOptionInfo> result = new List<EquipmentGradeOptionInfo>();
        EquipmentInfoData eqData = equipData[id];
        // result.Add(equipData[id].equipmentGradeOptionInfo);

        int grade = eqData.grade;

        for(int i = 0; i <= grade; ++i)
        {
            if(equipData.ContainsKey(id - i) == false)
            {
                continue;
            }

            result.Add(equipData[id - i].equipmentGradeOptionInfo);
        }

        return result.ToArray();
    }

    public void LoadEquipmentData()
    {
        EquipmentGradeOptionInfo GetEquipmentGradeOptionInfo(string str)
        {
            EquipmentGradeOptionInfo info = new EquipmentGradeOptionInfo();
            string[] split = str.Split('+');
            if(System.Enum.TryParse(split[0], out OutGameValueType type))
            {
                info.equipmentGradeOption = type;
            }
            if(split.Length < 2)
            {
                return info;
            }
            if(float.TryParse(split[1], out float value) == false)
            {
                return info;
            }
            info.value = value;
            return info;
        }

        var table = ReadResource("Table/equipment_info");
        
        for(int i = 0; i < table.Count; ++i)
        {
            int id = GetInt(table[i], "id");
            string name = GetString(table[i], "name");
            string description = GetString(table[i], "description");
            int grade = GetInt(table[i], "grade");
            int maxLevel = GetInt(table[i], "max_level");
            int nemoLevel = GetInt(table[i], "nemo_level");
            string availableOptions = GetString(table[i], "available_options");
            string[] options = availableOptions.Split('/');
            List<int> availableOptionList = new List<int>();
            for(int j = 0; j < options.Length; ++j)
            {
                availableOptionList.Add(int.Parse(options[j]));
            }

            string image = GetString(table[i], "image");
            float attFactor = GetFloat(table[i], "att_factor");

            EquipmentGradeOptionInfo equipmentGradeOptionInfo = GetEquipmentGradeOptionInfo(GetString(table[i], "rarity_skill"));

            equipData.Add(id, new EquipmentInfoData
            {
                id = id,
                name = name,
                description = description,
                grade = grade,
                maxLevel = maxLevel,
                nemoLevel = nemoLevel,
                availableOptions = availableOptionList.ToArray(),
                image = image,
                attFactor = attFactor,
                equipmentGradeOptionInfo = equipmentGradeOptionInfo
            });
        }
    }

    public Dictionary<int, ItemArgs> GetLevelUpCost(int startLevel, int endLevel, int grade)
    {
        Dictionary<int, ItemArgs> currencyDict = new Dictionary<int, ItemArgs>();
        for(int level = startLevel; level < endLevel; ++level)
        {
            var cost = GetUpgradeCost(level, grade);
            if(currencyDict.ContainsKey(11))
            {
                currencyDict[11].value += cost.gold;
            }
            else
            {
                currencyDict.Add(11, new ItemArgs(11, cost.gold));
            }

            if(currencyDict.ContainsKey(30))
            {
                currencyDict[30].value += cost.material;
            }
            else
            {
                currencyDict.Add(30, new ItemArgs(30, cost.material));
            }
        }
        
        return currencyDict;
    }

    public void LoadGradeData()
    {
        var table = ReadResource("Table/equip_grade");
        
        for(int i = 0; i < table.Count; ++i)
        {
            int grade = GetInt(table[i], "grade");
            float ratio = GetFloat(table[i], "grade_up_ratio");
            int equipmentAdditionalOpencost = GetInt(table[i], "equipment_additional_opencost");
            int equipmentAdditionalRerollcost = GetInt(table[i], "equipment_additional_rerollcost");
            if(gradeData.ContainsKey(grade))
            {
                continue;
            }
            gradeData.Add(grade, new GradeData
            {
                grade = grade,
                ratio = ratio,
                equipmentAdditionalOpencost = equipmentAdditionalOpencost,
                equipmentAdditionalRerollcost = equipmentAdditionalRerollcost
            });
        }
    }
    public bool IsSuccessRadomGradeUp(int equipId)
    {
        return true;
        // EquipmentInfoData data = GetEquipmentInfo(equipId);
        // GradeData gradeData = GetGradeData(data.grade);
        // float random = UnityEngine.Random.Range(0f, 1f);
        // return random < gradeData.ratio;
    }
}
