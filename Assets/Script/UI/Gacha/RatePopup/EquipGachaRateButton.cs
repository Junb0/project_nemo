using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class EquipGachaRateButton : MonoBehaviour
{
    [Inject] private EquipmentGachaSystem equipmentGachaSystem;
    [Inject] private PopupAgent popupAgent;
    public void OnClick()
    {
        EquipmentGachaData info = equipmentGachaSystem.GetEquipmentGachaData(1);

        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();

        float all = info.grade_1 + info.grade_2 + info.grade_3 + info.grade_4 + info.grade_5;
        float grade_1 = info.grade_1 / all;
        float grade_2 = info.grade_2 / all;
        float grade_3 = info.grade_3 / all;
        float grade_4 = info.grade_4 / all;
        float grade_5 = info.grade_5 / all;
        
        var normalEquipments = equipmentInfoDatabase.GetEquipmentInfoDataToGrade(0);
        var rareEquipments = equipmentInfoDatabase.GetEquipmentInfoDataToGrade(1);
        var epicEquipments = equipmentInfoDatabase.GetEquipmentInfoDataToGrade(2);
        var legendaryEquipments = equipmentInfoDatabase.GetEquipmentInfoDataToGrade(3);
        var mythicEquipments = equipmentInfoDatabase.GetEquipmentInfoDataToGrade(4);

        List<GachaRateElement.ItemRate> itemRates = new List<GachaRateElement.ItemRate>();

        foreach (var equipment in normalEquipments)
        {
            itemRates.Add(new GachaRateElement.ItemRate
            {
                id = equipment.id,
                name = equipment.name,
                rate = grade_1 / normalEquipments.Length
            });
        }

        foreach (var equipment in rareEquipments)
        {
            itemRates.Add(new GachaRateElement.ItemRate
            {
                id = equipment.id,
                name = equipment.name,
                rate = grade_2 / rareEquipments.Length
            });
        }

        foreach (var equipment in epicEquipments)
        {
            itemRates.Add(new GachaRateElement.ItemRate
            {
                id = equipment.id,
                name = equipment.name,
                rate = grade_3 / epicEquipments.Length
            });
        }

        foreach (var equipment in legendaryEquipments)
        {
            itemRates.Add(new GachaRateElement.ItemRate
            {
                id = equipment.id,
                name = equipment.name,
                rate = grade_4 / legendaryEquipments.Length
            });
        }

        foreach (var equipment in mythicEquipments)
        {
            itemRates.Add(new GachaRateElement.ItemRate
            {
                id = equipment.id,
                name = equipment.name,
                rate = grade_5 / mythicEquipments.Length
            });
        }

        GachaRatePopup popup = popupAgent.PushPopup("Popup/GachaRate").GetComponent<GachaRatePopup>();
        popup.SetData(itemRates);
    }
}
