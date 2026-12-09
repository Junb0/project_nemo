using UnityEngine;
using System.Collections.Generic;
using Zenject;
using UnityEngine.UI;

public class AnotherStoryBurningUI : MonoBehaviour
{
    [SerializeField] private List<AnotherStoryBuringMissionElement> missionElements;
    [Inject] private AnotherStoryBurningSystem burningSystem;

    [SerializeField] private Button toggleButton;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite hardSprite;

    private bool isNormal = true;
    
    public void Start()
    {
        toggleButton.onClick.AddListener(Toggle);
        SetNormal();
    }

    public void Toggle()
    {
        if (isNormal)
        {
            SetHard();
        }
        else
        {
            SetNormal();
        }
    }

    public void SetNormal()
    {
        isNormal = true;
        var normalMissions = burningSystem.GetNormalMissions();

        for (int i = 0; i < missionElements.Count; i++)
        {
            if (i < normalMissions.Count)
            {
                missionElements[i].SetMission(normalMissions[i]);
                missionElements[i].SetHard(false);
                missionElements[i].gameObject.SetActive(true);
            }
            else
            {
                missionElements[i].gameObject.SetActive(false);
            }
        }

        toggleButton.image.sprite = normalSprite;
    }

    public void SetHard()
    {
        isNormal = false;
        var hardMissions = burningSystem.GetHardMissions();

        for (int i = 0; i < missionElements.Count; i++)
        {
            if (i < hardMissions.Count)
            {
                missionElements[i].SetMission(hardMissions[i]);
                missionElements[i].SetHard(true);
                missionElements[i].gameObject.SetActive(true);
            }
            else
            {
                missionElements[i].gameObject.SetActive(false);
            }
        }

        toggleButton.image.sprite = hardSprite;
    }
}
