using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using UniRx;
using Zenject;

public class EnchantUI : MonoBehaviour
{
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private Image enchantName;
    [SerializeField] private Image enchantImage;
    [SerializeField] private Button button;
    public void SetEnchant(EnchantType enchant)
    {
        if((int)enchant == 0 || enchant == EnchantType.None)
        {
            enchantName.sprite = null;
            enchantImage.sprite = null;
            enchantName.color = new Color(1, 1, 1, 0);
            enchantImage.color = new Color(1, 1, 1, 0);
            button.onClick.RemoveAllListeners();
            return;
        }
        EnchantData data = EnchantFactory.CreateEnchant(enchant);
        Debug.Log("enchantName : " + data.enchantText);
        enchantName.sprite = data.enchantText;
        enchantImage.sprite = data.enchantImage;
        enchantName.color = new Color(1, 1, 1, 1);
        enchantImage.color = new Color(1, 1, 1, 1);
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            popupAgent.PushPopup("KeywordDetailPopup").GetComponent<KeywordDetailUI>().SetKeyword(data.id);
        });
    }
}