using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UserIcon : MonoBehaviour
{
    [SerializeField] private NemoIcon userIcon;
    [SerializeField] private TMP_Text lv;

    public void Init(int icon, int level)
    {
        icon+=1000;
        userIcon.SetId(icon);
        lv.text = "LV"+level.ToString();
    }
}
