using UnityEngine;
using Zenject;

public class SpringPicnicPopup : MonoBehaviour
{
    [SerializeField] private PopupAgent popupAgent;
    [SerializeField] private SMEventCoinShopPopup coinShopPopup;
    [Inject] private SprigEventSystem springPicnicSystem;

    public void Start()
    {
    }

    public void OnOpenShopPopup()
    {
        GameObject popup = popupAgent.PushPopupPrefab(coinShopPopup.gameObject);
        SMEventCoinShopPopup shopPopup = popup.GetComponent<SMEventCoinShopPopup>();
        shopPopup.SetCoinShop(springPicnicSystem.CoinShopSystem);
    }
}
