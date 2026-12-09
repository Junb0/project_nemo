using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;

public class PlayerIconUI : MonoBehaviour
{
    [SerializeField] private NemoIcon icon;
    [SerializeField] private PopupAgent popupAgent;
    void Awake()
    {
        PlayerIconDB playerIconDB = DatabaseCenter.Get<PlayerIconDB>();
        icon.SetId(playerIconDB.GetIconID()+1000);
        playerIconDB.OnIconIDChanged.Subscribe(id =>
        {
            icon.SetId(id+1000);
        }).AddTo(this);
    }
    public void Click()
    {
        GameObject G = popupAgent.PushPopup("Popup/SelectNamo");
        SelectNamoUI selectNamoUI = G.GetComponent<SelectNamoUI>();
        selectNamoUI.OnClickSubject.Subscribe(id =>
        {
            PlayerIconDB playerIconDB = DatabaseCenter.Get<PlayerIconDB>();
            playerIconDB.SetIconID(id);
        }).AddTo(this);
    }
    
}
