using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;

public class EquipmentShortRow : MonoBehaviour
{
    [SerializeField] private EquipmentIcon itemIcon;

    [SerializeField] private TextMeshProUGUI itemName;

    private EquipmentData equipmentData;
    public EquipmentData EquipmentData
    {
        get{ return equipmentData; }
    }

    public void SetEquipmentIndex(EquipmentData equipmentData)
    {
        this.equipmentData = equipmentData;

        SetText();
    }

    public void SetText()
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();

        itemIcon.SetEquipmentData(equipmentData);
        if(equipmentData == null)
        {
            itemName.text = "";
            itemIcon.SetGradeBackground(0);
            return;
        }
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();

        EquipmentInfoDatabase.EquipmentInfoData equipmentInfo = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);

        itemName.text = "Lv."+equipmentData.level.ToString();
    }

    public void OnClearEquipment()
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        userEquipmentDB.Unequip(equipmentData);
    }
}
