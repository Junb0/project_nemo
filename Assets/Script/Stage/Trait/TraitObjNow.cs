using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using Unity.VisualScripting;
public class TraitObjNow : TraitObj
{
    
    [SerializeField] private TMP_Text text2;
    [SerializeField] private TraitSlot traitSlot;
    [SerializeField] private TMP_Text levelText;

    private int id;
    public override void SetTrait(StageTrait stageTrait)
    {
        id = stageTrait.trait.id;

        string desc = stageTrait.trait.levelDescription[stageTrait.level].Item2;
        string[] descSplit = desc.Split('/');
        text2.text = descSplit[descSplit.Length - 1];
        levelText.text = stageTrait.level.ToString() + " ▶ " + (stageTrait.level+1).ToString();

        StageTrait trait = new StageTrait(stageTrait.trait);
        trait.level = stageTrait.level + 1;

        traitSlot.SetTrait(trait);
    }
}
