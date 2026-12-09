using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OutGameValueType = OutGameValueDatabase.OutGameValueType;

public class NemoAbilityInfoDatabase : Database
{
    //id,name,effect,effect1type,effect1value,effect2type,effect2value,effect3type,effect3value,effect4type,effect4value
    [System.Serializable]
    public class NemoAbilityInfo
    {
        [CSVColumn] public int id;
        [CSVColumn] public string name;
        [CSVColumn] public string effect;
        [CSVColumn] public OutGameValueType effect1type = OutGameValueType.None;
        [CSVColumn] public float effect1value;
        [CSVColumn] public OutGameValueType effect2type = OutGameValueType.None;
        [CSVColumn] public float effect2value;
        [CSVColumn] public OutGameValueType effect3type = OutGameValueType.None;
        [CSVColumn] public float effect3value;
        [CSVColumn] public OutGameValueType effect4type = OutGameValueType.None;
        [CSVColumn] public float effect4value;

        public Dictionary<OutGameValueType, float> GetEffectValues()
        {
            Dictionary<OutGameValueType, float> effectValues = new Dictionary<OutGameValueType, float>();
            if (effect1type != OutGameValueType.None)
            {
                if(effectValues.ContainsKey(effect1type))
                {
                    effectValues[effect1type] += effect1value; // 중복된 타입이 있을 경우 값을 합산
                }
                else
                {
                    effectValues[effect1type] = effect1value;
                }
            }
            if (effect2type != OutGameValueType.None)
            {
                if(effectValues.ContainsKey(effect2type))
                {
                    effectValues[effect2type] += effect2value;
                }
                else
                {
                    effectValues[effect2type] = effect2value;
                }
            }
            if (effect3type != OutGameValueType.None)
            {
                if(effectValues.ContainsKey(effect3type))
                {
                    effectValues[effect3type] += effect3value;
                }
                else
                {
                    effectValues[effect3type] = effect3value;
                }
            }
            if (effect4type != OutGameValueType.None)
            {
                if(effectValues.ContainsKey(effect4type))
                {
                    effectValues[effect4type] += effect4value;
                }
                else
                {
                    effectValues[effect4type] = effect4value;
                }
            }
            return effectValues;
        }

        public string ToAbilityString()
        {
            OutGameValueInfoDatabase outGameValueInfoDatabase = DatabaseCenter.Get<OutGameValueInfoDatabase>();
            string abilityString = string.Empty;
            if (effect1type != OutGameValueType.None)
            {
                abilityString += string.Format("{0}", outGameValueInfoDatabase.GetOutGameValueText(effect1type, effect1value));
            }
            if (effect2type != OutGameValueType.None)
            {
                abilityString += string.Format("\n{0}", outGameValueInfoDatabase.GetOutGameValueText(effect2type, effect2value));
            }
            if (effect3type != OutGameValueType.None)
            {
                abilityString += string.Format("\n{0}", outGameValueInfoDatabase.GetOutGameValueText(effect3type, effect3value));
            }
            if (effect4type != OutGameValueType.None)
            {
                abilityString += string.Format("\n{0}", outGameValueInfoDatabase.GetOutGameValueText(effect4type, effect4value));
            }
            return abilityString;
        }
    }

    [System.Serializable]
    public class NemoAbilityTargetData
    {
        [CSVColumn] public int nemoId;
        [CSVColumn] public int ability1;
        [CSVColumn] public int ability2;
        [CSVColumn] public int ability3;
        [CSVColumn] public int ability4;
        [CSVColumn] public int ability5;
    }

    private Dictionary<int, NemoAbilityInfo> nemoAbilityInfoDict = new Dictionary<int, NemoAbilityInfo>();
    private Dictionary<int, NemoAbilityTargetData> nemoAbilityTargetDataDict = new Dictionary<int, NemoAbilityTargetData>();


    public NemoAbilityInfo GetNemoAbilityInfo(int id)
    {
        if (nemoAbilityInfoDict.TryGetValue(id, out NemoAbilityInfo info))
        {
            return info;
        }
        return null;
    }

    public NemoAbilityInfoDatabase()
    {
        var nemoAbilityInfos = TableManager.Get<NemoAbilityInfo>("Table/NemoAbilityInfo");

        if (nemoAbilityInfos != null)
        {
            foreach (var info in nemoAbilityInfos)
            {
                nemoAbilityInfoDict.Add(info.id, info);
            }
        }

        var nemoAbilityTargetList = TableManager.Get<NemoAbilityTargetData>("Table/NemoAbilityTarget");
        if (nemoAbilityTargetList != null)
        {
            foreach (var targetData in nemoAbilityTargetList)
            {
                nemoAbilityTargetDataDict.Add(targetData.nemoId, targetData);
            }
        }
    }

    public NemoAbilityInfo GetNemoAbilityInfoByName(int id)
    {
        foreach (var info in nemoAbilityInfoDict.Values)
        {
            if (info.id == id)
            {
                return info;
            }
        }
        return null;
    }

    public NemoAbilityTargetData GetNemoAbilityTargetData(int nemoId)
    {
        if (nemoAbilityTargetDataDict.TryGetValue(nemoId, out NemoAbilityTargetData targetData))
        {
            return targetData;
        }
        return null;
    }

    public NemoAbilityInfo[] GetNemoAbilityInfos(int nemoId)
    {
        NemoAbilityTargetData targetData = GetNemoAbilityTargetData(nemoId);

        NemoAbilityInfo[] nemoAbilityInfos = new NemoAbilityInfo[5];
        if (targetData != null)
        {
            nemoAbilityInfos[0] = GetNemoAbilityInfo(targetData.ability1);
            nemoAbilityInfos[1] = GetNemoAbilityInfo(targetData.ability2);
            nemoAbilityInfos[2] = GetNemoAbilityInfo(targetData.ability3);
            nemoAbilityInfos[3] = GetNemoAbilityInfo(targetData.ability4);
            nemoAbilityInfos[4] = GetNemoAbilityInfo(targetData.ability5);
        }

        return nemoAbilityInfos;
    }
}
