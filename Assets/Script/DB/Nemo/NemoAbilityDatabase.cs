using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CodeStage.AntiCheat.ObscuredTypes;
using UniRx;
using System.Numerics;

[DatabaseDependency(typeof(UserNemoDB), typeof(NemoAbilityInfoDatabase))]
public class NemoAbilityDatabase : Database
{
    public class NemoAbilityData
    {
        public List<ObscuredInt> selectAbility = new List<ObscuredInt>();
    }

    [System.Serializable]
    public class SaveData
    {
        public Dictionary<int, NemoAbilityData> nemoAbilityData = new Dictionary<int, NemoAbilityData>();
    }

    private SaveData saveData;

    public Subject<int> OnChangeNemoAbilityData = new Subject<int>();

    public NemoAbilityDatabase()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("NemoAbility");
    }

    public void AddAbility(int nemoId, int abilityId)
    {
        if (!saveData.nemoAbilityData.ContainsKey(nemoId))
        {
            saveData.nemoAbilityData[nemoId] = new NemoAbilityData();
        }

        int maxCount = GetMaxAbilityPoint(nemoId);

        if(saveData.nemoAbilityData[nemoId].selectAbility.Count >= maxCount)
        {
            return;
        }

        if (!saveData.nemoAbilityData[nemoId].selectAbility.Contains(abilityId))
        {
            saveData.nemoAbilityData[nemoId].selectAbility.Add(abilityId);
        }

        OnChangeNemoAbilityData.OnNext(nemoId);
    }

    public void RemoveAbility(int nemoId, int abilityId)
    {
        if (saveData.nemoAbilityData.ContainsKey(nemoId))
        {
            saveData.nemoAbilityData[nemoId].selectAbility.Remove(abilityId);
        }

        OnChangeNemoAbilityData.OnNext(nemoId);
    }

    public int GetCurrentAbilityCount(int nemoId)
    {
        if (!saveData.nemoAbilityData.ContainsKey(nemoId))
        {
            return 0;
        }

        return saveData.nemoAbilityData[nemoId].selectAbility.Count;
    }

    public void ResetAbility(int nemoId)
    {
        ItemArgs resetCost = GetResetCost(nemoId);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        BigInteger currentCount = itemsDB.GetItem(resetCost.id).value;
        if (currentCount < resetCost.value)
        {
            Debug.LogError("Not enough items to reset abilities.");
            return;
        }

        itemsDB.AddItem(resetCost.id, -resetCost.value);

        if (saveData.nemoAbilityData.ContainsKey(nemoId))
        {
            saveData.nemoAbilityData[nemoId].selectAbility.Clear();
        }

        OnChangeNemoAbilityData.OnNext(nemoId);
    }

    public ItemArgs GetResetCost(int nemoId)
    {
        // if(nemoId == 1037)
        // {
        //     return new ItemArgs(0, 0);
        // }
        return new ItemArgs(12, 300);
    }

    public int GetMaxAbilityPoint(int nemoId)
    {
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int nowGrade = userNemoDB.GetNemoGrade(nemoId);

        int point = nowGrade - 5;
        if (point < 0)
        {
            point = 0;
        }
        if(point > 5)
        {
            point = 5;
        }
        return point;
    }

    public NemoAbilityInfoDatabase.NemoAbilityInfo[] GetNowAbilityInfos(int nemoId)
    {
        if (!saveData.nemoAbilityData.ContainsKey(nemoId))
        {
            return new NemoAbilityInfoDatabase.NemoAbilityInfo[0];
        }

        List<NemoAbilityInfoDatabase.NemoAbilityInfo> abilityInfos = new List<NemoAbilityInfoDatabase.NemoAbilityInfo>();
        NemoAbilityInfoDatabase nemoAbilityInfoDatabase = DatabaseCenter.Get<NemoAbilityInfoDatabase>();

        foreach (int abilityId in saveData.nemoAbilityData[nemoId].selectAbility)
        {
            NemoAbilityInfoDatabase.NemoAbilityInfo info = nemoAbilityInfoDatabase.GetNemoAbilityInfo(abilityId);
            if (info != null)
            {
                abilityInfos.Add(info);
            }
        }

        return abilityInfos.ToArray();
    }

    public NemoInfoDatabase.NemoStatData GetAddAbilityStat(int nemoId)
    {
        NemoAbilityInfoDatabase.NemoAbilityInfo[] abilityInfos = GetNowAbilityInfos(nemoId);
        NemoInfoDatabase.NemoStatData statData = new NemoInfoDatabase.NemoStatData();

        // foreach (var ability in abilityInfos)
        // {
        //     statData.Add(ability.stat);
        // }

        return statData;
    }
}
