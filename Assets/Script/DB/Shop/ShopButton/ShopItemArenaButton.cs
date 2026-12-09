using System.Numerics;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using UniRx;

public class ShopItemArenaButton : MonoBehaviour
{
    [SerializeField] private Button purchaseButton;
    [SerializeField] private GameObject lockObject;
    [Inject] private ToastMessage toastMessage;

    public void Start()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.OnChangedItemValue.Subscribe(id =>
        {
            if (id == 31)
            {
                CheckUI();
            }
        }).AddTo(this);

        CheckUI();
    }

    public void CheckUI()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        BigInteger arenaTicket = itemsDB.GetItem(31).value;
        if (arenaTicket > 0)
        {
            lockObject.SetActive(true);
            purchaseButton.interactable = false;
        }
        else
        {
            lockObject.SetActive(false);
            purchaseButton.interactable = true;
        }
    }

    public void OnClcikLockButton()
    {
        toastMessage.DoMessage("아레나 입장권 모두 소진 시 구매 가능합니다.");
    }
}
