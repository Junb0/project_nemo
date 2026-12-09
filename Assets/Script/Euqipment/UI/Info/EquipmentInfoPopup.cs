using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EquipmentInfoPopup : MonoBehaviour
{
    [SerializeField] private EquipmentIcon equipmentIcon;

    [SerializeField] private TextMeshProUGUI equipmentNameText;
    [SerializeField] private EquipmentLevelStatUI equipmentLevelStatUI;
    [SerializeField] private EquipmentAdditionalRow[] additionalRows;
    [SerializeField] private EquipmentGradeOptionTextGroup equipmentGradeOptionTextGroup;
    [SerializeField] private TextMeshProUGUI equipmentTotalPowerText;
    [SerializeField] private SlicedFilledImage equipmentLevelGauge;
    [SerializeField] private TextMeshProUGUI equipmentLevelText;

    [Header("Nullable")]
    [SerializeField] private EquipmentTierUI equipmentTierUI;

    public void SetEquipment(EquipmentData equipmentData)
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentInfoDatabase.EquipmentInfoData equipmentInfoData = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);
        int grade = equipmentInfoData.grade;
        equipmentNameText.text = equipmentInfoData.name;

        equipmentLevelGauge.fillAmount = (float)equipmentData.level / equipmentInfoData.maxLevel;
        equipmentLevelText.text = equipmentData.level.ToString() + " / " + equipmentInfoData.maxLevel.ToString();

        equipmentIcon.SetEquipmentData(equipmentData);
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        float stat = equipmentInfoDatabase.GetEquipmentStat(equipmentData.level, grade);
        equipmentTotalPowerText.text = "" + stat.ToString();

        equipmentLevelStatUI.SetStat(equipmentData.equipmentId, equipmentData.level, grade, equipmentData.smeltingLevel);
        equipmentGradeOptionTextGroup.SetEquipmentData(equipmentData);

        if(equipmentData.optionInfos == null)
        {
            for (int i = 0; i < additionalRows.Length; i++)
            {
                additionalRows[i].SetEquipmentOptionInfo(new EquipmentOptionInfo(0, 0));
                // additionalRows[i].gameObject.SetActive(false);
            }
        }
        else
        {
            for (int i = 0; i < additionalRows.Length; i++)
            {
                if (i < equipmentData.optionInfos.Length)
                {
                    additionalRows[i].gameObject.SetActive(true);
                    additionalRows[i].SetEquipmentOptionInfo(equipmentData.optionInfos[i]);
                }
                else
                {
                    additionalRows[i].SetEquipmentOptionInfo(new EquipmentOptionInfo(0, 0));
                    // additionalRows[i].gameObject.SetActive(false);
                }
            }
        }

        if (equipmentTierUI != null)
        {
            equipmentTierUI.SetStat(equipmentData.equipmentId);
        }
    }
}
