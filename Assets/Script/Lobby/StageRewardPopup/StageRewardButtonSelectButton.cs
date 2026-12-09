using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class StageRewardButtonSelectButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI worldText;
    [SerializeField] private Button selectButton;
    public Button SelectButton => selectButton;

    [SerializeField] private Image currentImage;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite hardSprite;

    public void SetWorld(int world, int clearCount, int totalCount)
    {
        worldText.text = $"월드 {world}\n({clearCount}/{totalCount})";
    }

    public void SetSelected(bool isSelected, bool isHardMode)
    {
        currentImage.sprite = isHardMode ? hardSprite : normalSprite;
        currentImage.SetNativeSize();
        currentImage.gameObject.SetActive(isSelected);
    }
}
