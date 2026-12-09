using UnityEngine;
using Zenject;

public class NemoLandPopup : MonoBehaviour
{
    [SerializeField] private PopupAgent popupAgent;
    [Inject] private BingoEventSystem bingoEventSystem;
    [Inject] private NemoLandSystem nemoLandSystem;

    public void Start()
    {
    }

    public void OnOpenQuest()
    {
        GameObject popup = popupAgent.PushPopup("Popup/HalfBingoQuest");
        SMEventQuestPopup questPopup = popup.GetComponent<SMEventQuestPopup>();
        questPopup.SetQuestSystem(bingoEventSystem.SMEventQuestSystem, 10);
    }

    public void OnOpenShopPopup()
    {
        GameObject popup = popupAgent.PushPopup("Popup/NemoLandShop");
        SMEventCoinShopPopup shopPopup = popup.GetComponent<SMEventCoinShopPopup>();
        shopPopup.SetCoinShop(nemoLandSystem.CoinShopSystem);
    }

    public void OnOpenBingoEventPopup()
    {
        GameObject popup = popupAgent.PushPopup("Popup/NemoLandBingo");
        BingoEventPopup bingoPopup = popup.GetComponent<BingoEventPopup>();
        bingoPopup.Init(bingoEventSystem);
    }
}
