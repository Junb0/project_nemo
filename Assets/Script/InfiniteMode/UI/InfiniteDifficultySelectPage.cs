using UniRx;
using UnityEngine;
using Zenject;

public class InfiniteDifficultySelectPage : MonoBehaviour
{
    [SerializeField] private InfiniteDifficultyButton easyButton;
    [SerializeField] private InfiniteDifficultyButton normalButton;
    [SerializeField] private InfiniteDifficultyButton hardButton;

    public Subject<InfinitieModeSystem.InfiniteModeDifficulty> OnDifficultySelected
        = new Subject<InfinitieModeSystem.InfiniteModeDifficulty>();

    private InfinitieModeSystem infinitieModeSystem;
    [Inject] private InfinitieModeRankSystem infinitieModeRankSystem;

    public void Initialize(InfinitieModeSystem infinitieModeSystem)
    {
        this.infinitieModeSystem = infinitieModeSystem;
        easyButton.Initialize(infinitieModeSystem, InfinitieModeSystem.InfiniteModeDifficulty.Easy);
        normalButton.Initialize(infinitieModeSystem, InfinitieModeSystem.InfiniteModeDifficulty.Normal);
        hardButton.Initialize(infinitieModeSystem, InfinitieModeSystem.InfiniteModeDifficulty.Hard);

        easyButton.OnDifficultySelected.AddListener(d => OnDifficultySelected.OnNext(d));
        normalButton.OnDifficultySelected.AddListener(d => OnDifficultySelected.OnNext(d));
        hardButton.OnDifficultySelected.AddListener(d => OnDifficultySelected.OnNext(d));
    }

    public void Refresh()
    {
        bool rewardLocked = infinitieModeRankSystem.HasAnyRankRegisteredThisWeek();
        easyButton.SetRewardLocked(rewardLocked);
        normalButton.SetRewardLocked(rewardLocked);
        hardButton.SetRewardLocked(rewardLocked);
    }
}
