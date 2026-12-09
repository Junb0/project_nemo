using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class TreasureGachaRateButton : MonoBehaviour
{
    [Inject] private EquipmentGachaSystem equipmentGachaSystem;
    [Inject] private PopupAgent popupAgent;
    public void OnClick()
    {
        List<GachaRateElement.ItemRate> itemRates = new List<GachaRateElement.ItemRate>();
        TreasureInfoDatabase treasureInfoDatabase = DatabaseCenter.Get<TreasureInfoDatabase>();
        TreasureDB treasureDB = DatabaseCenter.Get<TreasureDB>();
        var treasures = treasureDB.GetGachableTreasureIds();

        for(int i = 0; i < treasures.Length; i++)
        {
            var treasure = treasures[i];
            TreasureInfo treasureInfo = treasureInfoDatabase.GetTreasureInfo(treasure);
            itemRates.Add(new GachaRateElement.ItemRate
            {
                id = treasureInfo.id,
                name = treasureInfo.name,
                rate = 1.0f / treasures.Length
            });
        }
        
        GachaRatePopup popup = popupAgent.PushPopup("Popup/GachaRate", true, false).GetComponent<GachaRatePopup>();
        popup.SetData(itemRates);
    }
}
