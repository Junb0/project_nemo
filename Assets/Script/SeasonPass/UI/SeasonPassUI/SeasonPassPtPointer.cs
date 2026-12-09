using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SeasonPassPtPointer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI ptText;
    [SerializeField] private RectTransform rectTransform;
    public RectTransform RectTransform
    {
        get{ return rectTransform; }
    }

    public void SetPt(int point)
    {
        ptText.text = string.Format("{0} pt", point);
    }    
}
