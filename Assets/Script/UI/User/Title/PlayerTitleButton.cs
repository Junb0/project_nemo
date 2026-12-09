using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class PlayerTitleButton : MonoBehaviour
{
    [Inject] PopupAgent popupAgent;
    public void OnClick()
    {
        popupAgent.PushPopupAddress("Popup/ProfileSetting");
    }
}
