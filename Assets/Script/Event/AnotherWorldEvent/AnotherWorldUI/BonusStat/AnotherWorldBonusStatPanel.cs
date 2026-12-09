using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AnotherWorldBonusStatPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI attackText;
    [SerializeField] private TextMeshProUGUI hpText;

    public void SetData(int level, float addAttack, float addHp)
    {
        levelText.text = $"Lv. {level}";
        attackText.text = $"+{addAttack}%";
        hpText.text = $"+{addHp}%";
    }
}
