using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Linq;

class StageBlessingOrTrait : MonoBehaviour
{
    [SerializeField] private BlessingIconButton blessingIconButton;
    [SerializeField] private BlessingImageIcon blessingImageIcon;
    [SerializeField] private TraitSlot traitSlot;


    public void Init(int id)
    {
        if (id < 50)
        {
            blessingIconButton.gameObject.SetActive(false);
            blessingImageIcon.gameObject.SetActive(false);
            traitSlot.gameObject.SetActive(true);
            traitSlot.SetTrait(StageBinder.stageTraitController.StageTraits[id],1);
        }
        else
        {
            blessingIconButton.gameObject.SetActive(true);
            blessingImageIcon.gameObject.SetActive(true);
            traitSlot.gameObject.SetActive(false);
            blessingIconButton.SetId(id);
            blessingImageIcon.SetId(id);
        } 
    }
}