using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class InfinitieMainPage : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI difficultyNameText;
    [SerializeField] private TextMeshProUGUI currentWaveText;
    [SerializeField] private TextMeshProUGUI leftTimeText;
    [SerializeField] private Button challengeButton;
    // [SerializeField] private Button deckSettingButton;
    [SerializeField] private Button rankingButton;
    [SerializeField] private Transform rewardListContent;
    [SerializeField] private InfiniteRewardElement rewardElementPrefab;
    [SerializeField] private Button difficultySelectButton;

    private InfinitieModeSystem infinitieModeSystem;
    private PopupAgent popupAgent;
    [Inject] private InfinitieModeRankSystem infinitieModeRankSystem;
    private InfinitieModeSystem.InfiniteModeDifficulty selectedDifficulty;
    private List<InfiniteRewardElement> rewardElements = new List<InfiniteRewardElement>();

    public void Initialize(InfinitieModeSystem infinitieModeSystem, PopupAgent popupAgent, Action onDifficultySelectClick = null)
    {
        this.infinitieModeSystem = infinitieModeSystem;
        this.popupAgent = popupAgent;

        challengeButton.onClick.AddListener(OnClickChallenge);
        // deckSettingButton.onClick.AddListener(OnClickDeckSetting);
        rankingButton.onClick.AddListener(OnClickRanking);
        difficultySelectButton.onClick.AddListener(() => onDifficultySelectClick?.Invoke());
    }

    public void Show(InfinitieModeSystem.InfiniteModeDifficulty difficulty)
    {
        selectedDifficulty = difficulty;
        Refresh();
    }

    private void Refresh()
    {
        difficultyNameText.text = GetDifficultyName(selectedDifficulty);
        int maxWave = infinitieModeSystem.GetWeeklyMaxWave(selectedDifficulty);
        currentWaveText.text = string.Format("이번 주 최고 웨이브: {0}", maxWave);
        difficultySelectButton.interactable = !infinitieModeRankSystem.HasAnyRankRegisteredThisWeek();
        RefreshRewardList();
    }

    private void RefreshRewardList()
    {
        foreach (var element in rewardElements)
            Destroy(element.gameObject);
        rewardElements.Clear();

        var rewards = infinitieModeSystem.GetRewards(selectedDifficulty);
        int maxWave = infinitieModeSystem.GetWeeklyMaxWave(selectedDifficulty);

        foreach (var reward in rewards)
        {
            bool isClaimed = infinitieModeSystem.IsRewardClaimed(reward.id);
            bool isAvailable = maxWave >= reward.wave;
            var element = Instantiate(rewardElementPrefab, rewardListContent);
            element.Initialize(reward, isClaimed, isAvailable, () => OnClickClaimReward(reward.id));
            rewardElements.Add(element);
        }
    }

    private void OnClickChallenge()
    {
        if (!infinitieModeRankSystem.HasAnyRankRegisteredThisWeek())
        {
            popupAgent.ShowYesOrNo(
                "첫 도전 후에는 난이도 변경이 불가합니다. 진행하시겠습니까?",
                () => infinitieModeSystem.StartNewGame(selectedDifficulty),
                null
            );
        }
        else
        {
            infinitieModeSystem.StartNewGame(selectedDifficulty);
        }
    }

    // private void OnClickDeckSetting()
    // {
    //     popupAgent.PushPopup("Popup/Deck");
    // }

    public void OnClickRanking()
    {
        GetRankPopup();
    }

    private void OnClickClaimReward(int rewardId)
    {
        DoClaimReward(rewardId);
    }

    private void DoClaimReward(int rewardId)
    {
        ItemArgs reward = infinitieModeSystem.ClaimReward(selectedDifficulty, rewardId);
        if (reward != null)
        {
            var rewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            rewardPopup.SetReward(new List<ItemArgs>() { reward });
            RefreshRewardList();
        }
    }

    private string GetDifficultyName(InfinitieModeSystem.InfiniteModeDifficulty difficulty)
    {
        switch (difficulty)
        {
            case InfinitieModeSystem.InfiniteModeDifficulty.Easy:   return "쉬움";
            case InfinitieModeSystem.InfiniteModeDifficulty.Normal: return "보통";
            case InfinitieModeSystem.InfiniteModeDifficulty.Hard:   return "어려움";
            default: return "";
        }
    }

    public InfinityRankPopup GetRankPopup()
    {
        var popup = popupAgent.PushPopup("Popup/InfinityRank").GetComponent<InfinityRankPopup>();
        popup.SetInitialDifficulty(selectedDifficulty);
        return popup;
    }

    private void Update()
    {
        DateTime now = BackEndManager.Instance.GetCurrentServerTime();
        TimeSpan remaining = GetNextWeeklyReset(now) - now;
        if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero;
        leftTimeText.text = string.Format("{0:D2}:{1:D2}:{2:D2}:{3:D2}",
            remaining.Days, remaining.Hours, remaining.Minutes, remaining.Seconds);
    }

    private DateTime GetNextWeeklyReset(DateTime now)
    {
        int daysUntilMonday = ((int)DayOfWeek.Monday - (int)now.DayOfWeek + 7) % 7;
        DateTime candidate = now.Date.AddDays(daysUntilMonday).AddHours(Clock.RESET_TIME);
        if (candidate <= now)
            candidate = candidate.AddDays(7);
        return candidate;
    }
}
