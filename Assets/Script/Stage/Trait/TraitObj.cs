using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class TraitObj : MonoBehaviour
{
    
    [SerializeField] private TMP_Text text;
    [SerializeField] private TraitSlot traitSlot;

    private int id;
    public virtual void SetTrait(StageTrait stageTrait)
    {
        id = stageTrait.trait.id;
        int level = stageTrait.level;
        if (level == 0)
        {
            text.text = SteamText.T("stage.TraitObj.1");
        }
        else
        {
            text.text = stageTrait.trait.levelDescription[level - 1].Item2;
        }
        

        traitSlot.SetTrait(stageTrait);
    }
}
