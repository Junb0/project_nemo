
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.UI;



public class TraitSlot : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private TMP_Text text;


    [Header("nullable")]
    [SerializeField] private Image iconPanel;
    [SerializeField] private Image descPanel;
    string traitName;
    string traitAddress;

    public void SetTrait(StageTrait stageTrait, int pLevel = 0)
    {
        if (stageTrait == null)
        {
            image.sprite = AddressableLoader.Load<Sprite>("Trait/Blank");
            if (text != null)
                text.text = "";
            return;
        }
        TraitInfoDB traitInfoDB = DatabaseCenter.Get<TraitInfoDB>();

        this.traitName = stageTrait.trait.name;
        this.traitAddress = stageTrait.trait.address;
        int num = 1;
        bool flag = false;

        if(stageTrait.level+pLevel < 1)
        {
            flag = true;
        }
        if(stageTrait.trait.levelDescription.Count < stageTrait.level+pLevel)
        {
            num = stageTrait.trait.levelDescription[stageTrait.trait.levelDescription.Count-1].Item1;
        }
        else if(stageTrait.level+pLevel>=1)
        {
            num = stageTrait.trait.levelDescription[stageTrait.level+pLevel-1].Item1;
        }
        SetPanel(num);
        image.sprite = AddressableLoader.Load<Sprite>("Trait/" + traitAddress + num.ToString());
        if (flag)
        {
            image.sprite = AddressableLoader.Load<Sprite>("Trait/Blank");
            //image.color = new Color(1,1,1,0.5f);
        }
        else
        {
            //image.color = new Color(1,1,1,1);
        }
        if (text != null)
            text.text = traitName + ":" + (stageTrait.level+pLevel);

    }
    public void SetPanel(int level)
    {
        if (iconPanel == null || descPanel == null)
        {
            return;
        }
        iconPanel.sprite = AddressableLoader.Load<Sprite>("Trait/IconPanel_" + level.ToString());
        descPanel.sprite = AddressableLoader.Load<Sprite>("Trait/NamePanel_" + level.ToString());
    }
}