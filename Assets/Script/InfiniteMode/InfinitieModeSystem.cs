using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UnityEngine.SceneManagement;
public class InfinitieModeSystem
{
    public enum InfiniteModeDifficulty
    {
        Easy,
        Normal,
        Hard
    }
    [Inject] private SceneLoadingSystem sceneLoadingSystem;

    [System.Serializable]
    public class SaveData
    {
        public int wave;
        public int score;
        public InfiniteModeDifficulty difficulty;
    }

    [System.Serializable]
    public class RewardData
    {
        [CSVColumn] public int id;
        [CSVColumn] public int wave;
        [CSVColumn] public int item_id;
        [CSVColumn] public int item_count;
    }

    [System.Serializable]
    public class WeeklyRewardSaveData
    {
        public Dictionary<InfiniteModeDifficulty, int> weeklyMaxWave = new Dictionary<InfiniteModeDifficulty, int>();
        public List<int> claimedRewardIds = new List<int>();
        public bool hasSelectedDifficulty = false;
        public InfiniteModeDifficulty selectedDifficulty = InfiniteModeDifficulty.Easy;
    }

    public event Action<InfiniteModeDifficulty, int, int> ScoreChanged;
    public event Action WeeklyResetSignal;

    private SaveData saveData;
    private WeeklyRewardSaveData weeklyRewardSaveData;
    private Dictionary<InfiniteModeDifficulty, List<RewardData>> rewardDataByDifficulty
        = new Dictionary<InfiniteModeDifficulty, List<RewardData>>();
        
    public static InfinitieModeSystem Instance;
    public InfinitieModeSystem(PeriodicResetHandler periodicResetHandler)
    {
        Instance = this;
        saveData = SaveDataManager.Instance.Get<SaveData>("InfiniteModeSaveData");
        weeklyRewardSaveData = SaveDataManager.Instance.Get<WeeklyRewardSaveData>("InfiniteModeWeeklyReward");

        foreach (InfiniteModeDifficulty diff in Enum.GetValues(typeof(InfiniteModeDifficulty)))
        {
            if (!weeklyRewardSaveData.weeklyMaxWave.ContainsKey(diff))
                weeklyRewardSaveData.weeklyMaxWave[diff] = 0;
        }

        rewardDataByDifficulty[InfiniteModeDifficulty.Easy] =
            TableManager.Get<RewardData>("Table/InfinitieMode/infinite_mode_reward_easy");
        rewardDataByDifficulty[InfiniteModeDifficulty.Normal] =
            TableManager.Get<RewardData>("Table/InfinitieMode/infinite_mode_reward_normal");
        rewardDataByDifficulty[InfiniteModeDifficulty.Hard] =
            TableManager.Get<RewardData>("Table/InfinitieMode/infinite_mode_reward_hard");

        periodicResetHandler.AddResetCallback(ResetPeriod.Weekly, "InfiniteModeWeeklyReset", HandleWeeklyReset);
    }

    private void HandleWeeklyReset()
    {
        foreach (InfiniteModeDifficulty diff in Enum.GetValues(typeof(InfiniteModeDifficulty)))
        {
            weeklyRewardSaveData.weeklyMaxWave[diff] = 0;
        }
        weeklyRewardSaveData.claimedRewardIds.Clear();
        weeklyRewardSaveData.hasSelectedDifficulty = false;
        WeeklyResetSignal?.Invoke();
    }

    public void SelectDifficulty(InfiniteModeDifficulty difficulty)
    {
        weeklyRewardSaveData.hasSelectedDifficulty = true;
        weeklyRewardSaveData.selectedDifficulty = difficulty;
    }

    public bool HasSelectedDifficulty() => weeklyRewardSaveData.hasSelectedDifficulty;

    public InfiniteModeDifficulty GetSelectedWeeklyDifficulty() => weeklyRewardSaveData.selectedDifficulty;

    public void StartNewGame(InfiniteModeDifficulty difficulty)
    {
        if(!IsCanStartDifficulty(difficulty))
            return;

        saveData.wave = 0;
        saveData.score = 0;
        saveData.difficulty = difficulty;

        int stage = 0;
        int world = 0;

        
        if(difficulty == InfiniteModeDifficulty.Easy)
        {
            stage = 10;
            world = 1;
        }
        else if(difficulty == InfiniteModeDifficulty.Normal)
        {
            stage = 15;
            world = 2;
        }
        else if(difficulty == InfiniteModeDifficulty.Hard)
        {
            stage = 50;
            world = 3;
        }
        NormalStageSystem.stageInfo.isHardMode = false;
        DisplayStageInformation.StagePopupInfo stagePopupInfo = new DisplayStageInformation.StagePopupInfo()
        {
            world = world,
            stage = stage,
            infoString = $"{world}-{stage}",
            stageDB = DatabaseCenter.Get<StageDB>(),
            stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>(),
            costId = 16
        };

        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        if(userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType()).nemoPosition.Count == 0)
        {
            return;
        }
        
