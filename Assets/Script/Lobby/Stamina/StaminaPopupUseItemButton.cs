using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class StaminaPopupUseItemButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private ItemIconUI[] itemIconUIs;
    [Inject] private PopupAgent popupAgent;
    public void OnEnable()
    {
        SetButton();
    }

    public void SetButton()
    {
        bool hasBattery = false;

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemArgs battery1 = new ItemArgs(1, itemsDB.GetItem(1).value);
        ItemArgs battery2 = new ItemArgs(2, itemsDB.GetItem(2).value);
        ItemArgs battery3 = new ItemArgs(3, itemsDB.GetItem(3).value);

        itemIconUIs[0].SetItem(battery1);
        itemIconUIs[1].SetItem(battery2);
        itemIconUIs[2].SetItem(battery3);
   
        if (battery1.value > 0 || battery2.value > 0 || battery3.value > 0)
        {
            hasBattery = true;
        }
        button.interactable = hasBattery;
    }

    public void OpenInventory()
    {
        popupAgent.ClosePopup();
        popupAgent.PushPopup("Popup/Inventory");
    }
}
