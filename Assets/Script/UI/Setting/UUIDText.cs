using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UUIDText : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI uuidText;

    private void Start()
    { }
    public void OnPasteUUID()
    {
        GUIUtility.systemCopyBuffer = uuidText.text;
    }
}
