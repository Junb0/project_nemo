using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EquipmentTierUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tierText;

    public void SetStat(int id)
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();

        string[] tierName = new string[6] {"일반", "고급", "희귀", "전설", "유물", "신화"};
        // Grade Tier 네임 임시
        //TODO: 엑셀에서 받아온 데이터로 변경 필요
        tierText.text = tierName[equipmentInfoDatabase.GetEquipmentInfo(id).grade];
    }
}
