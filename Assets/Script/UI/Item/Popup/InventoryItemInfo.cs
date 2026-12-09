using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Numerics;
using BigNumber;

public class InventoryItemInfo : MonoBehaviour
{
    private ItemsData itemsData;
    
    [SerializeField] private ItemIconUI itemIconUI;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI maxCountText;

    private int id;
    public void SetItem(int id, ItemsData itemsData)
    {
        this.id = id;
        ItemInfoDatabase itemInfoDatabase = DatabaseCenter.Get<ItemInfoDatabase>();

        ItemInfoDatabase.ItemData itemData = itemInfoDatabase.GetItemData(id);

        this.itemsData = itemsData;
        itemIconUI.SetItem(id, itemsData.value);
        nameText.text = itemData.name;
        descriptionText.text = itemData.description;

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger nowCount = itemsDB.GetItem(id).value;
        string countText = BigIntegerManager.GetUnit(nowCount);
        maxCountText.text = "보유 수량: " + countText;
    }
}
