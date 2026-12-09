using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NemoTypeText : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI typeText;

    public void SetType(NemoTypeInfoDatabase.NemoType type)
    {
        icon.sprite = AddressableLoader.GetSprite("Icon/Type/" + type.ToString());
        typeText.text = GetTypeName(type);
    }

    public string GetTypeName(NemoTypeInfoDatabase.NemoType type)
    {
        switch (type)
        {
            case NemoTypeInfoDatabase.NemoType.Melee:
                return "근거리";
            case NemoTypeInfoDatabase.NemoType.Range:
                return "원거리";
            case NemoTypeInfoDatabase.NemoType.Dealer:
                return "딜러";
            case NemoTypeInfoDatabase.NemoType.Tank:
                return "탱커";
            case NemoTypeInfoDatabase.NemoType.Support:
                return "서포터";
        }

        return "";
    }
}
