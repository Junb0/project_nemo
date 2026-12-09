using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemInfoDatabase : Database
{
    public struct ItemData
    {
        public int id;
        public string name;
        public string description;
        public int category;
        public int sortingpriority;
        public int rarity;
        public bool isSingleItem;
    }

    private Dictionary<int, ItemData> itemDataDic = new Dictionary<int, ItemData>();
    public Dictionary<int, ItemData> ItemDataDic { get { return itemDataDic; } }
    public ItemInfoDatabase()
    {
        Load();
    }
    public void Load()
    {
        itemDataDic.Clear();

        var table = ReadResource("Table/item_info");
        
        for (int i = 0; i < table.Count; i++)
        {
            ItemData itemData = new ItemData();
            itemData.id = GetInt(table[i], "item_id");
            itemData.name = GetString(table[i], "item_name");
            itemData.description = GetString(table[i], "item_description");
            itemData.category = GetInt(table[i], "item_category");
            itemData.sortingpriority = GetInt(table[i], "item_sortingpriority");
            itemData.rarity = GetInt(table[i], "item_rarity");
            itemData.isSingleItem = GetBool(table[i], "is_single_item", false);

            itemDataDic.Add(itemData.id, itemData);
        }
    }

    public ItemData GetItemData(int id)
    {
        if(itemDataDic.ContainsKey(id) == false)
        {
            return new ItemData();
        }
        return itemDataDic[id];
    }

    public int GetRarity(int id)
    {
        if(id > 5000)
        {
            EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
            return equipmentInfoDatabase.GetEquipmentInfo(id).grade;
        }

        if (itemDataDic.ContainsKey(id) == false)
        {
            return 0; // Default rarity if not found
        }
        return itemDataDic[id].rarity;
    }

    public ItemData[] GetItems(int category, bool isSort = false)
    {
        List<ItemData> items = new List<ItemData>();
        foreach(var item in itemDataDic)
        {
            if(item.Value.category == category)
            {
                items.Add(item.Value);
            }
        }

        if(isSort)
        {
            items.Sort((a, b) => a.sortingpriority.CompareTo(b.sortingpriority));
        }

        return items.ToArray();
    }
}
