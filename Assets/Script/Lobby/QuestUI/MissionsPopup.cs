using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using UniRx;
using TMPro;

public class MissionsPopup : MonoBehaviour
{
    public enum MissionType
    {
        Daily,
        Weekly,
        Monthly,
        Achievements
    }

    [Serializable]
    private struct MissionTabButton
    {
        public MissionType missionType;
        public Button button;
    }
    
    [Inject(Id = ResetPeriod.Daily)] private PeriodicQuest _dailyQuest;
    [Inject(Id = ResetPeriod.Weekly)] private PeriodicQuest _weeklyQuest;
    [Inject(Id = ResetPeriod.Monthly)] private PeriodicQuest _monthlyQuest;

    
    [Inject] private PeriodicResetHandler _periodicResetHandler;
    [Inject] private AchievementManager _achievementManager;
    public AchievementManager AchievementManager => _achievementManager;

    [Inject] private PopupAgent _popupAgent;

    [SerializeField] private MissionRewardDisplay rewardDisplay;
    
    [SerializeField] private GameObject missionsGroup;
    [SerializeField] private GameObject achievementsGroup;
    
    [SerializeField] private RectTransform missionContent;
    [SerializeField] private RectTransform achievementContent;
    
    [SerializeField] private MissionComponent componentPrefab;
    [SerializeField] private List<MissionTabButton> tabButtons;
    [SerializeField] private TextMeshProUGUI remainingTimeText;
    
    private MissionType _currentMissionType;
    public MissionType CurrentMissionType => _currentMissionType;

    public Subject<MissionType> OnChangeMissionType { get; } = new Subject<MissionType>();

    private readonly Dictionary<ResetPeriod, PeriodicQuest> _periodicQuests = new();
    public IReadOnlyDictionary<ResetPeriod, PeriodicQuest> PeriodicQuests => _periodicQuests;
    private readonly Dictionary<MissionType, List<MissionComponent>> _missionComponents = new();
    public IReadOnlyDictionary<MissionType, List<MissionComponent>> MissionComponents => _missionComponents;

    private CompositeDisposable _disposables = new CompositeDisposable();

    private bool _isClosed = true;

    private void Awake()
    {
        _periodicQuests[ResetPeriod.Daily] = _dailyQuest;
        _periodicQuests[ResetPeriod.Weekly] = _weeklyQuest;
        _periodicQuests[ResetPeriod.Monthly] = _monthlyQuest;

        for (int i = 0; i < tabButtons.Count; i++)
        {
            var missionType = tabButtons[i].missionType;
            var button = tabButtons[i].button;
            
            button.onClick.AddListener(() =>
            {
                switch (missionType)
                {
                    case MissionType.Daily:
                        SelectDailyMissions();
                        break;
                    case MissionType.Weekly:
                        SelectWeeklyMissions();
                        break;
                    case MissionType.Monthly:
                        SelectMonthlyMissions();
                        break;
                    case MissionType.Achievements:
                        SelectAchievements();
                        break;
                }
            });
        }
    }

    public void OnEnable()
    {
        Open();
    }

    public void Open()
    {
        SelectDailyMissions();
        UpdateSort();
    }

    private void SelectDailyMissions()
    {
        _currentMissionType = MissionType.Daily;
        rewardDisplay.SetRewards(ResetPeriod.Daily);
        
        missionsGroup.SetActive(true);
        achievementsGroup.SetActive(false);
        
        ShowMissions();
        UpdateTabButtons();
    }
    
    private void SelectWeeklyMissions()
    {
        _currentMissionType = MissionType.Weekly;
        rewardDisplay.SetRewards(ResetPeriod.Weekly);
        
        missionsGroup.SetActive(true);
        achievementsGroup.SetActive(false);
        
        ShowMissions();
        UpdateTabButtons();
    }

    private void SelectMonthlyMissions()
    {
        _currentMissionType = MissionType.Monthly;
        rewardDisplay.SetRewards(ResetPeriod.Monthly);
        
        missionsGroup.SetActive(true);
        achievementsGroup.SetActive(false);
        
        ShowMissions();
        UpdateTabButtons();
    }
    
    private void SelectAchievements()
    {
        _currentMissionType = MissionType.Achievements;
        
        missionsGroup.SetActive(false);
        achievementsGroup.SetActive(true);
        
        ShowMissions();
        UpdateTabButtons();
    }

