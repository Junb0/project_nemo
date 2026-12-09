using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class AnotherWorldTraitPopup : MonoBehaviour
{
    [SerializeField] private AnotherWorldTraitGroupUI traitGroupUI;
    [SerializeField] private TextMeshProUGUI traitTitleText;
    [SerializeField] private TextMeshProUGUI traitDescText;

    [SerializeField] private Button selectButton;

    private AnotherWorldTraitSystem.TraitData currentTraitData;
    private AnotherWorldTraitSystem traitSystem;

    private System.IDisposable traitChoiceDisposable;

    public void Init(AnotherWorldTraitSystem traitSystem, int stage)
    {
        this.traitSystem = traitSystem;
        traitGroupUI.SetTraitGroup(traitSystem.TraitDataDict, traitSystem.saveData.traitChoices);
        traitGroupUI.OnClickIcon.Subscribe(traitData => SetTraitData(traitData)).AddTo(this);
        selectButton.onClick.AddListener(OnClickSelect);
        // traitGroupUI.SetFill(stage);

        traitChoiceDisposable?.Dispose();
        traitChoiceDisposable = traitSystem.OnChoiceTrait.Subscribe(_ => 
        {
            traitGroupUI.SetTraitGroup(traitSystem.TraitDataDict, traitSystem.saveData.traitChoices);
        }).AddTo(this);
    }
    

    public void SetTraitData(AnotherWorldTraitSystem.TraitData traitData)
    {
        currentTraitData = traitData;
        if(traitData == null)
        {
            selectButton.interactable = false;
            traitTitleText.text = "특성 선택";
            traitDescText.text = "선택할 특성을 선택해주세요.";
            return;
        }
        selectButton.interactable = traitSystem.IsCanChoice(traitData.stage, traitData.choice);
        traitTitleText.text = traitData.title;
        traitDescText.text = traitData.TraitDesc;
    }

    public void OnClickSelect()
    {
        if (currentTraitData == null) return;

        traitSystem.ChoiceTrait(currentTraitData.stage, currentTraitData.choice);
    }
}
