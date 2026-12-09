using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using Zenject;

public class GradeEquipBoxRateButton : MonoBehaviour
{
    
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private int grade;
    [SerializeField] private int level;

    public void OnClick()
    {
        List<GachaRateElement.ItemRate> itemRates = new List<GachaRateElement.ItemRate>();

        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentInfoDatabase.EquipmentInfoData[] equipmentInfos = equipmentInfoDatabase.GetEquipmentInfoDataToGrade(grade);

        foreach (var equipmentInfo in equipmentInfos)
        {
            itemRates.Add(new GachaRateElement.ItemRate
            {
                id = equipmentInfo.id,
                name = equipmentInfo.name,
                rate = 1f / equipmentInfos.Length,
                count = level
            });
        }

        GachaRatePopup popup = popupAgent.PushPopup("Popup/GachaRate").GetComponent<GachaRatePopup>();
        popup.SetData(itemRates);
    }

}