    private void ShowMissions()
    {
        InitializeMissions();
        
        foreach (var missionComponent in _missionComponents)
        {
            bool isCurrentType = missionComponent.Key == _currentMissionType;
            
            foreach (var component in missionComponent.Value)
            {
                component.gameObject.SetActive(isCurrentType);
            }
        }

        OnChangeMissionType.OnNext(_currentMissionType);
    }

    private void InitializeMissions()
    {
        if (_missionComponents.ContainsKey(_currentMissionType)) return;

        _disposables.Clear();
        
        _missionComponents[_currentMissionType] = new List<MissionComponent>();
        if (_currentMissionType == MissionType.Achievements)
        {
            foreach (AchievementGroup group in _achievementManager.GetGroups())
            {
                var missionComponent = Instantiate(componentPrefab, achievementContent);
                _disposables.Add(group.OnChangeMission.Subscribe(mission =>
                {
                    missionComponent.Initialize(mission, null, null, group, MissionType.Achievements, _popupAgent);
                
                    UpdateSort();    
                }).AddTo(this));
                missionComponent.Initialize(group.CurrentMission, null, null, group, MissionType.Achievements, _popupAgent);
                    
                _missionComponents[_currentMissionType].Add(missionComponent);
                
                if(group.CurrentMission.IsRewardsClaimable)
                {
                    missionComponent.transform.SetAsFirstSibling();
                }
                else if(group.CurrentMission.IsCompleted)
                {
                    missionComponent.transform.SetAsLastSibling();
                }
            }
        }
        else
        {
            var periodicQuest = _periodicQuests[ResetPeriod.Daily];
            
            switch (_currentMissionType)
            {
                case MissionType.Daily:
                    periodicQuest = _periodicQuests[ResetPeriod.Daily];
                    break;
                case MissionType.Weekly:
                    periodicQuest = _periodicQuests[ResetPeriod.Weekly];
                    break;
                case MissionType.Monthly:
                    periodicQuest = _periodicQuests[ResetPeriod.Monthly];
                    break;
            }

            foreach (PeriodicMission periodicMission in periodicQuest.PeriodicMissions)
            {
                var missionComponent = Instantiate(componentPrefab, missionContent);
                missionComponent.Initialize(periodicMission.Mission, periodicQuest, periodicMission, null, _currentMissionType, _popupAgent);
                    
                _missionComponents[_currentMissionType].Add(missionComponent);

                _disposables.Add(periodicMission.Mission.ObserveEveryValueChanged(mission => mission.IsRewardsClaimable)
                    .Subscribe(_ => UpdateSort()).AddTo(this));
            }
        }
        UpdateSort();
    }

    public void UpdateSort()
    {
        foreach (var missionComponent in _missionComponents[_currentMissionType])
        {
            if(missionComponent.Mission.IsRewardsClaimable)
            {
                missionComponent.transform.SetAsFirstSibling();
            }
            else if(missionComponent.Mission.IsCompleted)
            {
                missionComponent.transform.SetAsLastSibling();
            }
        }
    }

    private void UpdateTabButtons()
    {
        foreach (var tabButton in tabButtons)
        {
            tabButton.button.interactable = tabButton.missionType != _currentMissionType;
        }
    }
    
    public void CloseByDim()
    {
        // CloseView();
    }
    private void Update()
    {
        // if (!_isOpen) return;
        if (_currentMissionType == MissionType.Achievements) return;

        ResetPeriod resetPeriod;

        switch (_currentMissionType)
        {
            case MissionType.Daily:
                resetPeriod = ResetPeriod.Daily;
                break;
            case MissionType.Weekly:
                resetPeriod = ResetPeriod.Weekly;
                break;
            case MissionType.Monthly:
                resetPeriod = ResetPeriod.Monthly;
                break;
            default:
                return;
        }
        
        TimeSpan remainingTime = _periodicResetHandler.GetRemainingTime(resetPeriod);
        int day = remainingTime.Days;
        int hours = remainingTime.Hours;
        int minutes = remainingTime.Minutes;
        int seconds = remainingTime.Seconds;
        remainingTimeText.text = $"{day:D2}:{hours:D2}:{minutes:D2}:{seconds:D2}";
    }
}