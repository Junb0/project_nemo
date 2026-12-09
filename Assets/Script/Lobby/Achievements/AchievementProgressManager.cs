using System;
using System.Collections.Generic;
using UniRx;
using Zenject;

public class AchievementProgressManager : IInitializable, IDisposable
{
    private readonly AchievementManager _achievementManager;
    
    private SaveData _saveData;
    private CompositeDisposable _disposables = new();
    private Dictionary<int, IDisposable> _disposablesByGroup = new();

    public AchievementProgressManager(AchievementManager achievementManager, SaveDataManager saveDataManager)
    {
        _achievementManager = achievementManager;
        _saveData = saveDataManager.Get<SaveData>("achievement_progress_manager");
    }
    
    public void Initialize()
    {
        var groups = _achievementManager.GetGroups();
        
        foreach (var group in groups)
        {
            group.CurrentMission.SetProgressPublic(GetProgress(group.GroupId));
            SubscribeToMissionProgress(group);
            
            group.OnNewMissionStart.Subscribe(_ =>
            {
                group.CurrentMission.SetProgressPublic(GetProgress(group.GroupId));
                SubscribeToMissionProgress(group);
            }).AddTo(_disposables);
        }
    }
    
    private void SubscribeToMissionProgress(AchievementGroup group)
    {
        if (_disposablesByGroup.ContainsKey(group.GroupId))
        {
            _disposablesByGroup[group.GroupId]?.Dispose();
        }
        
        _disposablesByGroup[group.GroupId] = group.CurrentMission.Progress.Subscribe(p =>
        {
            if ((int) p > GetProgress(group.GroupId))
            {
                _saveData.progress[group.GroupId] = (int) p;
            }
            _saveData.progress[group.GroupId] = (int) p;
        });
    }
    
    private int GetProgress(int groupId)
    {
        return _saveData.progress.TryGetValue(groupId, out var progress) ? progress : 0;
    }

    public void Dispose()
    {
        _disposables?.Dispose();
    }
    
    [Serializable]
    public class SaveData
    {
        public Dictionary<int, int> progress = new();
    }
}