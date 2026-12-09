using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UserBattlePower : MonoBehaviour
{
    [SerializeField] private TMPro.TMP_Text BattlePower;

    public void Init(int battlePower)
    {
        BattlePower.text = battlePower.ToString("N0");
    }
}
