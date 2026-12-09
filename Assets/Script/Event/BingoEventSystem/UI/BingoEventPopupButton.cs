using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class BingoEventPopupButton : MonoBehaviour
{
    [SerializeField] private BingoEventPopup popup;
    [Inject] private PopupAgent popupAngent;
    private BingoEventPopup nowBingoPopup;
    [Inject] private BingoEventSystem bingoEventSystem;
    public void OnClick()
    {
        nowBingoPopup = popupAngent.PushPopupPrefab(popup.gameObject).GetComponent<BingoEventPopup>();
        Debug.Log("BINGO: " + bingoEventSystem);
        nowBingoPopup.Init(bingoEventSystem);
    }
}
