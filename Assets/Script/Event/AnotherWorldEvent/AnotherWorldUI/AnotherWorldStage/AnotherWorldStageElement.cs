 using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AnotherWorldStageElement : MonoBehaviour
{
    [SerializeField] private GameObject clearIcon;
    [SerializeField] private GameObject currentIcon;
    [SerializeField] private TextMeshProUGUI stageText;

    private int stage;

    public void SetStage(int stage)
    {
        this.stage = stage;
        stageText.text = stage.ToString();
    }

    public void SetCurrentStage(int currentStage)
    {
        currentIcon.SetActive(stage == currentStage);
        clearIcon.SetActive(stage < currentStage);
    }
}
