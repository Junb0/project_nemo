using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EquipmentLevelStatUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI attackText;
    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI totalPowerText;
    [SerializeField] private bool isLevel = true;

    public void SetStat(int id, int level, int grade, int smeltingLevel)
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentSmeltingInfoDatabse smeltingInfoDatabase = DatabaseCenter.Get<EquipmentSmeltingInfoDatabse>();

        float notSmeltingAttack = equipmentInfoDatabase.GetEquipmentAttack(id, level, grade, 0);
        float smeltingAttack = equipmentInfoDatabase.GetEquipmentAttack(id, level, grade, smeltingLevel);
        float discountAttack = smeltingAttack - notSmeltingAttack;
        float notSmeltingHP = equipmentInfoDatabase.GetEquipmentHP(id, level, grade, 0);
        float smeltingHP = equipmentInfoDatabase.GetEquipmentHP(id, level, grade, smeltingLevel);
        float discountHP = smeltingHP - notSmeltingHP;

        attackText.text = (smeltingAttack).ToString("N0") + " (" + notSmeltingAttack.ToString("N0") + " + <color=green>" + (discountAttack).ToString("N0") + "</color>)";
        hpText.text = (smeltingHP).ToString("N0") + " (" + notSmeltingHP.ToString("N0") + " + <color=green>" + (discountHP).ToString("N0") + "</color>)";
        if(isLevel)
            levelText.text = "Lv." + level.ToString();
        else
            levelText.text = "제련단계 +" + smeltingLevel.ToString();
        float stat = equipmentInfoDatabase.GetEquipmentStat(level, grade);
        totalPowerText.text = stat.ToString("N0");
    }
}
