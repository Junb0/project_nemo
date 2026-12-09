using System.Collections.Generic;
using UniRx;


public class NamoStatToKeyword
{
    public static int? GetKeyword(NamoStat.StatType statType)
    {
        switch (statType)
        {
            case NamoStat.StatType.k_Poison:
                return 1101;
            case NamoStat.StatType.k_Fire:
                return 1102;
            case NamoStat.StatType.k_Electric:
                return 1103;
            case NamoStat.StatType.k_Shield:
                return 1104;
            case NamoStat.StatType.k_Grow:
                return 1105;
            case NamoStat.StatType.k_Injection:
                return 1106;
            case NamoStat.StatType.k_Explosion:
                return 1107;
            case NamoStat.StatType.k_Summon:
                return 1108;
            case NamoStat.StatType.k_Aura:
                return 1109;
            case NamoStat.StatType.k_Overlapping:
                return 1110;
            default:
                return null;
        }
    }
}
public class KeywordToNamoStat
{
    public static NamoStat.StatType? GetNamoStat(int keyword)
    {
        switch (keyword)        
        {
            case 1101:
                return NamoStat.StatType.k_Poison;
            case 1102:
                return NamoStat.StatType.k_Fire;
            case 1103:
                return NamoStat.StatType.k_Electric;
            case 1104:
                return NamoStat.StatType.k_Shield;
            case 1105:
                return NamoStat.StatType.k_Grow;
            case 1106:
                return NamoStat.StatType.k_Injection;
            case 1107:
                return NamoStat.StatType.k_Explosion;
            case 1108:
                return NamoStat.StatType.k_Summon;
            case 1109:
                return NamoStat.StatType.k_Aura;
            case 1110:
                return NamoStat.StatType.k_Overlapping;
            default:
                return null;
            
        }
    }
}
public struct KeywordData
{
    public int keyword;
    public int level;
}
public class NemoOtherStat
{
    public static int NemoDeckCount = 5;
    public static List<NemoOtherStatData> otherStats = new List<NemoOtherStatData>();
    public static Subject<List<KeywordData>>[] OnChangeOtherStat = new Subject<List<KeywordData>>[NemoDeckCount];
    public static Subject<NamoStat.StatType> OnChangeOtherStatAll = new Subject<NamoStat.StatType>();
    public static void Init()
    {
        otherStats.Clear();
        OnChangeOtherStat = new Subject<List<KeywordData>>[NemoDeckCount];
        for(int i = 0; i < NemoDeckCount; i++)
        {
            otherStats.Add(new NemoOtherStatData());
            OnChangeOtherStat[i] = new Subject<List<KeywordData>>();
        }
    }

    public static bool isUseStat(NamoStat.StatType statType)
    {
        switch (statType)
        {
            case NamoStat.StatType.k_Poison:
            case NamoStat.StatType.k_Fire:
            case NamoStat.StatType.k_Electric:
            case NamoStat.StatType.k_Shield:
            case NamoStat.StatType.k_Grow:
            case NamoStat.StatType.k_Injection:
            case NamoStat.StatType.k_Explosion:
            case NamoStat.StatType.k_Summon:
            case NamoStat.StatType.k_Aura:
            case NamoStat.StatType.k_Overlapping:
                return true;
            default:
                return false;
        }
    }

    public static float GetStat(int deckIndex, NamoStat.StatType statType)
    {
        if (deckIndex < 0 || deckIndex >= otherStats.Count)
        {
            return 0;
        }

        if (otherStats[deckIndex].stats.TryGetValue(statType, out float value))
        {
            return value * otherStats[deckIndex].stasMultiply[statType];
        }

        return 0;
    }
    public static float GetStatAll(NamoStat.StatType statType)
    {
        float total = 0;
        for (int i = 0; i < otherStats.Count; i++)
        {
            total += GetStat(i, statType);
        }
        return total;
    }
    public static List<KeywordData> GetKeywordList(int deckIndex)
    {
        List<KeywordData> keywordList = new List<KeywordData>();

        if (deckIndex < 0 || deckIndex >= otherStats.Count)
        {
            return keywordList;
        }

        foreach (var stat in otherStats[deckIndex].stats)
        {
            if (isUseStat(stat.Key) && GetStat(deckIndex, stat.Key) > 0)
            {
                var keyword = NamoStatToKeyword.GetKeyword(stat.Key);
                if (keyword.HasValue)
                {
                    keywordList.Add(new KeywordData { keyword = keyword.Value, level = (int)GetStat(deckIndex, stat.Key) });
                }
            }
        }

        return keywordList;
    }
    public static void AddStat(int deckIndex, NamoStat.StatType statType, float value)
    {
        if (deckIndex < 0 || deckIndex >= otherStats.Count)
        {
            return;
        }

        if (otherStats[deckIndex].stats.ContainsKey(statType))
        {
            otherStats[deckIndex].stats[statType] += value;
        }
        else
        {
            otherStats[deckIndex].stats[statType] = value;
        }
        OnChangeOtherStat[deckIndex].OnNext(GetKeywordList(deckIndex));
        OnChangeOtherStatAll.OnNext(statType);
    }
    public static void AddStats(int deckIndex, List<KeywordData> keywordDataList)
    {
        if (deckIndex < 0 || deckIndex >= otherStats.Count)
        {
            return;
        }

        foreach (var keywordData in keywordDataList)
        {
            var statType = KeywordToNamoStat.GetNamoStat(keywordData.keyword);
            if (statType.HasValue)
            {
                AddStat(deckIndex, statType.Value, keywordData.level);
            }
        }
    }
    public static void AddStatMultiply(int deckIndex, NamoStat.StatType statType, float value)
    {
        if (deckIndex < 0 || deckIndex >= otherStats.Count)
        {
            return;
        }

        if (otherStats[deckIndex].stasMultiply.ContainsKey(statType))
        {
            otherStats[deckIndex].stasMultiply[statType] *= value;
        }
        else
        {
            otherStats[deckIndex].stasMultiply[statType] = value;
        }
        OnChangeOtherStat[deckIndex].OnNext(GetKeywordList(deckIndex));
        OnChangeOtherStatAll.OnNext(statType);
    }
}
public class NemoOtherStatData
{
    public Dictionary<NamoStat.StatType, float> stats = new Dictionary<NamoStat.StatType, float>();
    public Dictionary<NamoStat.StatType, float> stasMultiply = new Dictionary<NamoStat.StatType, float>();
    
    public NemoOtherStatData()
    {
        foreach (NamoStat.StatType statType in System.Enum.GetValues(typeof(NamoStat.StatType)))
        {
            stats[statType] = 0;
            stasMultiply[statType] = 1;
        }
    }
}