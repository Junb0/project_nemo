using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BackEnd;
public class UIDText : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI uuidText;

    private void Start()
    {
        uuidText.text = Backend.UID;
    }
    public void OnPasteUUID()
    {
        GUIUtility.systemCopyBuffer = uuidText.text;
    }
}
