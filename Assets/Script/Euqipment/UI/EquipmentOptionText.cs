using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using UnityEngine.UI;
using OutGameValueType = OutGameValueDatabase.OutGameValueType;

public class EquipmentOptionText : MonoBehaviour
{
    private EquipmentOptionInfo optionInfo;
    [SerializeField] private TMPro.TextMeshProUGUI optionText;

    [SerializeField] private Image backgroundImage;

    public void SetOption(EquipmentOptionInfo option, int grade)
    {
        optionInfo = option;

        EquipAddOptionInfoDatabase equipAddOptionInfoDatabase = DatabaseCenter.Get<EquipAddOptionInfoDatabase>();
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        OutGameValueInfoDatabase outGameValueDatabase = DatabaseCenter.Get<OutGameValueInfoDatabase>();

        (OutGameValueType optionType, float value) values = equipAddOptionInfoDatabase.GetAddOption(optionInfo.id, optionInfo.optionGrade);

        float value = values.value;
        optionText.text = outGameValueDatabase.GetOutGameValueText(values.optionType, value);
        SetBackgroundColor(optionInfo.optionGrade);
    }

    public void SetBackgroundColor(int level)
    {
        switch(level)
        {
            case 0:
                backgroundImage.color = Color.white;
                break;
            case 1:
                backgroundImage.color = Color.green;
                break;
            case 2:
                backgroundImage.color = Color.blue;
                break;
            case 3:
                backgroundImage.color = Color.yellow;
                break;
            case 4:
                backgroundImage.color = Color.red;
                break;
        }
    }
}
