using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class PvpTierUI : MonoBehaviour
{
    [SerializeField] private TMP_Text tierText;
    [SerializeField] private Image tierImage;

    public void Initialize(PvpTierData tierData)
    {
        if(tierText != null)
        {
            tierText.text = tierData.name;
        
            TMP_ColorGradient colorGradient = AddressableLoader.Load<TMP_ColorGradient>("TMP_CG_" + tierData.tierIndex);
            tierText.colorGradientPreset = colorGradient;
        }
        if (tierImage != null)
            tierImage.sprite = AddressableLoader.Load<Sprite>("PvpTier/" + ((int)tierData.tierIndex).ToString());
    }
}
