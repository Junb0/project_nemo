using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class SortSignButton : MonoBehaviour
{
    [SerializeField] private TMP_Text sortSignText;
    [SerializeField] private UnitListScroll unitListScroll;

    public void OnClick()
    {
        bool s = unitListScroll.SignModeChange();
        if (s)
        {
            sortSignText.text = "▲";
        }
        else
        {
            sortSignText.text = "▼";
        }
    }

}
