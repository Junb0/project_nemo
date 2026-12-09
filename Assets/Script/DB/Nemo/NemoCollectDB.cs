using UnityEngine;
using System.Linq;
using UniRx;
using System.Collections.Generic;

[DatabaseDependency(typeof(UserNemoDB), typeof(OutGameValueDatabase), typeof(NemoCollectInfoDatabase))]
public class NemoCollectDB : Database
{
    [System.Serializable]
    public class CollectSaveData
    {
        public Dictionary<int, List<int>> collectOption = new Dictionary<int, List<int>>();
    }
    private NemoCollectInfoDatabase nemoCollectInfoDatabase;
    private OutGameValueDatabase outGameValueDatabase;
    
    private CollectSaveData collectSaveData;

    public static float TOTAL_STAR_VALUE_PER_STAR = 0.5f;
    public Subject<int> OnCollectSubject = new Subject<int>();

    public static string REDDOT_PATH = "Nemo/NemoCollect/";

    public NemoCollectDB()
    {
        collectSaveData = SaveDataManager.Instance.Get<CollectSaveData>("NCollectDB");
        nemoCollectInfoDatabase = DatabaseCenter.Get<NemoCollectInfoDatabase>();
        outGameValueDatabase = DatabaseCenter.Get<OutGameValueDatabase>();
    
        int[] nemoCollectIDs = nemoCollectInfoDatabase.AllNemoCollectIDs();

        for(int i = 0; i < nemoCollectIDs.Length; i++)
        {
            ApplyNemoCollectAbility(nemoCollectIDs[i]);
        }

        ApplyTotalStarValue();

        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        userNemoDB.OnChangeGradeData.Subscribe((_) =>
        {
            ApplyTotalStarValue();

            RestoreRedDot();
        });

        RestoreRedDot();
    }

    public void RestoreRedDot()
    {
        int[] nemoCollectIDs = nemoCollectInfoDatabase.AllNemoCollectIDs();

        for (int i = 0; i < nemoCollectIDs.Length; i++)
        {
            bool hasRedDot = false;
            NemoCollectAbilityInfo[] abilityInfos = nemoCollectInfoDatabase.GetAllCollectAbilityInfo(nemoCollectIDs[i]);
            for (int j = 0; j < abilityInfos.Length; j++)
            {
                bool canUnlock = !HasOption(nemoCollectIDs[i], abilityInfos[j].star) && IsStarMeet(nemoCollectIDs[i], abilityInfos[j].star);
                if (canUnlock)
                {
                    RedDotController.ActiveRedDot(REDDOT_PATH + nemoCollectIDs[i].ToString());
                    hasRedDot = true;
                    break;
                }
            }
            if (!hasRedDot)
            {
                RedDotController.DisableRedDot(REDDOT_PATH + nemoCollectIDs[i].ToString());
            }
        }
    }

    public bool HasOption(int collectID, int star)
    {
        if(collectSaveData.collectOption.TryGetValue(collectID, out List<int> optionList))
        {
            return optionList.Contains(star);
        }
        return false;
    }

    public int GetHasOptionCount()
    {
        int count = 0;
        foreach(var kvp in collectSaveData.collectOption)
        {
            count += kvp.Value.Count;
        }
        return count;
    }

    public bool IsStarMeet(int collectID, int star)
    {
        int currentStar = GetNemoStar(collectID);
        NemoCollectAbilityInfo abilityInfo = nemoCollectInfoDatabase.GetNemoCollectAbilityInfo(collectID, star);
        if(abilityInfo != null)
        {
            return currentStar >= abilityInfo.star;
        }
        return false;
    }

    public void RemoveCollectOption(int collectID, int star)
    {
        if(collectSaveData.collectOption.TryGetValue(collectID, out List<int> optionList))
        {
            if(optionList.Contains(star))
            {
                optionList.Remove(star);
                ApplyNemoCollectAbility(collectID);
                RestoreRedDot();
            }
        }
    }

    public bool TryUnlockOption(int collectID, int star)
    {
        if(!collectSaveData.collectOption.TryGetValue(collectID, out List<int> optionList))
        {
            optionList = new List<int>();
            collectSaveData.collectOption.Add(collectID, optionList);
        }
        
        if(!optionList.Contains(star) && IsStarMeet(collectID, star))
        {
            optionList.Add(star);
            ApplyNemoCollectAbility(collectID);
            RestoreRedDot();
            OnCollectSubject.OnNext(collectID);
            return true;
        }
        
        return false;
    }

    public void ApplyNemoCollectAbility(int id)
    {
        int star = GetNemoStar(id);
        NemoCollectAbilityInfo[] abilityInfos = nemoCollectInfoDatabase.GetAllCollectAbilityInfo(id);

        for(int i = 0; i < abilityInfos.Length; i++)
        {
            if(HasOption(id, abilityInfos[i].star))
            {
                OutGameValueDatabase.OutGameValueData outGameValueData = new OutGameValueDatabase.OutGameValueData();
                outGameValueData.value1 = abilityInfos[i].out_game_value;
                outGameValueDatabase.AddValue(abilityInfos[i].out_game_type, abilityInfos[i].GetHashCode(), outGameValueData);
            }
        }
    }

    public int GetNemoStar(int id)
    {
        NemoCollectInfo collectInfo = nemoCollectInfoDatabase.GetNemoCollectInfo(id);

        int[] targetNemoIDs = collectInfo.GetTargetNemoIDs();

        int star = 0;

        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        for(int i = 0; i < targetNemoIDs.Length; i++)
        {
            if(!userNemoDB.HasNemo(targetNemoIDs[i]))
                continue;
            int nemoStar = userNemoDB.GetNemoResultGrade(targetNemoIDs[i]);
            star += nemoStar;
        }
        
        return star;
    }

    public int GetAllNemoStar()
    {
        int totalStar = 0;
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
        int[] allNemoIDs = nemoInfoDatabase.NemoInfoDataDic.Keys.ToArray();

        for (int i = 0; i < allNemoIDs.Length; i++)
        {
            if(!userNemoDB.HasNemo(allNemoIDs[i]))
                continue;
            totalStar += userNemoDB.GetNemoResultGrade(allNemoIDs[i]);
        }

        return totalStar;
    }

    public float GetTotalStarValue()
    {
        int allStar = GetAllNemoStar();
        return (allStar/10) * TOTAL_STAR_VALUE_PER_STAR;
    }

    public void ApplyTotalStarValue()
    {
        float totalStarValue = GetTotalStarValue();
        
        OutGameValueDatabase.OutGameValueData outGameValueData = new OutGameValueDatabase.OutGameValueData();
        outGameValueData.value1 = totalStarValue;
        outGameValueDatabase.AddValue(OutGameValueDatabase.OutGameValueType.AttackPowerAndMaxHP, this.GetHashCode(), outGameValueData);
    }
}
