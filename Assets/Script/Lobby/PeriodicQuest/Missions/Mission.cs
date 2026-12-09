using System;
using System.Collections.Generic;
using System.Numerics;
using CodeStage.AntiCheat.ObscuredTypes;
using UniRx;

public abstract class Mission
{
    public MissionType Type => _missionData.type;
    public int var => _missionData.var;
    public int Id => _missionData.id;
    public BigInteger Objective => _missionData.objective;
    public List<ItemArgs> Rewards => _missionData.rewards;
    public IReadOnlyReactiveProperty<ObscuredBigInteger> Progress => _saveData.progress;
    public bool IsRewardsClaimed => _saveData.isRewardsClaimed;
    public bool IsCompleted => Progress.Value >= Objective;
    public bool IsRewardsClaimable => IsCompleted && !IsRewardsClaimed;
    public string RedDotPath { get; private set; }

    private bool _isDisposed;
    protected CompositeDisposable _disposables = new CompositeDisposable();
    private ItemsDB _itemDB;
    private readonly SaveData _saveData;
    protected readonly MissionData _missionData;
    private readonly string _descriptionKey;

    public Subject<Mission> OnMissionComplete { get; } = new Subject<Mission>();

    protected Mission(MissionData missionData, SaveData saveData = null)
    {
        _itemDB = DatabaseCenter.Get<ItemsDB>();
        _missionData = missionData;
        _saveData = saveData ?? new SaveData();
    }

    public virtual void Start() { }

    public virtual string GetDescription()
    {
        
        return _missionData.type.ToString();
        // List<TextTableV2.Param> parameters = new List<TextTableV2.Param>
        // {
        //     new TextTableV2.Param("objective", Objective.ToString()),
        //     new TextTableV2.Param("var", var.ToString())
        // };
        // if(TextTableV2.Exists("Quest", "Type/" + _missionData.type.ToString()))
        //     return TextTableV2.Get("Quest", "Type/" + _missionData.type.ToString(), parameters.ToArray());
        // else
        //     return TextTableV2.Get("NewUserEvent", "Type/" + _missionData.type.ToString(), parameters.ToArray());
    }

    public virtual string GetProgressString()
    {
        return $"{Progress.Value}/{Objective}";
    }

    public virtual string GetMissionPage()
    {
        return "Lobby_Main";
    }

    protected void AddProgress(BigInteger progress)
    {
        SetProgress(_saveData.progress.Value + (ObscuredBigInteger)progress);
    }

    protected virtual void SetProgress(BigInteger progress)
    {
        // _saveData.progress.Value = progress > Objective ? Objective : progress;
        _saveData.progress.Value = progress;
        UpdateRedDot();
        OnMissionComplete.OnNext(this);
    }
    public void SetProgressPublic(BigInteger progress)
    {
        SetProgress(progress);
        Start();
    }

    public List<ItemArgs> Claim()
    {
        List<ItemArgs> result = new List<ItemArgs>();
        if(Rewards != null)
            _itemDB.AddItem(Rewards);
        _saveData.isRewardsClaimed = true;
        Dispose();
        UpdateRedDot();

        if(Rewards != null)
            result.AddRange(Rewards);
        OnMissionComplete.OnNext(this);
        
        return result;
    }

    public void Dispose()
    {
        if (_isDisposed) return;

        _isDisposed = true;
        _saveData.progress.Dispose();
        if (!string.IsNullOrEmpty(RedDotPath))
        {
            RedDotController.DisableRedDot(RedDotPath);
        } 
        if(_disposables != null)
            _disposables.Dispose();
        
        OnDispose();
    }

    protected virtual void OnDispose() { }
    
    public T GetExtendedData<T>() where T : IExtendedMissionData
    {
        return _missionData.GetExtendedData<T>();
    }
    
    public void LinkRedDot(string path)
    {
        RedDotPath = path;
        UpdateRedDot();
    }
    
    private void UpdateRedDot()
    {
        if (string.IsNullOrEmpty(RedDotPath)) return;
        // RedDot.SetNotified(RedDotPath, IsRewardsClaimable && !IsRewardsClaimed);

        if(IsRewardsClaimable && !IsRewardsClaimed)
        {
            RedDotController.ActiveRedDot(RedDotPath);
        }
        else
        {
            RedDotController.DisableRedDot(RedDotPath);
        }
    }

    public class SaveData
    {
        public ObscuredBool isRewardsClaimed;
        public ReactiveProperty<ObscuredBigInteger> progress = new();
    }
}