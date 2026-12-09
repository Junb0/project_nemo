using System.Collections;
using System.Collections.Generic;
using BackEnd;
using TMPro;
using UnityEngine.UI;
using UnityEngine;
using UniRx;

public class Inventory : MonoBehaviour
{
    [SerializeField] private GameObject itemPanel;
    [SerializeField] private InventoryItemIcon itemIconPrefab;
    [SerializeField] private EquipmentIcon equipmentIconPrefab;

    [SerializeField] private InventoryItemSystem inventoryItemSystem;

    [SerializeField] private TextMeshProUGUI maxText;

    private List<InventoryItemIcon> itemIcons = new List<InventoryItemIcon>();
    private List<EquipmentIcon> equipmentIcons = new List<EquipmentIcon>();
    private int category = 1;

    private CompositeDisposable disposables = new CompositeDisposable();
    
    public void Clear()
    {
        for(int i = 0; i < itemIcons.Count; ++i)
        {
            if(itemIcons[i] == null)
                continue;
            ObjectPool.Recycle(itemIcons[i]);
        }

        for(int i = 0; i < equipmentIcons.Count; ++i)
        {
            if(equipmentIcons[i] == null)
                continue;
            ObjectPool.Recycle(equipmentIcons[i]);
        }

        itemIcons.Clear();
        disposables.Clear();
        equipmentIcons.Clear();
    }

    public void SetEquipment()
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();

        EquipmentData[] equipmentDatas = userEquipmentDB.EquipmentDatas.ToArray();

        for(int i = 0; i < equipmentDatas.Length; ++i)
        {
            if(equipmentDatas[i] == null)
                continue;

            EquipmentIcon equipmentIcon = ObjectPool.Spawn(equipmentIconPrefab, itemPanel.transform);
            equipmentIcon.transform.localScale = Vector3.one;
            equipmentIcon.SetEquipmentData(equipmentDatas[i]);
            equipmentIcon.SetActiveEquipmentInfo(false);
            int index = i;
            disposables.Add(equipmentIcon.OnClickEquipmentIcon.Subscribe((icon) =>
            {
                inventoryItemSystem.OnClickEquipment(equipmentDatas[index]);
            }).AddTo(this));

            equipmentIcons.Add(equipmentIcon);
        }

        // maxText.text = string.Format("{0}/{1}", equipmentDatas.Length - userEquipmentDB.GetEmptyCount(), UserEquipmentDB.MAX_EQUIPMENT_COUNT);
    }

    public void SetItem()
    {
        ItemInfoDatabase itemInfoDatabase = DatabaseCenter.Get<ItemInfoDatabase>();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemInfoDatabase.ItemData[] itemData = itemInfoDatabase.GetItems(category, true);

        for(int i = 0; i < itemData.Length; ++i)
        {
            ItemsData data = itemsDB.GetItem(itemData[i].id);
            if(data.value <= 0)
                continue;
            InventoryItemIcon itemIcon = ObjectPool.Spawn(itemIconPrefab, itemPanel.transform);
            itemIcon.transform.localScale = Vector3.one;
            itemIcon.SetItem(itemData[i].id, data, (InventoryItemSystem.ItemType)(category));
            itemIcons.Add(itemIcon);

            disposables.Add(itemIcon.OnClickItem.Subscribe((icon) =>
            {
                inventoryItemSystem.OnClickItem(icon);
            }).AddTo(this));
        }

        maxText.text = "";
    }

    public void SetCategory(int category)
    {
        Clear();
        this.category = category;

        if(category != 2)
            SetItem();
        else if(category == 2)
            SetEquipment();
    }
}