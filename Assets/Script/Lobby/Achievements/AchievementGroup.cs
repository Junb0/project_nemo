using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using UniRx;

public class AchievementGroup : IDisposable
{
    public int GroupId => _groupId;
    public Mission CurrentMission => _currentMission;
    public bool IsCompleted => _saveData.index == _achievementDatas.Count - 1 && _currentMission.IsRewardsClaimed;
    
    private readonly int _groupId;
    private readonly List<AchievementData> _achievementDatas;

    private readonly SaveData _saveData;
    private readonly MissionFactory _missionFactory;
    private Mission _currentMission;

    public Subject<Mission> OnChangeMission { get; } = new Subject<Mission>();
    public IObservable<Unit> OnNewMissionStart => _onNewMissionStart;
    private readonly Subject<Unit> _onNewMissionStart = new();

    private CompositeDisposable _disposable = new CompositeDisposable();

    public AchievementGroup(int groupId, List<AchievementData> achievementDatas, SaveData saveData, 
        MissionFactory missionFactory)
    {
        _groupId = groupId;
        _achievementDatas = achievementDatas;
        _saveData = saveData;
        _missionFactory = missionFactory;

        // AchievementGroup이 완료됐었으나 새로운 업적이 추가된 경우, 세이브데이터를 바꿔서 추가된 업적을 시작해줌
        if (_saveData.index < _achievementDatas.Count - 1 && _saveData.mission.isRewardsClaimed)
        {
            _saveData.index++;
            _saveData.mission = null;
        }

        StartCurrentMission();
    }

    private void StartCurrentMission()
    {
        _disposable.Clear();
        _currentMission = _missionFactory.Create(_achievementDatas[_saveData.index].MissionData, _saveData.mission);

        _currentMission.Start();
        _disposable.Add(_currentMission.Progress.Subscribe(v =>
        {
            RestoreRedDot();
        }));
        RestoreRedDot();
        
        OnChangeMission.OnNext(_currentMission);
        
        // if(_currentMission.IsRewardsClaimed)
        // {
        //     if(_saveData.index < _achievementDatas.Count - 1)
        //     {
        //         _saveData.index++;
        //         _saveData.mission = null;
        //         _currentMission?.Dispose();
        //         StartCurrentMission();
        //     }
        // }
    }

    public void RestoreRedDot()
    {
        if(_currentMission != null)
        {
            string redDotPath = $"PeriodicQuest/Achievement/{_groupId}";
            
            if(_currentMission.IsRewardsClaimable)
            {
                RedDotController.ActiveRedDot(redDotPath);
            }
            else
            {
                RedDotController.DisableRedDot(redDotPath);
            }
        }
    }

    public List<ItemArgs> Complete()
    {
        List<ItemArgs> properties = new List<ItemArgs>();
        if (CurrentMission.IsRewardsClaimable)
        {
            properties = CurrentMission.Claim();
            if(_saveData.index < _achievementDatas.Count - 1)
            {
                _saveData.index++;
                _saveData.mission = null;
                // _currentMission?.Dispose();
                StartCurrentMission();
                
                _onNewMissionStart.OnNext(Unit.Default);
            }   
        }
        RestoreRedDot();

        return properties;
    }

    public void Dispose()
    {
        _currentMission?.Dispose();
    }

    public class SaveData
    {
        public ObscuredInt index;
        public Mission.SaveData mission;
    }
}