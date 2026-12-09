using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OutGameValueType = OutGameValueDatabase.OutGameValueType;
using System.Linq;

public class EquipAddOptionInfoDatabase : Database
{
    //id,name,grade1_value,grade2_value,grade3_value,value_type,example
    public class EquipmentAdditionalData
    {
        [CSVColumn] public int id;
        [CSVColumn] public string name;
        [CSVColumn] public float grade1_value;
        [CSVColumn] public float grade2_value;
        [CSVColumn] public float grade3_value;
        [CSVColumn] public float grade4_value;
        [CSVColumn] public float grade5_value;
        [CSVColumn] public OutGameValueType value_type;
    }

    private Dictionary<int, EquipmentAdditionalData> equipAdditionalData = new Dictionary<int, EquipmentAdditionalData>();

    public EquipAddOptionInfoDatabase()
    {
        var dataList = TableManager.Get<EquipmentAdditionalData>("Table/equipment_additional_data");

        foreach (var data in dataList)
        {
            if (equipAdditionalData.ContainsKey(data.id) == false)
            {
                equipAdditionalData.Add(data.id, data);
            }
        }
    }

    public int GetRandomGrade()
    {
        //일반 40% · 고급 30% · 희귀 20% · 전설 8% · 유물 2%
        int[] randomValues = { 40, 30, 20, 8, 2 };
        int total = randomValues.Sum();
        int randomPoint = Random.Range(1, total + 1);

        int cumulative = 0;
        for (int i = 0; i < randomValues.Length; i++)
        {
            cumulative += randomValues[i];
            if (randomPoint <= cumulative)
            {
                return i + 1; // 등급은 1부터 시작
            }
        }

        return 1; // 기본값
    }

    public EquipmentOptionInfo GetRandomAddOption()
    {
        int grade = GetRandomGrade();

        int[] keys = equipAdditionalData.Keys.ToArray();
        int randomIndex = Random.Range(0, keys.Length);

        int randomKey = keys[randomIndex];
        EquipmentAdditionalData data = equipAdditionalData[randomKey];
        EquipmentOptionInfo optionInfo = new EquipmentOptionInfo(data.id, grade);

        return optionInfo;
    }

    public EquipmentOptionInfo[] GetRandomAddOptions(int count)
    {
        EquipmentOptionInfo[] options = new EquipmentOptionInfo[count];
        for (int i = 0; i < count; i++)
        {
            options[i] = GetRandomAddOption();
        }
        return options;
    }

    public (OutGameValueType type, float value) GetAddOption(int id, int grade)
    {
        if (equipAdditionalData.ContainsKey(id))
        {
            EquipmentAdditionalData data = equipAdditionalData[id];
            float value = grade switch
            {
                1 => data.grade1_value,
                2 => data.grade2_value,
                3 => data.grade3_value,
                4 => data.grade4_value,
                5 => data.grade5_value,
                _ => 0
            };
            return (data.value_type, value);
        }
        else
        {
            // Debug.LogError($"EquipAddOptionInfoDatabase: No data found for id {id}");
            return (OutGameValueType.None, 0);
        }
    }

    public static Color GetGradeColor(int grade)
    {
        switch (grade)
        {
            case 1:
                return Color.white;
            case 2:
                return new Color(0.6f, 1f, 0.08f); // 99ff15
            case 3:
                return new Color(0.08f, 0.45f, 1f); // 1573ff
            case 4:
                return new Color(1f, 0.66f, 0.08f); // ffa915
            case 5:
                return new Color(1f, 0.13f, 0.08f); // ff2015
            default:
                return Color.gray;
        }
    }  
}
