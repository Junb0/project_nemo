using UnityEngine;
using System.Collections.Generic;
using OutGameValueType = OutGameValueDatabase.OutGameValueType;
using UniRx;

public class NemoStatGetterCache
{
    public static Dictionary<NemoTypeInfoDatabase.NemoRaceType, Dictionary<OutGameValueType, float>> treasureStatCache = null;

    public NemoStatGetterCache()
    {
        TreasureDB treasureDB = DatabaseCenter.Get<TreasureDB>();

        treasureDB.OnTreasureUpdated.Subscribe(_ =>
        {
            ReLoadTreasureStat();
        });

        ReLoadTreasureStat();
    }

    public static Dictionary<OutGameValueType, float> GetTreasureStatCache(int nemoId)
    {
        if(treasureStatCache == null)
        {
            ReLoadTreasureStat();
        }

        NemoTypeInfoDatabase nemoTypeInfoDatabase = DatabaseCenter.Get<NemoTypeInfoDatabase>();
        NemoTypeInfoDatabase.NemoRaceType nemoRaceType = nemoTypeInfoDatabase.GetNemoRaceType(nemoId);

        if(treasureStatCache != null && treasureStatCache.ContainsKey(nemoRaceType))
        {
            return treasureStatCache[nemoRaceType];
        }
        return null;
    }

    private static void ReLoadTreasureStat()
    {
        if(treasureStatCache == null)
        {
            treasureStatCache = new Dictionary<NemoTypeInfoDatabase.NemoRaceType, Dictionary<OutGameValueType, float>>();
        }
        else
        {
            treasureStatCache.Clear();
        }
        NemoTypeInfoDatabase.NemoRaceType[] raceTypes = (NemoTypeInfoDatabase.NemoRaceType[])System.Enum.GetValues(typeof(NemoTypeInfoDatabase.NemoRaceType));
        foreach (var raceType in raceTypes)
        {
            if(raceType == NemoTypeInfoDatabase.NemoRaceType.None)
                continue;

            Dictionary<OutGameValueType, float> statDict = new Dictionary<OutGameValueType, float>();
        
            statDict = NemoStatGetter.GetTreasureStat(raceType);
            treasureStatCache.Add(raceType, statDict);
        }
    }
}
