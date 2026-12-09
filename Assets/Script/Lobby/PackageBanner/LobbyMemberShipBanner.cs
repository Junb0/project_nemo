using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using Zenject;

public class LobbyMemberShipBanner : MonoBehaviour
{
    [Inject] private PopupAgent popupAgent;


    public void OnClick()
    {
        popupAgent.PushPopup("Popup/MemberShip");
    }
}
