using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class PopupGraphicDim : MonoBehaviour
{
    private Button button;
    public void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClose);
    }

    public void OnClose()
    {
        PopupManagementGraphic popupManagementGraphic = GetComponentInParent<PopupManagementGraphic>();
        if (popupManagementGraphic != null)
        {
            popupManagementGraphic.ClosePopup();
        }
    }
}
