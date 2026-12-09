using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManaShopInfoDatabase : Database
{
    public enum ShopType
    {
        Artifact = 100,
        Trait = 200,
        Scroll = 300,
    }
    public class ManaShopElemnt
    {
        public int id;
        public string name;
        public string description;
        public int grade;
        public int manaCost;
        public ShopType type;
    }

    private Dictionary<int, ManaShopElemnt> artifactData = new Dictionary<int, ManaShopElemnt>();
    private Dictionary<int, ManaShopElemnt> scrollData = new Dictionary<int, ManaShopElemnt>();
    private Dictionary<int, ManaShopElemnt> traitData = new Dictionary<int, ManaShopElemnt>();

    private List<ManaShopElemnt>[] gradeData = new List<ManaShopElemnt>[3];

    public ManaShopInfoDatabase()
    {
        for(int i = 0; i < gradeData.Length; i++)
        {
            gradeData[i] = new List<ManaShopElemnt>();
        }
        LoadData("Table/stage_artifact", artifactData);
        LoadData("Table/stage_scroll", scrollData);
        LoadData("Table/stage_trait", traitData);
    }

    public void LoadData(string tableName, Dictionary<int, ManaShopElemnt> data)
    {
        var table = ReadResource(tableName);

        foreach (var row in table)
        {
            var newData = new ManaShopElemnt();
            newData.id = GetInt(row, "id");
            if(data.ContainsKey(newData.id))
            {
                continue;
            }
            newData.name = GetString(row, "name");
            newData.description = GetString(row, "description");
            newData.grade = GetInt(row, "grade");
            newData.manaCost = GetInt(row, "mana_cost");

            if(newData.id >= 300)
            {
                newData.type = ShopType.Scroll;
            }
            else if(newData.id >= 200)
            {
                newData.type = ShopType.Trait;
            }
            else
            {
                newData.type = ShopType.Artifact;
            }

            data.Add(newData.id, newData);
            gradeData[newData.grade].Add(newData);
        }
    }
    public int GetRandomGrade()
    {
        int[] gradeRatio = new int[2];
        gradeRatio[0] = 10;
        gradeRatio[1] = 5;
        // gradeRatio[2] = 3;

        int total = 0;

        for (int i = 0; i < gradeRatio.Length; i++)
        {
            total += gradeRatio[i];
        }

        int random = Random.Range(0, total);

        for (int i = 0; i < gradeRatio.Length; i++)
        {
            random -= gradeRatio[i];
            if (random < 0)
            {
                return i;
            }
        }

        return 0;
    }

    public ManaShopElemnt[] GetRandomElement(int count)
    {
        ManaShopElemnt[] result = new ManaShopElemnt[count];
        for (int i = 0; i < count; i++)
        {
            int grade = GetRandomGrade();
            result[i] = gradeData[grade][Random.Range(0, gradeData[grade].Count)];
        }
        return result;
    }
}
