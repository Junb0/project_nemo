using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class AnotherWorldPopup : MonoBehaviour
{
    [Inject] private AnotherWorldEventSystem anotherWorldEventSystem;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private GameObject anotherWorldCleanStagePopupPrefab;
    [SerializeField] private GameObject anotherWorldFirstEnterPopupPrefab;

    [System.Serializable]
    public class SaveData
    {
        public bool isFirstEnter = true;
    }

    private SaveData saveData;

    public void Start()
    {
        saveData = SaveDataManager.Instance.Get<SaveData>("another_world_popup" + AnotherWorldEventSystem.SAVE_VERSION);

        if (saveData.isFirstEnter)
        {
            popupAgent.PushPopupPrefab(anotherWorldFirstEnterPopupPrefab);
            saveData.isFirstEnter = false;
        }
    }

    public void OnOpenClearStagePopup()
    {
        GameObject popup = popupAgent.PushPopupPrefab(anotherWorldCleanStagePopupPrefab);
    }

    public void OnOpenPassPopup()
    {
        GameObject popup = popupAgent.PushPopup("Popup/AnotherWorldPass");
    
        PassPopup_Ruby passPopup = popup.GetComponent<PassPopup_Ruby>();
        // passPopup.SetProduct("another_world_pass_1", anotherWorldEventSystem.CurrentPass);
    }

    public void OnOpenShopPopup()
    {
        GameObject popup = popupAgent.PushPopup("Popup/AnotherWorldShop");
        SMEventCoinShopPopup shopPopup = popup.GetComponent<SMEventCoinShopPopup>();
        shopPopup.SetCoinShop(anotherWorldEventSystem.CoinShopSystem);
    }
}
