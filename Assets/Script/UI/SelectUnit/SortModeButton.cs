using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class SortModeButton : MonoBehaviour
{
    [SerializeField] private TMP_Text sortModeText;
    [SerializeField] private UnitListScroll unitListScroll;

    public void OnClick()
    {
        UnitListScroll.SortType s = unitListScroll.SortModeChange();
        if(s == UnitListScroll.SortType.Id)
        {
            sortModeText.text = "유닛ID";
        }
        else if(s == UnitListScroll.SortType.Grade)
        {
            sortModeText.text = "별";
        }
        else if(s == UnitListScroll.SortType.Level)
        {
            sortModeText.text = "레벨";
        }
        else if(s == UnitListScroll.SortType.Power)
        {
            sortModeText.text = "전투력";
        }
    }

}
