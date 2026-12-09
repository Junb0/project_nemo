using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;

public class AnotherWorldTraitIcon : MonoBehaviour
{
    private AnotherWorldTraitSystem.TraitData traitData;
    [SerializeField] private Image abilityIconImage;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private GameObject checkImage;
    [SerializeField] private GameObject stageLockImage;

    public Subject<AnotherWorldTraitSystem.TraitData> OnClickIcon = new Subject<AnotherWorldTraitSystem.TraitData>();
    
    public void SetTraitData(AnotherWorldTraitSystem.TraitData traitData)
    {
        this.traitData = traitData;
        if(traitData == null)
        {
            abilityIconImage.sprite = null;
            abilityIconImage.color = Color.clear;
            return;
        }
        abilityIconImage.sprite = AddressableLoader.GetSprite($"Icon/ability_{traitData.icon_index}");
        abilityIconImage.color = Color.white;
    }

    public void SetStageLock(bool isLock)
    {
        stageLockImage.SetActive(isLock);
    }

    public void SetCheck(bool isCheck)
    {
        checkImage.SetActive(isCheck);
    }

    public void SetLock(bool isLock)
    {
        abilityIconImage.color = isLock ? new Color(0.5f, 0.5f, 0.5f) : Color.white;
        backgroundImage.color = isLock ? new Color(0.5f, 0.5f, 0.5f) : Color.white;
    }

    public void OnClick()
    {
        OnClickIcon.OnNext(traitData);
    }
}
