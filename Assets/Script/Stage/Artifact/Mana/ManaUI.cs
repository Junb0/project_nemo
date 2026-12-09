using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using TMPro;

public class ManaUI : MonoBehaviour
{
    [SerializeField] private TMP_Text manaText;
    [SerializeField]private ManaShopSystem manaShopSystem;

    public void Start()
    {
        manaShopSystem.GetMana().Subscribe(mana =>
        {
            manaText.text = mana.ToString();
        });
    }
}