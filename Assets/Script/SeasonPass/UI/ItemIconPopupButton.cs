using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UnityEngine.UI;

public class ItemIconPopupButton : MonoBehaviour
{
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private ItemIconUI itemIconUI;
    private Button button;
    public void Start()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnClick);
        }
    }

    public void OnClick()
    {
        if(popupAgent != null)
        {
            if(itemIconUI.Id > 1000 && itemIconUI.Id < 2000)
            {
                NemoInfoUI nemoInfoUI = popupAgent.PushPopup("Popup/UnitInfo").GetComponent<NemoInfoUI>();
                UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
                int realLevel = userNemoDB.GetNemoData(itemIconUI.Id).level;
                int level = userNemoDB.GetLevel(itemIconUI.Id);
                nemoInfoUI.SetId(itemIconUI.Id, realLevel, level);

                return;
            }

            if(itemIconUI.Id > 5000)
            {
                EquipmentInfoPopup equipmentInfoPopup = popupAgent.PushPopup("Popup/EquipmentInfo").GetComponent<EquipmentInfoPopup>();
                EquipmentData equipmentData = new EquipmentData();
                equipmentData.equipmentId = itemIconUI.Id;
                equipmentData.level = (int)itemIconUI.Amount;
                equipmentData.optionInfos = new EquipmentOptionInfo[0]; // Assuming no options for simplicity
                equipmentInfoPopup.SetEquipment(equipmentData);
                return;
            }

            InventoryItemInfo inventoryItemInfo = popupAgent.PushPopup("Popup/ItemInfo").GetComponent<InventoryItemInfo>();
            if (inventoryItemInfo != null)
            {
                ItemsData itemData = new ItemsData();
                itemData.value = itemIconUI.Amount;
                inventoryItemInfo.SetItem(itemIconUI.Id, itemData);
            }
        }
    }
}
