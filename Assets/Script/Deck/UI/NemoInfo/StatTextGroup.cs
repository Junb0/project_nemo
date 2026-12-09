using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Reflection;
using System.IO;

public class StatTextGroup : MonoBehaviour
{
    [SerializeField] private StatText[] statTexts;

    private Dictionary<string, StatText> statTextDic = new Dictionary<string, StatText>();

    public void Awake()
    {
        for (int i = 0; i < statTexts.Length; ++i)
        {
            statTextDic.Add(statTexts[i].gameObject.name, statTexts[i]);
        }
    }

    public void SetStat(NemoInfoDatabase.NemoStatData defaultStat, NemoInfoDatabase.NemoStatData addStat)
    {
        Type type = typeof(NemoInfoDatabase.NemoStatData);  
        FieldInfo[] fieldInfos = type.GetFields();

        for (int i = 0; i < fieldInfos.Length; ++i)
        {
            // if(fieldInfos[i].Name == "skillDamage")
            // {
            //     continue;
            // }
            if(fieldInfos[i] == null)
            {
                continue;
            }

            if(!statTextDic.ContainsKey(fieldInfos[i].Name))
            {
                continue;
            }

            if(statTextDic[fieldInfos[i].Name] == null)
            {
                continue;
            }
            if(fieldInfos[i].FieldType == typeof(int))
            {
                int statA = 0;
                int.TryParse(fieldInfos[i].GetValue(defaultStat).ToString(), out statA);
                int statB = 0;
                int.TryParse(fieldInfos[i].GetValue(addStat).ToString(), out statB);

                statTextDic[fieldInfos[i].Name].SetStat(statA, statB);
            }
            else if(fieldInfos[i].FieldType == typeof(float))
            {
                float statA = 0;
                float.TryParse(fieldInfos[i].GetValue(defaultStat).ToString(), out statA);
                float statB = 0;
                float.TryParse(fieldInfos[i].GetValue(addStat).ToString(), out statB);

                statTextDic[fieldInfos[i].Name].SetStat(statA, statB);
            }
            else if(fieldInfos[i].FieldType == typeof(int[]))
            {
                int[] statA = (int[])fieldInfos[i].GetValue(defaultStat);
                int[] statB = (int[])fieldInfos[i].GetValue(addStat);

                statTextDic[fieldInfos[i].Name].SetStat(statA, statB);
            }
            else if(fieldInfos[i].FieldType == typeof(float[]))
            {
                float[] statA = (float[])fieldInfos[i].GetValue(defaultStat);
                float[] statB = (float[])fieldInfos[i].GetValue(addStat);

                statTextDic[fieldInfos[i].Name].SetStat(statA, statB);
            }
        }
    }
}
