using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UnitDisplayChangeButton : MonoBehaviour 
{
    [SerializeField] private GameObject[] unitDisplayArtifact;
    [SerializeField] private GameObject[] unitDisplayKeyword;

    bool isArtifact = true;
    public void Start()
    {
        if(NormalStageSystem.STAGE_RULE.UseArtifact)
        {
        }
        else
        {
            gameObject.SetActive(false);
        }
        SetActiveState();
        GetComponent<Button>().onClick.RemoveAllListeners();
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    private void SetActiveState()
    {
        foreach (var artifact in unitDisplayArtifact)
        {
            artifact.SetActive(isArtifact);
        }

        foreach (var keyword in unitDisplayKeyword)
        {
            keyword.SetActive(!isArtifact);
        }
    }

    protected void OnClick()
    {
        isArtifact = !isArtifact;
        SetActiveState();
    }

}