using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class EquipmentSelectPopupOpenButton : MonoBehaviour
{
    [SerializeField] private PopupAgent popupAgent;
    private int nemoId = 0;
    private int index = 0;

    private IDisposable disposable;
    private EquipmentData currentEquipmentData;

    public void Init(int nemoId, int index, EquipmentData currentEquipmentData)
    {
        this.index = index;
        this.nemoId = nemoId;
        this.currentEquipmentData = currentEquipmentData;
    }

    public void OnClickButton()
    {
        GameObject equipmentSelectPopupObject = popupAgent.PushPopup("Popup/EquipmentSelectPopup");
        
        if(equipmentSelectPopupObject.TryGetComponent(out EquipmentSelectPopup equipmentSelectPopup))
        {
            disposable?.Dispose();
            equipmentSelectPopup.Init(nemoId, (selectedEquipmentData) =>
            {
                UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
                    Debug.Log("eq ID: " + nemoId);

                if(currentEquipmentData != null)
                {
                    userEquipmentDB.Unequip(currentEquipmentData);
                }

                userEquipmentDB.Equip(nemoId, selectedEquipmentData, index);
                disposable?.Dispose();
            });
        }
        else
        {
            Debug.LogError("EquipmentSelectPopup is not found");
        }
    }
}
