using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;


public abstract class StageBlessing
{
    protected int id;

    protected int canCount;
    protected int nowCount;
    protected BlessingRarity rarity;
    public BlessingRarity Rarity => rarity;
    public int Id => id;
    public StageBlessing(int id)
    {
        BlessingInfoDB.Blessing blessing = DatabaseCenter.Get<BlessingInfoDB>().BlessingDic[id];

        this.id = id;
        this.canCount = blessing.limit;
        this.nowCount = 0;
        this.rarity = blessing.rarity;
    }
    public virtual void DoBlessing()
    {
        nowCount++;
        BlessingEffect();
    }
    protected abstract void BlessingEffect();
    public bool CanUse()
    {
        if(canCount == 0)return true;
        else 
        {
            if(nowCount < canCount)
            {
                return true;
            }
            else return false;
        }
    }
}



public class StageBlessingController : MonoBehaviour
{
    [SerializeField] private NamoDeckCreate namoDeckCreate;

    [SerializeField] private BlessingSelect blessingSelect;

    public Subject<int> OnUseBlessing = new Subject<int>();
    private int AbsoluteBlessing = -1;
    
    public Subject<List<int>> OnChangeBlessing = new Subject<List<int>>();
    private Dictionary<int, StageBlessing> stageBlessing = new Dictionary<int, StageBlessing>();
    private List<int> banBlessingList = new List<int>();//최후의 생존자 이슈
    private List<int> goldBlessingList = new List<int>()
    {
        133, // Common
        134, // Epic
        135  // Legendary
    };
    public Dictionary<int, StageBlessing> StageBlessingDic
    {
        get
        {
            return stageBlessing;
        }
    }
    
