using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopDrawCapsuleHalo : MonoBehaviour
{
    [SerializeField]
    private Color[] gradeColors;
    [SerializeField]
    private Color[] equipmentGradeColors;

    public Color GetBackgroundColor(int grade)
    {
        if (grade < gradeColors.Length && grade >= 0)
            return gradeColors[grade];
        else
            return Color.white;
    }

    public void SetID(int id)
    {
        Image component = GetComponent<Image>();
        int grade = 0;

        if(id >= 5000)
        {
            EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
            EquipmentInfoDatabase.EquipmentInfoData infoData = equipmentInfoDatabase.GetEquipmentInfo(id);

            grade = infoData.grade;
            
            if (grade > 0)
            {
                component.enabled = true;
                component.color = GetBackgroundColor(grade);
            }
            else
                component.enabled = false;
        }
        else
        {
            NemoInfoDatabase.NemoInfoData nemoInfoData = DatabaseCenter.Get<NemoInfoDatabase>().GetNemoInfo(id);

            grade = nemoInfoData.grade;
            
            if (grade > 0)
            {
                component.enabled = true;
                component.color = GetBackgroundColor(grade - 1);
            }
            else
                component.enabled = false;
        }
        // if (nemoInfoData.grade > 0)
        // {
        //     component.enabled = true;
        //     component.color = GetBackgroundColor(nemoInfoData.grade - 1);
        // }
        // else
        //     component.enabled = false;

    }
}
