using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Numerics;

public class NemoNameDatabase : Database
{

    public Dictionary<int, string> NamoNameDic = new Dictionary<int, string>();
    public NemoNameDatabase()
    {
        LoadInfoData();
        LoadInfoData("Table/nemo_info_enemy");

        // LoadLevelRatio();
    }

    public string GetName(int id)
    {
        if (NamoNameDic.ContainsKey(id))
        {
            return NamoNameDic[id];
        }
        else
        {
            Debug.LogError("NemoNameDatabase : No name data for id " + id);
            return "";
        }
    }





    public void LoadInfoData(string address = "Table/nemo_info")
    {
        var table = ReadResource(address);
        
        for(int i = 0; i < table.Count; ++i)
        {
            int id = GetInt(table[i], "id");
            string name = GetString(table[i], "name");
            
            NamoNameDic.Add(id, name);
        }
    }

}
