using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GuaidMissionDayButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dayText;
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private Button button;

    [SerializeField] private RedDot redDotUI;

    public Button Button => button;

    private bool isLocked = false;

    public void SetDay(int day)
    {
        dayText.text = $"{day}일";

        redDotUI.SetPath(GuaidMissionSystem.RED_DOT_KEY + $"Day{day}");
    }    

    public void SetLock(bool isLocked)
    {
        this.isLocked = isLocked;
        lockIcon.SetActive(isLocked);
        button.interactable = !isLocked;
    }

    public void SetInteractable(bool interactable)
    {
        if (!isLocked)
        {
            button.interactable = interactable;
        }
        else
        {
            button.interactable = false;
        }
    }
}
