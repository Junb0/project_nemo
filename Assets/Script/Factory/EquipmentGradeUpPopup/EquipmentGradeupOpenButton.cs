using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UniRx;

public class EquipmentGradeupOpenButton : MonoBehaviour
{
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private EquipmentList equipmentList;

    [SerializeField] private EquipmentGradeUpPopup equipmentGradeUpPopupPrefab;
    private EquipmentGradeUpPopup equipmentGradeUpPopup;

    private System.IDisposable buttonDisposable;

    public void OnClick()
    {
        if(buttonDisposable != null)
        {
            buttonDisposable.Dispose();
        }

        equipmentList.ClearRestoreSubject();
        GameObject gameObject = popupAgent.PushPopupPrefab(equipmentGradeUpPopupPrefab.gameObject);
        equipmentGradeUpPopup = gameObject.GetComponent<EquipmentGradeUpPopup>();

        buttonDisposable = equipmentGradeUpPopup.ObserveEveryValueChanged(x => x.gameObject.activeSelf).Where(x => x == false).Subscribe(_ =>
        {
            equipmentList.AddRestoreSubject();
            equipmentList.ReSpawnIcon();
            if(buttonDisposable != null)
            {
                buttonDisposable.Dispose();
            }
        }).AddTo(this);
    }
}
