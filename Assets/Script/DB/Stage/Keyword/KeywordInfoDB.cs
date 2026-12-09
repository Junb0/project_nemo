using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using System;

public class KeywordInfoDB : Database
{    
    public class Keyword
    {
        public int id;
        public string name;
        public string HEX;
        public string desc;
        public string categoryText;
        public KeywordCategory category;
    }
    public enum KeywordCategory
    {
        Keyword,
        Term,
        Ability,
        Buff,
        Debuff,
        ArtifactModifier

    }
    public Dictionary<int, Keyword> KeywordDic = new Dictionary<int, Keyword>();

    public void LoadKeyword()
    {
        var table = ReadResource("Keyword/stage_keyword");

        for (int i = 0; i < table.Count; i++)
        {
            if (table[i].Count == 0 || GetInt(table[i], "id") == 0)
                continue;

            Keyword keyword = new Keyword();
            keyword.id = GetInt(table[i], "id");
            keyword.name = GetString(table[i], "name");
            keyword.HEX = GetString(table[i], "HEX");
            keyword.desc = GetString(table[i], "desc");
            keyword.categoryText = GetString(table[i], "category");
            keyword.category = KeywordCategoryMediator(GetString(table[i], "category"));

            KeywordDic.Add(keyword.id, keyword);
        }
    }
    public Keyword GetKeyword(int id)
    {
        if (!KeywordDic.ContainsKey(id))
        {
            return null;
        }
        return KeywordDic[id];
    }

    private KeywordCategory KeywordCategoryMediator(string keyword)
    {
        if(keyword == "키워드")
        {
            return KeywordCategory.Keyword;
        }
        else if(keyword == "용어")
        {
            return KeywordCategory.Term;
        }
        else if(keyword == "능력치")
        {
            return KeywordCategory.Ability;
        }
        else if(keyword == "버프")
        {
            return KeywordCategory.Buff;
        }
        else if(keyword == "디버프")
        {
            return KeywordCategory.Debuff;
        }
        else if(keyword == "아티팩트 수식어")
        {
            return KeywordCategory.ArtifactModifier;
        }
        else
        {
            return KeywordCategory.Keyword;
        }
    }
    public KeywordInfoDB()
    {
        LoadKeyword();
    }

}

