using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;

public class UUIDText : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI uuidText;

    private void Start()
    {
        uuidText.text = Backend.BMember.GetUserInfo().GetReturnValuetoJSON()["row"]["gamerId"].ToString();
    }
    public void OnPasteUUID()
    {
        GUIUtility.systemCopyBuffer = uuidText.text;
    }
}
