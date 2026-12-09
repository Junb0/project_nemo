using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentGradeOptionTextGroup : MonoBehaviour
{
    [SerializeField] private EquipmentGradeOptionText[] optionTexts;

    public void SetEquipmentData(EquipmentData equipmentData)
    {
        if (equipmentData == null)
        {
            return;
        }

        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentGradeOptionInfo[] equipmentGradeOptionInfos = equipmentInfoDatabase.GetFullGradeOptionInfos(equipmentData.equipmentId);
        int grade = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId).grade;
        SetOptions(equipmentGradeOptionInfos, grade);
    }

    public void SetOptions(EquipmentGradeOptionInfo[] equipmentGradeOptionInfos, int nowGrade)
    {
        for (int i = 0; i < optionTexts.Length; i++)
        {
            if (i < equipmentGradeOptionInfos.Length)
            {
                optionTexts[i].SetOption(equipmentGradeOptionInfos[i], i);
                optionTexts[i].SetActive(nowGrade >= i);
            }
        }
    }
}
