using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class UIDText : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI uuidText;

    private void Start()
    {
        uuidText.text = OfflinePlayer.UID;
    }
    public void OnPasteUUID()
    {
        GUIUtility.systemCopyBuffer = uuidText.text;
    }
}
