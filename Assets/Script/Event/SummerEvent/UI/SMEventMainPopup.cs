using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class SMEventMainPopup : MonoBehaviour
{
    [Inject] private PopupAgent popupAgent;
    [Inject(Id = "1")] private SummerEventSystem summerEventSystem;
    
    public void OpenCoinShop()
    {
        popupAgent.PushPopup("Popup/SMEventCoinShopPopup");
    }

    public void OpenRoullet()
    {
        popupAgent.PushPopup("Popup/SMEventRoulletPopup");
    }

    public void OnOpenQuest()
    {
        SMEventQuestPopup questPopup = popupAgent.PushPopup("Popup/SMEventQuestPopup").GetComponent<SMEventQuestPopup>();

        // questPopup.SetQuestSystem(summerEventSystem.QuestSystem, 1);
    }

    public void OpenStage()
    {
        popupAgent.PushPopup("Popup/SMEventStage");
    }
}
