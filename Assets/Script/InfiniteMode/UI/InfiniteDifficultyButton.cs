using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InfiniteDifficultyButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI unlockStageText;
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private TextMeshProUGUI difficultyNameText;
    [SerializeField] private string titleName;

    public UnityEvent<InfinitieModeSystem.InfiniteModeDifficulty> OnDifficultySelected =
        new UnityEvent<InfinitieModeSystem.InfiniteModeDifficulty>();

    private bool isUnlocked;

    public void Initialize(InfinitieModeSystem infinitieModeSystem, InfinitieModeSystem.InfiniteModeDifficulty difficulty)
    {
        isUnlocked = infinitieModeSystem.IsCanStartDifficulty(difficulty);
        lockIcon.SetActive(!isUnlocked);
        button.interactable = isUnlocked;

        if (difficulty == InfinitieModeSystem.InfiniteModeDifficulty.Easy)
        {
            unlockStageText.text = "항상 해금";
        }
        else
        {
            var (world, stage) = infinitieModeSystem.GetUnlockedDifficultyStage(difficulty);
            unlockStageText.text = string.Format("{0}-{1} 클리어", world, stage);
        }

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => OnDifficultySelected.Invoke(difficulty));

        difficultyNameText.text = titleName;
    }

    public void SetRewardLocked(bool locked)
    {
        button.interactable = isUnlocked && !locked;
    }
}