    public List<int> SelectBlendingList = new List<int>();
    public void Awake()
    {
        banBlessingList.Add(124);
        LoadBlessing();
    }
    private void Start()
    {
        blessingSelect.OnBlessingSelectSubject.Subscribe(UseBlessing);
    }
    public void SetAbsoluteBlessing(int id)
    {
        AbsoluteBlessing = id;
    }
    private void LoadBlessing()
    {
        int world = NormalStageSystem.GetStageWorld();
        StageWorldDataBase stageWorldDataBase = DatabaseCenter.Get<StageWorldDataBase>();
        StageAnotherWorldDataBase stageAnotherWorldDataBase = DatabaseCenter.Get<StageAnotherWorldDataBase>();

        List<int> worldBlessings;
        
        if(NormalStageSystem.STAGE_TYPE == StageType.ANOTHER_STAGE)
        {
            worldBlessings = stageAnotherWorldDataBase.GetWorldBlessings(world);
        }
        else
        {
            worldBlessings = stageWorldDataBase.GetWorldBlessings(world , NormalStageSystem.stageInfo.isHardMode);
        }
        foreach(int id in System.Enum.GetValues(typeof(StageBlessingID)))
        {
            if (worldBlessings.Contains(id))
            {
                stageBlessing.Add(id,BlessingList.CreateBlessing(id));
            }
        }
    }
    public void UseBlessing(int id)
    {
        if (AbsoluteBlessing != -1) id = AbsoluteBlessing;
        if (stageBlessing.ContainsKey(id))
        {
            if (!SteamResume.Record(SteamResume.Act.Blessing, id)) return;
            stageBlessing[id].DoBlessing();
            SelectBlendingList.Add(id);
            OnChangeBlessing.OnNext(SelectBlendingList);
            OnUseBlessing.OnNext(id);
        }
    }
    public int RandomUseBlessing(BlessingRarity rarity)
    {
        List<int> blessingList = new List<int>();
        foreach (var blessing in stageBlessing)
        {
            if (blessing.Value.CanUse() && blessing.Value.Rarity == rarity && !goldBlessingList.Contains(blessing.Key))
            {
                blessingList.Add(blessing.Key);
            }
        }
        if (blessingList.Count == 0)
        {
            if (rarity == BlessingRarity.Common) blessingList.Add(133);
            else if (rarity == BlessingRarity.Epic) blessingList.Add(134);
            else if (rarity == BlessingRarity.Legendary) blessingList.Add(135);
            else return 0; // No blessings available for this rarity
        }
        if (AbsoluteBlessing != -1)
        {
            blessingList.Clear();
            blessingList.Add(AbsoluteBlessing);
        }

        int randomIndex = StageSeedSystem.RandomInt(0, blessingList.Count);
        UseBlessing(blessingList[randomIndex]);
        return blessingList[randomIndex];
    }
    public StageBlessing DefaultBlessing(BlessingRarity blessingRarity)
    {
        switch (blessingRarity)
        {
            case BlessingRarity.Common:
                return stageBlessing[133];
            case BlessingRarity.Epic:
                return stageBlessing[134];
            case BlessingRarity.Legendary:
                return stageBlessing[135];
            default:
                return stageBlessing[133];
        }
    }
    public StageBlessing[] GetBlessingsToRarity(BlessingRarity rarity, bool banSome = false, int world = 0)
    {
        List<StageBlessing> blessings = new List<StageBlessing>();

        foreach (var blessing in stageBlessing.Values)
        {
            if(StageBinder.normalStageSystem.ActIndex >= PilgrimBless.HalfWave && blessing.Id == 157) // 순례의 길: 판의 절반(모바일 30)부터 안 나온다
            {
                continue;
            }
            if (blessing.Rarity == rarity && blessing.CanUse() && (banSome == false || !banBlessingList.Contains(blessing.Id)) && !goldBlessingList.Contains(blessing.Id))
            {
                blessings.Add(blessing);
            }
        }
        if (blessings.Count < 3)
        {
            int count = blessings.Count;
            for (int i = 0; i < 3 - count; i++)
            {
                if (rarity == BlessingRarity.Common)
                {
                    blessings.Add(stageBlessing[133]); // Common
                }
                else if (rarity == BlessingRarity.Epic)
                {
                    blessings.Add(stageBlessing[134]); // Epic
                }
                else if (rarity == BlessingRarity.Legendary)
                {
                    blessings.Add(stageBlessing[135]); // Legendary
                }
            }
        }
        if (AbsoluteBlessing != -1)
        {
            blessings.Clear();
            for (int i = 0; i < 3; i++)
                blessings.Add(stageBlessing[AbsoluteBlessing]);
        }
        return blessings.ToArray();
    }
    public StageBlessing[] GetBlessingsToRarity(BlessingRarity[] rarity)
    {
        List<StageBlessing> blessings = new List<StageBlessing>();
        foreach (var blessing in stageBlessing.Values)
        {
            for (int i = 0; i < rarity.Length; i++)
            {
                if (blessing.Rarity == rarity[i] && blessing.CanUse() && !goldBlessingList.Contains(blessing.Id) )
                {
                    blessings.Add(blessing);
                }
            }
        }
        if (blessings.Count < 3)
        {
            for (int i = 0; i < 3 - blessings.Count; i++)
            {
                if (rarity[0] == BlessingRarity.Common)
                {
                    blessings.Add(stageBlessing[133]); // Common
                }
                else if (rarity[0] == BlessingRarity.Epic)
                {
                    blessings.Add(stageBlessing[134]); // Epic
                }
                else if (rarity[0] == BlessingRarity.Legendary)
                {
                    blessings.Add(stageBlessing[135]); // Legendary
                }
            }
        }
        
        if (AbsoluteBlessing != -1)
        {
            blessings.Clear();
            for(int i=0;i<3;i++)
            blessings.Add(stageBlessing[AbsoluteBlessing]);
        }
        return blessings.ToArray();
    }

    public int ResolveArtifactEquip(int id)
    {
        foreach(var bless in SelectBlendingList)
        {
            if(stageBlessing[bless] is IArtifactBlessing)
            {
                id = ((IArtifactBlessing)stageBlessing[bless]).ResolveArtifactEquip(id);
            }
        }
        return id;
    }
}
