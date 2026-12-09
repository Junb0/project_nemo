using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class InventoryItemIcon : MonoBehaviour
{
    private ItemsData itemsData;
    public ItemsData ItemsData => itemsData;
    private InventoryItemSystem.ItemType itemType;
    public InventoryItemSystem.ItemType ItemType => itemType;
    private int id;
    public int Id => id;

    public Subject<InventoryItemIcon> OnClickItem = new Subject<InventoryItemIcon>();

    [SerializeField] private ItemIconUI itemIconUI;
    public void SetItem(int id, ItemsData itemsData, InventoryItemSystem.ItemType itemType)
    {
        this.id = id;
        this.itemsData = itemsData;
        this.itemType = itemType;

        itemIconUI.SetItem(id, itemsData.value);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.OnChangedItemValue.Where(_id => _id == this.id).Subscribe(_id =>
        {
            itemIconUI.SetItem(id, itemsDB.GetItem(_id).value);

            if(itemsDB.GetItem(_id).value <= 0)
            {
                ObjectPool.Recycle(this);
            }
        }).AddTo(this);
    }

    public void OnClick()
    {
        OnClickItem.OnNext(this);
    }
}
