using System;
using System.Collections.Generic;
using System.Linq;
using CodeStage.AntiCheat.ObscuredTypes;
using UniRx;

public class Pass
{
    public IReadOnlyList<PassNode> Nodes => _nodes;
    public int CurrentLevel  => (_saveData.exp / _passLevelUnit) + 1;
    public int MaxLevel => _nodes[^1].PassLevel;
    public int MaxExp => (MaxLevel - 1) * _passLevelUnit;
    public int CurrentLevelExp => _saveData.exp % _passLevelUnit;
    public int ExpRequirement => _passLevelUnit;
    public string RedDotPath { get; private set; }
        
    public bool IsAdvancedActivated => _saveData.isAdvancedActivated;
    public bool IsPremiumActivated => _saveData.isPremiumActivated;
    
    public IObservable<Unit> OnExpSet => _onExpSet;
    private readonly Subject<Unit> _onExpSet = new();
    
    public IObservable<Unit> OnPassUpdated => _onPassUpdated;
    private readonly Subject<Unit> _onPassUpdated = new();
    
    public readonly int Id;
    private readonly int _passLevelUnit;
    private readonly List<PassNode> _nodes;
    private readonly SaveData _saveData;

    public Subject<Unit> OnActivatePremium = new Subject<Unit>();
    public Subject<Unit> OnActivateAdvanced = new Subject<Unit>();

    private Pass(int id, int passLevelUnit, List<PassNode> nodes, SaveData saveData)
    {
        _passLevelUnit = passLevelUnit;
        _nodes = nodes;
        _nodes.Sort((a, b) => a.PassLevel.CompareTo(b.PassLevel));
        _saveData = saveData;
        
        RefreshNodes();
    }

    private void RefreshNodes()
    {
        foreach (var node in _nodes)
        {
            node.IsAdvancedActivated = _saveData.isAdvancedActivated;
            node.IsPremiumActivated = _saveData.isPremiumActivated;
            
            if (CurrentLevel < node.PassLevel)
            {
                node.FreeRewardState = PassNode.State.Locked;
                node.AdvancedRewardState = PassNode.State.Locked;
                node.PremiumRewardState = PassNode.State.Locked;
            }
            else
            {
                node.FreeRewardState = node.PassLevel > _saveData.claimedFreeRewardLevel ? PassNode.State.Claimable : PassNode.State.Claimed;
                node.AdvancedRewardState = node.PassLevel > _saveData.claimedAdvancedRewardLevel ? PassNode.State.Claimable : PassNode.State.Claimed;
                node.PremiumRewardState = node.PassLevel > _saveData.claimedPremiumRewardLevel ? PassNode.State.Claimable : PassNode.State.Claimed;
            }
        }

        if (!string.IsNullOrEmpty(RedDotPath))
        {
            UpdateRedDot();
        }
        
        _onPassUpdated.OnNext(Unit.Default);
    }
    
    public List<ItemArgs> ClaimFreeRewards()
    {
        List<ItemArgs> rewards = ClaimRewards(CurrentLevel, ref _saveData.claimedFreeRewardLevel, n => n.FreeReward, 1);
        return rewards;
    }

    public List<ItemArgs> ClaimFreeRewards(PassNode node)
    {
        List<ItemArgs> rewards = ClaimRewards(node.PassLevel, ref _saveData.claimedFreeRewardLevel, n => n.FreeReward, 1);
        return rewards;
    }

    private List<ItemArgs> ClaimRewards(int maxLevel, ref ObscuredInt savedLevel, Func<PassNode, ItemArgs> rewardGetter, int line)
    {
        var rewards = new List<ItemArgs>();
        for (var i = 0; i < _nodes.Count; i++)
        {
            if(_nodes[i].PassLevel <= savedLevel) continue;
            if(_nodes[i].PassLevel > maxLevel) break;
            
            rewards.Add(rewardGetter(_nodes[i]));
        }
        // rewards = _propertyManager.Obtain(rewards, playerAction);
        DatabaseCenter.Get<ItemsDB>().AddItem(rewards);
        savedLevel = maxLevel;
        
        RefreshNodes();
        return rewards;
    }

    public List<ItemArgs> ClaimAdvancedRewards()
    {
        if (!_saveData.isAdvancedActivated) return new List<ItemArgs>();
        List<ItemArgs> rewards = ClaimRewards(CurrentLevel, ref _saveData.claimedAdvancedRewardLevel, n => n.AdvancedReward, 2);
        return rewards;
    }

    public List<ItemArgs> ClaimAdvancedRewards(PassNode passNode)
    {
        if (!_saveData.isAdvancedActivated) return new List<ItemArgs>();

        List<ItemArgs> rewards = ClaimRewards(passNode.PassLevel, ref _saveData.claimedAdvancedRewardLevel, n => n.AdvancedReward, 2);
        return rewards;
    }

    public List<ItemArgs> ClaimPremiumRewards()
    {
        if (!_saveData.isPremiumActivated) return new List<ItemArgs>();
        List<ItemArgs> rewards = ClaimRewards(CurrentLevel, ref _saveData.claimedPremiumRewardLevel, n => n.PremiumReward, 3);
        return rewards;
    }

    public List<ItemArgs> ClaimPremiumRewards(PassNode passNode)
    {
        if(!_saveData.isPremiumActivated) return new List<ItemArgs>();

        List<ItemArgs> rewards = ClaimRewards(passNode.PassLevel, ref _saveData.claimedPremiumRewardLevel, n => n.PremiumReward, 3);
        return rewards;
    }
    
    public void ActivateAdvanced()
    {
        _saveData.isAdvancedActivated = true;
        RefreshNodes();

        OnActivateAdvanced.OnNext(Unit.Default);
    }
    
    public void ActivatePremium()
    {
        _saveData.isPremiumActivated = true;
        RefreshNodes();

        OnActivatePremium.OnNext(Unit.Default);
    }
    
    public void SetLevel(int level)
    {
        SetExp((level - 1) * _passLevelUnit);
    }

    public void AddExp(int exp)
    {
        SetExp(_saveData.exp + exp);
    }

    public void SetExp(int exp)
    {
        var lastLevel = CurrentLevel;
        _saveData.exp = exp;
        if (_saveData.exp >= MaxExp) _saveData.exp = MaxExp;
        _onExpSet.OnNext(Unit.Default);
        if (CurrentLevel != lastLevel) RefreshNodes();
    }

    public void LinkRedDot(string path)
    {
        RedDotPath = path;

        foreach (var node in _nodes)
        {
            node.LinkRedDot($"{RedDotPath}/{node.PassLevel}");
        }

        UpdateRedDot();
    }

    private void UpdateRedDot()
    {
        foreach (var node in _nodes)
        {
            node.UpdateRedDot();
        }
    }

    [System.Serializable]
    public class SaveData
    {
        public ObscuredInt exp;
        public ObscuredInt claimedFreeRewardLevel;
        public ObscuredInt claimedAdvancedRewardLevel;
        public ObscuredInt claimedPremiumRewardLevel;
        
        public ObscuredBool isAdvancedActivated;
        public ObscuredBool isPremiumActivated;
    }

    public class Factory
    {
        
        public Factory()
        {
        }
        
        public Pass Create(int id, int passLevelUnit, List<PassNode> nodes, SaveData saveData)
        {
            return new Pass(id, passLevelUnit, nodes, saveData);
        }
    }
}
