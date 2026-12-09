using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BlessingRarity
{
    Common = 1,
    Epic = 2,
    Legendary = 3,
};
public class BlessingInfoDB : Database
{
    public class Blessing
    {
        public int id;
        public string name;
        public string desc;
        public int limit;
        public int stage_type;
        public BlessingRarity rarity;
    }

    public Dictionary<int, Blessing> BlessingDic = new Dictionary<int, Blessing>();

    public void LoadBlessing()
    {
        var table = ReadResource("Artifact/stage_blessing");

        for(int i=0;i<table.Count;i++)
        {
            Debug.Log(GetInt(table[i], "id"));
            if(table[i].Count == 0 || GetInt(table[i], "id") == 0)
                continue;

            Blessing blessing = new Blessing();
            blessing.id = GetInt(table[i], "id");
            blessing.name = GetString(table[i], "name");
            blessing.desc = GetString(table[i], "description");
            blessing.limit = GetInt(table[i], "limit");
            blessing.stage_type = GetInt(table[i], "stage_type_condition");
            blessing.rarity = (BlessingRarity)GetInt(table[i], "rarity");

            BlessingDic.Add(blessing.id, blessing);
        }
    }

    public BlessingInfoDB()
    {
        LoadBlessing();
    }

}