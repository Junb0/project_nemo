using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SavingDebugText : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI textMeshProUGUI;

    public void Update()
    {
        PlayerDataManager playerDataManager = SaveDataManager.Instance.RemoteSaveDataSaver as PlayerDataManager;
        textMeshProUGUI.gameObject.SetActive(playerDataManager.IsUploading);
    }
}
