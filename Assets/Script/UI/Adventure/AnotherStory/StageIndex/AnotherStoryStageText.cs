using UnityEngine;
using TMPro;

public class AnotherStoryStageText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI stageText;
    [SerializeField] private TextMeshProUGUI clearText;
    [SerializeField] private GameObject lockObject;

    public void SetText(int stage, bool isCleared, bool isLocked)
    {
        stageText.text = $"STAGE {stage}";
        clearText.gameObject.SetActive(isCleared);
        lockObject.SetActive(isLocked);
    }
}
