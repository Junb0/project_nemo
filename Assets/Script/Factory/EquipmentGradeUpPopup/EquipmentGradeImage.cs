using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EquipmentGradeImage : MonoBehaviour
{
    [SerializeField] private Image gradeImage;
    [SerializeField] private TextMeshProUGUI gradeText;
    [SerializeField] private Sprite[] gradeSprites;

    public void SetGrade(int grade)
    {
        if(grade < 0 || grade >= gradeSprites.Length)
        {
            Debug.LogError("Invalid grade: " + grade);
            return;
        }

        gradeImage.sprite = gradeSprites[grade];
        
        switch(grade)
        {
            case 0:
                gradeText.text = "일반";
                break;
            case 1:
                gradeText.text = "고급";
                break;
            case 2:
                gradeText.text = "희귀";
                break;
            case 3:
                gradeText.text = "전설";
                break;
            case 4:
                gradeText.text = "유물";
                break;
        }
    }    
}