        NormalStageSystem.STAGE_TYPE = StageType.INFINITY_STAGE;
        NormalStageSystem.STAGE_KEY = stagePopupInfo.infoString;
        
        StageFlowController.SetStageKey(stagePopupInfo.infoString, stagePopupInfo.world, stagePopupInfo.stage, stagePopupInfo.infoString, new StageFlowData()
        {
            stageInfoDatabase = stagePopupInfo.stageInfoDatabase,
            targetStageDB = stagePopupInfo.stageDB
        });

        if(sceneLoadingSystem == null)
        {
            SceneManager.UnloadSceneAsync(2);
            SceneManager.LoadScene(3, LoadSceneMode.Additive);
        }
        else
        {
            sceneLoadingSystem.StartLoad(2, 3);
        }
    }

    public void SetScore(int wave, int score)
    {
        saveData.wave = wave;
        saveData.score = score;

        InfiniteModeDifficulty difficulty = saveData.difficulty;
        if (wave > weeklyRewardSaveData.weeklyMaxWave[difficulty])
            weeklyRewardSaveData.weeklyMaxWave[difficulty] = wave;

        ScoreChanged?.Invoke(difficulty, wave, score);
    }

    public int GetWeeklyMaxWave(InfiniteModeDifficulty difficulty)
    {
        return weeklyRewardSaveData.weeklyMaxWave.TryGetValue(difficulty, out int wave) ? wave : 0;
    }

    public List<RewardData> GetRewards(InfiniteModeDifficulty difficulty)
    {
        return rewardDataByDifficulty.TryGetValue(difficulty, out var list) ? list : new List<RewardData>();
    }

    public bool IsRewardClaimed(int rewardId)
    {
        return weeklyRewardSaveData.claimedRewardIds.Contains(rewardId);
    }

    public bool HasAnyClaimedRewardThisWeek()
    {
        return weeklyRewardSaveData.claimedRewardIds.Count > 0;
    }

    public bool IsRewardAvailable(InfiniteModeDifficulty difficulty, int rewardId)
    {
        var reward = GetRewards(difficulty).Find(r => r.id == rewardId);
        if (reward == null) return false;
        return GetWeeklyMaxWave(difficulty) >= reward.wave;
    }

    public ItemArgs ClaimReward(InfiniteModeDifficulty difficulty, int rewardId)
    {
        if (IsRewardClaimed(rewardId)) return null;
        if (!IsRewardAvailable(difficulty, rewardId)) return null;

        var reward = GetRewards(difficulty).Find(r => r.id == rewardId);
        if (reward == null) return null;

        DatabaseCenter.Get<ItemsDB>().AddItem(reward.item_id, reward.item_count);
        weeklyRewardSaveData.claimedRewardIds.Add(rewardId);
        return new ItemArgs(reward.item_id, reward.item_count);
    }

    public (int world, int stage) GetUnlockedDifficultyStage(InfiniteModeDifficulty difficulty)
    {
        switch (difficulty)
        {
            case InfiniteModeDifficulty.Easy:
                return (1, 10);
            case InfiniteModeDifficulty.Normal:
                return (2, 15);
            case InfiniteModeDifficulty.Hard:
                return (3, 50);
            default:
                return (0, 0);
        }
    }

    public bool IsCanStartDifficulty(InfiniteModeDifficulty difficulty)
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        var lastClearedStage = stageDB.GetLastClearWorldAndStage();

        if (difficulty == InfiniteModeDifficulty.Easy)
            return true;

        if (difficulty == InfiniteModeDifficulty.Normal)
        {
            var (requiredWorld, requiredStage) = GetUnlockedDifficultyStage(difficulty);
            return lastClearedStage.Item1 > requiredWorld || (lastClearedStage.Item1 == requiredWorld && lastClearedStage.Item2 >= requiredStage);
        }

        if (difficulty == InfiniteModeDifficulty.Hard)
        {
            var (requiredWorld, requiredStage) = GetUnlockedDifficultyStage(difficulty);
            return lastClearedStage.Item1 > requiredWorld || (lastClearedStage.Item1 == requiredWorld && lastClearedStage.Item2 >= requiredStage);
        }
        return false;
    }
}
