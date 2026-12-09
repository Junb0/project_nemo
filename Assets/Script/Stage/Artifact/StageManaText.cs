using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;

public class StageManaText : MonoBehaviour
{
    [SerializeField] private ManaShopSystem manaShopSystem;
    
    [SerializeField] private TextMeshProUGUI manaText;

    public void Awake()
    {
        manaShopSystem.GetMana().Subscribe(mana =>
        {
            manaText.text = mana.ToString();
        }).AddTo(this);

        manaText.text = manaShopSystem.GetMana().Value.ToString();
    }    
}
