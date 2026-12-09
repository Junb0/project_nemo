using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TraitInfoDB : Database
{
    public class Trait
    {
        public int id;
        public string name;
        public string address;
        public int maxLevel;

        public List<Tuple<int,string>> levelDescription = new List<Tuple<int, string>>();
    }
    public Dictionary<int, Trait> TraitDic = new Dictionary<int, Trait>();

    public void LoadArtifact()
    {
        var table = ReadResource("Artifact/stage_trait");

        for(int i=0;i<table.Count;i++)
        {
            if(table[i].Count == 0 || GetInt(table[i], "id") == 0)
                continue;

            Trait trait = new Trait();
            trait.id = GetInt(table[i],"id");
            trait.name = GetString(table[i],"name");
            trait.address = GetString(table[i],"address");
            trait.maxLevel = GetInt(table[i], "max");

            trait.levelDescription = new List<Tuple<int, string>>();
            for(int j=0;j<15;j++)
            {
                if(GetInt(table[i], $"level{j+1}") == 0 || GetString(table[i], $"desc{j+1}") == "")
                {
                    break;
                }
                trait.levelDescription.Add(new Tuple<int, string>(GetInt(table[i], $"level{j+1}"), GetString(table[i], $"desc{j+1}")));
            }
            
            Debug.Log(GetInt(table[i], "id"));

            TraitDic.Add(trait.id, trait);
        }
    }
    public TraitInfoDB()
    {
        LoadArtifact();
    }

}

