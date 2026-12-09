using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class EquipmentGradeOptionText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI optionText; 
    [SerializeField] private Image optionGradeImage;
    [SerializeField] private Sprite[] gradeSprites;
    [SerializeField] private GameObject lockObject;
    public void SetOption(EquipmentGradeOptionInfo equipmentGradeOptionInfo, int grade)
    {
        optionGradeImage.sprite = gradeSprites[grade];

        OutGameValueInfoDatabase outGameValueInfoDatabase = DatabaseCenter.Get<OutGameValueInfoDatabase>();
        optionText.text = outGameValueInfoDatabase.GetOutGameValueText(equipmentGradeOptionInfo.equipmentGradeOption, equipmentGradeOptionInfo.value);

        SetGradeColor(grade);

        if(grade >= 5)
        {
            optionGradeImage.color = new Color(0.607f, 0.561f, 1f); // 9B8FFF
        }
    }

    public void SetActive(bool isActive)
    {
        optionText.alpha = isActive ? 1 : 0.3f;
        lockObject.SetActive(!isActive);
    }

    /*
유물 : ff5d3d
전설 : ffdf3d
유니크 : 3d7de1
언커먼 : 73e23b
커먼은 흰색
    */

    public void SetGradeColor(int grade)
    {
        switch (grade)
        {
            case 0:
                optionText.color = Color.white;
                break;
            case 1:
                optionText.color = new Color(0.451f, 0.886f, 0.231f); // 73e23b
                break;
            case 2:
                optionText.color = new Color(0.239f, 0.494f, 0.882f); // 3d7de1
                break;
            case 3:
                optionText.color = new Color(1f, 0.874f, 0.239f); // ffdf3d
                break;
            case 4:
                optionText.color = new Color(1f, 0.365f, 0.239f); // ff5d3d
                break;
            case 5:
                //9B8FFF
                optionText.color = new Color(0.607f, 0.561f, 1f); // 9B8FFF
                break;
            default:
                optionText.color = Color.white;
                break;
        }
    }
}
