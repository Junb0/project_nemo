using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class AnotherWorldTraitSystem
{
    [System.Serializable]
    public class TraitData
    {
        [CSVColumn] public int stage;
        [CSVColumn] public int choice;
        [CSVColumn] public string title;
        [CSVColumn] public int icon_index;
        [CSVColumn] public OutGameValueDatabase.OutGameValueType outgame_type1;
        [CSVColumn] public float value1;
        [CSVColumn] public OutGameValueDatabase.OutGameValueType outgame_type2;
        [CSVColumn] public float value2;
        [CSVColumn] public OutGameValueDatabase.OutGameValueType outgame_type3;
        [CSVColumn] public float value3;

        public string TraitDesc
        {
            get
            {
                OutGameValueInfoDatabase outGameValueInfoDatabase = DatabaseCenter.Get<OutGameValueInfoDatabase>();
                List<string> descParts = new List<string>();
                if (outgame_type1 != OutGameValueDatabase.OutGameValueType.None)
                {
                    descParts.Add($"{outGameValueInfoDatabase.GetOutGameValueText(outgame_type1, value1)}");
                }
                if (outgame_type2 != OutGameValueDatabase.OutGameValueType.None)
                {
                    descParts.Add($"{outGameValueInfoDatabase.GetOutGameValueText(outgame_type2, value2)}");
                }
                if (outgame_type3 != OutGameValueDatabase.OutGameValueType.None)
                {
                    descParts.Add($"{outGameValueInfoDatabase.GetOutGameValueText(outgame_type3, value3)}");
                }
                return string.Join("\n", descParts);
            }
        }
    }

    [System.Serializable]
    public class SaveData
    {
        public Dictionary<int, int> traitChoices = new Dictionary<int, int>();
    }

    private Dictionary<int, Dictionary<int, TraitData>> traitDataDict = new Dictionary<int, Dictionary<int, TraitData>>();
    public Dictionary<int, Dictionary<int, TraitData>> TraitDataDict => traitDataDict;

    public SaveData saveData;

    private int nowStage = 0;
    public int NowStage => nowStage;

    public Subject<(int stage, int choice)> OnChoiceTrait = new Subject<(int stage, int choice)>();

    public AnotherWorldTraitSystem(int saveVersion)
    {
        List<TraitData> traitDataList = TableManager.Get<TraitData>("Table/another_world_trait");
        foreach (var traitData in traitDataList)
        {
            if (!traitDataDict.ContainsKey(traitData.stage))
            {
                traitDataDict[traitData.stage] = new Dictionary<int, TraitData>();
            }
            traitDataDict[traitData.stage][traitData.choice] = traitData;
        }
        saveData = SaveDataManager.Instance.Get<SaveData>("aw_trait" + saveVersion);

        CheckRedDot();
    }

    public int GetChoiceTrait(int stage)
    {
        if (saveData.traitChoices.ContainsKey(stage))
        {
            return saveData.traitChoices[stage];
        }
        return 0;
    }

    public TraitData GetTraitData(int stage, int choice)
    {
        if (traitDataDict.ContainsKey(stage) && traitDataDict[stage].ContainsKey(choice))
        {
            return traitDataDict[stage][choice];
        }
        return null;
    }

    public void CheckRedDot()
    {
        bool canChoose = false;
        foreach (var stageKvp in traitDataDict)
        {
            int stage = stageKvp.Key;
            if (nowStage >= stage && !saveData.traitChoices.ContainsKey(stage))
            {
                canChoose = true;
                break;
            }
        }
        
        // if(canChoose)
        //     RedDotController.ActiveRedDot(AnotherWorldEventSystem.REDDOT_BASE + "Trait");
        // else
        //     RedDotController.DisableRedDot(AnotherWorldEventSystem.REDDOT_BASE + "Trait");
    }

    public void SetNowStage(int stage)
    {
        nowStage = stage;
    }

    public void ChoiceTrait(int stage, int choice)
    {
        if(!saveData.traitChoices.ContainsKey(stage))
            saveData.traitChoices.Add(stage, choice);
        else
            saveData.traitChoices[stage] = choice;
        OnChoiceTrait.OnNext((stage, choice));
    }

    public bool IsCanChoice(int stage, int choice)
    {
        if(nowStage < stage)
        {
            return false;
        }

        if (traitDataDict.ContainsKey(stage) && traitDataDict[stage].ContainsKey(choice))
        {
            return true;
        }
        return false;
    }

    public bool IsChosen(int stage, int choice)
    {
        return saveData.traitChoices.ContainsKey(stage) && saveData.traitChoices[stage] == choice;
    }

    public Dictionary<OutGameValueDatabase.OutGameValueType, float> GetAddStats()
    {
        NemoInfoDatabase.NemoStatData totalStats = new NemoInfoDatabase.NemoStatData();
        Dictionary<OutGameValueDatabase.OutGameValueType, float> statIncreases = new Dictionary<OutGameValueDatabase.OutGameValueType, float>();
        foreach (var kvp in saveData.traitChoices)
        {
            int stage = kvp.Key;
            int choice = kvp.Value;
            if(choice == 0)
            {
                continue;
            }
            if (traitDataDict.ContainsKey(stage) && traitDataDict[stage].ContainsKey(choice))
            {
                TraitData traitData = traitDataDict[stage][choice];
                if (traitData.outgame_type1 != OutGameValueDatabase.OutGameValueType.None)
                {
                    if (!statIncreases.ContainsKey(traitData.outgame_type1))
                        statIncreases[traitData.outgame_type1] = 0;
                    statIncreases[traitData.outgame_type1] += traitData.value1;
                }
                if (traitData.outgame_type2 != OutGameValueDatabase.OutGameValueType.None)
                {
                    if (!statIncreases.ContainsKey(traitData.outgame_type2))
                        statIncreases[traitData.outgame_type2] = 0;
                    statIncreases[traitData.outgame_type2] += traitData.value2;
                }
                if (traitData.outgame_type3 != OutGameValueDatabase.OutGameValueType.None)
                {
                    if (!statIncreases.ContainsKey(traitData.outgame_type3))
                        statIncreases[traitData.outgame_type3] = 0;
                    statIncreases[traitData.outgame_type3] += traitData.value3;
                }
            }
        }

        return statIncreases;
    }
}
