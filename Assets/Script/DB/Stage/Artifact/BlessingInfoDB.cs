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

    // 스팀판에서 골드 대신 원정 훈장을 주는 축복의 설명(docs/steam/PLAN.md 2-9).
    private static readonly Dictionary<int, string> SteamBlessingText = new Dictionary<int, string>
    {
        { 107, "전투로 획득하는 원정 훈장 + 30%" },
        { 133, "원정 훈장 + 3" },
        { 134, "원정 훈장 + 8" },
        { 135, "원정 훈장 + 15" },
    };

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

            if (SteamMode.Enabled && SteamBlessingText.TryGetValue(blessing.id, out string steamDesc)) blessing.desc = steamDesc;
            BlessingDic.Add(blessing.id, blessing);
        }
    }

    public BlessingInfoDB()
    {
        LoadBlessing();
    }

}