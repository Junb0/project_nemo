using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;
using DG.Tweening;
using Coffee.UIExtensions;

public class NemoAbilityIcon : MonoBehaviour
{
    [SerializeField] private Image abilityIconImage;
    [SerializeField] private TextMeshProUGUI abilityNameText;
    [SerializeField] private GameObject activeObject;

    [SerializeField] private UIParticle activeParticle;
    [SerializeField] private Image backgroundImage;

    public Subject<NemoAbilityInfoDatabase.NemoAbilityInfo> OnClickAbility = new Subject<NemoAbilityInfoDatabase.NemoAbilityInfo>();

    private NemoAbilityInfoDatabase.NemoAbilityInfo abilityInfo;
    public NemoAbilityInfoDatabase.NemoAbilityInfo AbilityInfo => abilityInfo;
    public void SetAbilityInfo(NemoAbilityInfoDatabase.NemoAbilityInfo info)
    {
        abilityInfo = info;
        UpdateUI();
    }

    public void SetActive(bool isActive)
    {
        activeObject.SetActive(isActive);
        activeParticle.gameObject.SetActive(isActive);
        if(isActive)
        {
            activeParticle.Play();
            backgroundImage.DOColor(new Color(1,0.7f,0.7f), 0.2f).SetEase(Ease.OutBack);
        }
        else
        {
            activeParticle.Stop();
            backgroundImage.DOColor(Color.white, 0.2f).SetEase(Ease.OutBack);
        }
    }

    private void UpdateUI()
    {
        if (abilityInfo != null)
        {
            abilityNameText.text = abilityInfo.name;
            abilityIconImage.sprite = AddressableLoader.GetSprite($"Icon/ability_{abilityInfo.id}");
        }
    }

    public void OnClick()
    {
        if (abilityInfo != null)
        {
            OnClickAbility.OnNext(abilityInfo);
        }
    }
}
