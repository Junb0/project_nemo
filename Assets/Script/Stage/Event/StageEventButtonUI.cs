using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UniRx;
public class StageEventButtonUI : MonoBehaviour
{
    [SerializeField]
    TMP_Text desc;
    [SerializeField]
    TMP_Text select;
    [SerializeField]
    TMP_Text point;

    [SerializeField]
    public Subject<Unit> OnClickSubject = new Subject<Unit>();
    public void SetUI(EventSelect eventSelect)
    {
        desc.text = eventSelect.desc;
        if(eventSelect.effectStr.Length>3)
        {
        if(eventSelect.effectStr.Substring(0,3) == "<r>")
        {
            select.text = "<color=red>" + eventSelect.effectStr.Substring(3) + "</color>";
        }
        else if(eventSelect.effectStr.Substring(0,3) == "<b>")
        {
            select.text = "<color=blue>" + eventSelect.effectStr.Substring(3) + "</color>";
        }
        else
        select.text = eventSelect.effectStr;
        }
        else
        {
            select.text = "";
        }

        if(eventSelect.chance == 100)
        {
            point.text = "";
        }
        else
        point.text = eventSelect.chance.ToString() + "%";
    }

}
