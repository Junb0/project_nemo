using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OutGameValueType = OutGameValueDatabase.OutGameValueType;

public class OutGameValueInfoDatabase : Database
{
    public class OutGameValueInfo
    {
        public string typeName;
        public bool isPercentage;
        public string kr;
        public string en;
    }

    private Dictionary<OutGameValueType, OutGameValueInfo> outGameValueInfoDic = new Dictionary<OutGameValueType, OutGameValueInfo>();

    public OutGameValueInfoDatabase()
    {
        var table = ReadResource("Table/OutGameValueInfo");

        for (int i = 0; i < table.Count; i++)
        {
            bool isPercentage = false;
            string isPerKey = GetString(table[i], "is_percentage");

            bool.TryParse(isPerKey, out isPercentage);
            var data = new OutGameValueInfo
            {
                typeName = GetString(table[i], "type_name"),
                isPercentage = isPercentage,
                kr = GetString(table[i], "kr"),
                // en = GetString(table[i], "en")
            };
            OutGameValueType valueType;
            if(System.Enum.TryParse(data.typeName, out valueType))
            {
                outGameValueInfoDic.Add((OutGameValueType)valueType, data);
            }
        }
    }

    public OutGameValueInfo GetOutGameValueInfo(OutGameValueType valueType)
    {
        if (outGameValueInfoDic.ContainsKey(valueType))
        {
            return outGameValueInfoDic[valueType];
        }

        return null;
    }

    public string GetOutGameValueText(OutGameValueType valueType, float value)
    {
        if (SteamMode.Enabled && SteamLab.Text(valueType, value) is string steamText) return steamText;
        if (outGameValueInfoDic.ContainsKey(valueType))
        {
            var info = outGameValueInfoDic[valueType];
            return string.Format(info.kr, value);
        }

        return "";
    }
}
