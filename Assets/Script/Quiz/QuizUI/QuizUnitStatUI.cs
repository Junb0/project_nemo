using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System.Collections.Generic;
using TMPro;
using BackEnd;
using UniRx;

public class QuizUnitStatUI : MonoBehaviour
{
    [SerializeField] private TMP_Text HpText;
    [SerializeField] private TMP_Text AttackText;

    [SerializeField] private NemoIcon nemoIcon;

    public void SetStat(int id,float hp, float attack)
    {
        HpText.text = hp.ToString();
        AttackText.text = attack.ToString();
        nemoIcon.SetId(id);

    }
}