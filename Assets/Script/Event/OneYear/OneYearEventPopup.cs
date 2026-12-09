using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class OneYearEventPopup : MonoBehaviour
{
    // [Inject] private OneYearEventSystem oneYearEventSystem;
    [Inject] private PopupAgent popupAgent;
    [Inject] private BingoEventSystem bingoEventSystem;
    [Inject] private OneYearCakeAttendanceSystem oneYearCakeAttendanceSystem;
    [SerializeField] private BingoEventPopup bingoEventPopup;
    [SerializeField] private OneYearCakeAttendanceUI oneYearCakeAttendanceUI;

    public void OpenBingo()
    {
        GameObject popup = popupAgent.PushPopupPrefab(bingoEventPopup.gameObject);
        BingoEventPopup popupComponent = popup.GetComponent<BingoEventPopup>();


        popupComponent.Init(bingoEventSystem);
    }

    public void OpenAttendance()
    {
        GameObject popup = popupAgent.PushPopupPrefab(oneYearCakeAttendanceUI.gameObject);
        OneYearCakeAttendanceUI popupComponent = popup.GetComponent<OneYearCakeAttendanceUI>();

        popupComponent.Init(oneYearCakeAttendanceSystem);
    }

}