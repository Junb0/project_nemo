using UnityEngine;
using UnityEngine.UI;

public class PopupGroupTab : MonoBehaviour
{
    [SerializeField] private GameObject[] tabs;
    [SerializeField] private Button[] tabButtons;

    private int currentTabIndex = 0;

    [SerializeField] private bool isStartInitialized = false;

    private void Start()
    {
        for (int i = 0; i < tabButtons.Length; i++)
        {
            int index = i; // Capture the index for the closure
            tabButtons[i].onClick.AddListener(() => OnTabButtonClicked(index));
        }

        UpdateTabVisibility();

        if (isStartInitialized)
        {
            OnTabButtonClicked(0); // Initialize to the first tab
        }
    }
    public void OnTabButtonClicked(int index)
    {
        if (index != currentTabIndex)
        {
            currentTabIndex = index;
            UpdateTabVisibility();
        }
    }

    private void UpdateTabVisibility()
    {
        for (int i = 0; i < tabs.Length; i++)
        {
            tabs[i].SetActive(i == currentTabIndex);
        }

        for(int i = 0; i < tabButtons.Length; i++)
        {
            tabButtons[i].interactable = (i != currentTabIndex);
        }
    }
}
