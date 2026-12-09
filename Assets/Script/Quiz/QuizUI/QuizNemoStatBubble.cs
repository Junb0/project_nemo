using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System.Collections.Generic;
using TMPro;
using BackEnd;
using UniRx;

public class QuizNemoStatBubble : MonoBehaviour
{
    public TMP_Text nemoAttackText;
    public TMP_Text nemoHpText;

    bool isOn = true;
    public void SetNemoStat(float attack, float hp)
    {

        isOn = !(attack == 0 && hp == 0);
        nemoAttackText.text = attack.ToString();
        nemoHpText.text = hp.ToString();
    }
    public bool IsOn()
    {
        return isOn;
    }

}