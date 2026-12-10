using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine;
using System.Linq;


public class StageResultNemo : MonoBehaviour
{
    public struct NemoData : IResultObj
    {
        public int id;
        public bool isAll;
        public StatType type;
        public float value;
        public bool plus;
        public int pos;
    }
    [SerializeField] private Image namoImage;
    [SerializeField] private TMP_Text namoText;
    [SerializeField] private NemoIcon nemoIcon;
    public void Init(NemoData data)
    {
        data.isAll = true;
        if (data.isAll)
        {
            namoImage.gameObject.SetActive(true);
            nemoIcon.gameObject.SetActive(false);
            namoText.text = GetText(data);
        }
        else
        {
            namoImage.gameObject.SetActive(false);
            nemoIcon.gameObject.SetActive(true);
            nemoIcon.SetId(data.id);
            namoText.text = GetText(data);
        }
    }
    public string GetText(NemoData data)
    {
        string text = "";
        if (data.isAll)
        {
            text = SteamText.T("stage.StageResultNemo.1");
        }
        else
        {
            NemoInfoDatabase db = DatabaseCenter.Get<NemoInfoDatabase>();
            text = db.GetNemoInfo(data.id).name;
        }
        text += "\n<color=red>";

        if (data.type == StatType.Damage)
        {
            text += SteamText.T("stage.StageResultNemo.2");
        }
        else if (data.type == StatType.FinalDamage)
        {
            text += SteamText.T("stage.StageResultNemo.3");
        }
        else if (data.type == StatType.Hp)
        {
            text += SteamText.T("stage.StageResultNemo.4");
        }
        else if (data.type == StatType.FinalHp)
        {
            text += SteamText.T("stage.StageResultNemo.5");
        }

        if (data.type == StatType.FinalDamage || data.type == StatType.FinalHp)
        {
            if (data.plus)
            {
                text += "+";
            }
            else
            {
                text += "-";
            }
            text += (int)(data.value * 100) + "% ";
        }
        else
        {
            if (data.plus)
            {
                text += "+";
            }
            else
            {
                text += "-";
            }
                text += (int)data.value + "% ";
            }

        text += "</color>";

        return text;
    }
}
