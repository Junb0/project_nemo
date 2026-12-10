using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public enum ETraitList
{
    Kingdom = 1,
    Fairy = 2,
    Science = 3,
    Devil = 4,
    Engel = 5,
    Dimension = 6,
    Magic = 7,
    Neture = 8,
    Mercenary = 9,
    Space = 10,
    SuperKingdom = 11,
}
public class StageTraitRole
{
    public int maxLevel = 3;
    public List<ETraitList> traitLists = new List<ETraitList>();

    public StageTraitRole()
    {
        maxLevel = 3;
        traitLists = new List<ETraitList>();
        for(int i = 1; i <=10; i++)
        {
            traitLists.Add((ETraitList)i);
        }
    }
    
}
public class StageTrait
{
    public TraitInfoDB.Trait trait;
    public int level = 0;
    public int maxLevel = 3;


    
    public StageTrait(TraitInfoDB.Trait trait)
    {
        this.trait = trait;
        TraitInfoDB traitInfoDB = DatabaseCenter.Get<TraitInfoDB>();
        maxLevel = traitInfoDB.TraitDic[trait.id].levelDescription.Count;
    }    
    public virtual void LevelUp()
    {
        if(level < maxLevel)
        level++;
    }
}


public class StageTraitController : MonoBehaviour, Iinit
{
    [SerializeField] private NamoDeckCreate namoDeckCreate;

    private Dictionary<int, TraitList> traitList = new Dictionary<int, TraitList>();
    public Dictionary<int, TraitList> TraitList => traitList;

    public StageTraitRole stageTraitRole = new StageTraitRole();


    private Dictionary<int, StageTrait> stageTraits = new Dictionary<int, StageTrait>();
    public Dictionary<int, StageTrait> StageTraits => stageTraits;

    public Subject<Dictionary<int, StageTrait>> OnTraitChange = new Subject<Dictionary<int, StageTrait>>();
    public Subject<int> OnTraitLevelUp = new Subject<int>();

    public Subject<Dictionary<int, StageTrait>> OnTraitInit = new Subject<Dictionary<int, StageTrait>>();

    public bool canUp;
    public bool systemCanUp;
    private bool missionTrait3MaxLevel = false;

    private int traitMaxLevel = 3;


    public void AwakeInit()
    {
        Init();
    }
    public void Init()
    {
        if (!NormalStageSystem.STAGE_RULE.UseTrait)
        {
            return;
        }
        stageTraitRole = new StageTraitRole();
        canUp = true;
        systemCanUp = true;


        TraitInfoDB traitInfoDB = DatabaseCenter.Get<TraitInfoDB>();
        foreach (var trait in traitInfoDB.TraitDic)
        {
            stageTraits.Add(trait.Key, new StageTrait(trait.Value));
        }
        Debug.Log("Trait Count : " + stageTraits.Count);
        OnTraitInit.OnNext(stageTraits);
        traitList.Add(1, new TraitKingdom(new TraitListInput(){maxLevel = 3}));
        traitList.Add(2, new TraitFairy(new TraitListInput(){maxLevel = 3}));
        traitList.Add(3, new TraitScience(new TraitListInput(){maxLevel = 3}));
        traitList.Add(4, new TraitDevil(new TraitListInput(){maxLevel = 3}));
        traitList.Add(5, new TraitEngel(new TraitListInput(){maxLevel = 3}));
        traitList.Add(6, new TraitDimension(new TraitListInput(){maxLevel = 3}));
        traitList.Add(7, new TraitMagic(new TraitListInput(){maxLevel = 3}));
        traitList.Add(8, new TraitNeture(new TraitListInput(){maxLevel = 3}));
        traitList.Add(9, new TraitMercenary(new TraitListInput(){maxLevel = 3}));
        traitList.Add(10, new TraitSpace(new TraitListInput(){maxLevel = 3}));
        traitList.Add(11, new TraitSuperKingdom(new TraitListInput(){maxLevel = 15}));
    }

    public void LevelUp(int id)
    {
        if (!canUp || !systemCanUp) return;
        if (id<=0 || id > traitList.Count+1)
        {
            Debug.LogError("Invalid Trait ID : " + id);
            return;
        }
        if (!SteamResume.Record(SteamResume.Act.Trait, id)) return;
        stageTraits[id].LevelUp();
        traitList[id].LevelUp();

        OnTraitLevelUp.OnNext(id);
        OnTraitChange.OnNext(stageTraits);
    }
    public void CheckMission()
    {
        int count = 0;
        foreach (var trait in stageTraits)
        {
            if (trait.Value.level >= traitMaxLevel)
            {
                count++;
            }
        }
        if (count >= 3 && !missionTrait3MaxLevel)
        {
            missionTrait3MaxLevel = true;
            EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Attribute_3_max_level, 1));
        }
    }
    public int GetLevel(int id)
    {
        if (stageTraits.ContainsKey(id))
        {
            return stageTraits[id].level;
        }
        return -1;
    }
    public int GetMaxLevel(int id)
    {
        if (stageTraits.ContainsKey(id))
        {
            return stageTraits[id].maxLevel;
        }
        return -1;
    }
    public Dictionary<int, int> GetLevels()
    {
        Dictionary<int, int> levels = new Dictionary<int, int>();
        foreach (var trait in stageTraits)
        {
            levels.Add(trait.Key, trait.Value.level);
        }
        return levels;
    }
    public int RandomLevelUp(int count = 1)
    {
        if (!canUp || !systemCanUp) return -1;
        int id = StageBinder.normalStageSystem.GetTraitList()[StageSeedSystem.RandomInt(0, StageBinder.normalStageSystem.GetTraitList().Count)];
        for (int i = 0; i < 10; i++)
        {
            if (GetLevel(id) >= traitMaxLevel)
            {
                id = StageBinder.normalStageSystem.GetTraitList()[StageSeedSystem.RandomInt(0, StageBinder.normalStageSystem.GetTraitList().Count)];
                continue;
            }
            break;
        }
        for (int i = 0; i < count; i++)
        {
            LevelUp(id);
        }
        return id;
    }
    public void RandomLevelDown()
    {
        //레벨이 1 이상인 것들 중 랜덤으로 하나를 선택해서 레벨을 내린다.
        List<int> levelUpTraits = new List<int>();
        foreach (var trait in stageTraits)
        {
            if (trait.Value.level >= 1)
            {
                levelUpTraits.Add(trait.Key);
            }
        }
        for (int i = 0; i < stageTraits.Count; i++)
        {
            if (stageTraits[i].level >= 1)
            {
                levelUpTraits.Add(i);
            }
        }
        if (levelUpTraits.Count == 0)
            return;
        int id = levelUpTraits[StageSeedSystem.RandomInt(1, levelUpTraits.Count + 1)];
        stageTraits[id].level--;
        OnTraitChange.OnNext(stageTraits);
    }
    public List<int> GetTraits()
    {
        List<int> traits = new List<int>();
        List<int> stageTraits = StageBinder.normalStageSystem.GetTraitList();
        foreach (var trait in stageTraits)
        {
            if (GetLevel(trait) < GetMaxLevel(trait))
            {
                traits.Add(trait);
            }
        }
        return traits;
    }
}
