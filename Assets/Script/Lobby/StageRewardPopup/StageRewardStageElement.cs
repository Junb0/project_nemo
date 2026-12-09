using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class StageRewardStageElement : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI stageText;
    [SerializeField] private StageProgressRewardGroup stageProgressRewardGroup;
    private StageProgressRewardSystem stageProgressRewardSystem;
    [SerializeField] private Image progressImage;
    [SerializeField] private Image arrowImage;
    [SerializeField] private Button moveButton;

    private int world;
    private int stage;

    public Subject<(int world, int stage)> OnClickStage = new Subject<(int world, int stage)>();

    public void SetStageProgressRewardSystem(StageProgressRewardSystem stageProgressRewardSystem)
    {
        this.stageProgressRewardSystem = stageProgressRewardSystem;
        stageProgressRewardGroup.SetStageProgressRewardSystem(stageProgressRewardSystem);
    }

    public void SetStage(int world, int stage, float progress, bool isActiveMoveButton)
    {
        this.world = world;
        this.stage = stage;
        stageText.text = $"{stage}";
        stageProgressRewardGroup.SetStageProgressRewardGroup(world, stage);
        progressImage.fillAmount = progress;
        float width = progressImage.rectTransform.rect.width;
        arrowImage.rectTransform.anchoredPosition = new Vector3(width * progress, 0, 0);
        arrowImage.gameObject.SetActive(progress > 0);

        moveButton.gameObject.SetActive(isActiveMoveButton);
    }

    public void OnClickStageButton()
    {
        OnClickStage.OnNext((world, stage));
    }
}
