using System.Collections.Generic;
using UnityEngine;

public class BoxItemInfoDatabase : Database
{
    [System.Serializable]
    public class BoxItemInfo
    {
        [CSVColumn] public int id;

        [CSVColumn] public string items;
        [CSVColumn] public int titleId;

        public List<ItemArgs> GetItems()
        {
            List<ItemArgs> itemArgsList = new List<ItemArgs>();
            string[] itemStrings = items.Split(';');
            foreach (var itemString in itemStrings)
            {
                string[] parts = itemString.Split(':');
                if (parts.Length == 2)
                {
                    int itemId = int.Parse(parts[0]);
                    int itemCount = int.Parse(parts[1]);
                    itemArgsList.Add(new ItemArgs(itemId, itemCount));
                }
            }
            return itemArgsList;
        }
    }

    public Dictionary<int, BoxItemInfo> boxItemInfos = new Dictionary<int, BoxItemInfo>();

    public BoxItemInfoDatabase()
    {
        List<BoxItemInfo> boxItemInfoList = TableManager.Get<BoxItemInfo>("Table/BoxItemInfo");
        foreach (var boxItemInfo in boxItemInfoList)
        {
            boxItemInfos.Add(boxItemInfo.id, boxItemInfo);
        }
    }

    public bool IsBoxItem(int id)
    {
        return boxItemInfos.ContainsKey(id);
    }

    public BoxItemInfo GetBoxItemInfo(int id)
    {
        if (boxItemInfos.TryGetValue(id, out BoxItemInfo boxItemInfo))
        {
            return boxItemInfo;
        }
        return null;
    }

    public BoxItem GetBoxItem(int id, ItemsData itemsData)
    {
        BoxItemInfo boxItemInfo = GetBoxItemInfo(id);
        if (boxItemInfo != null)
        {
            List<ItemArgs> itemArgs = boxItemInfo.GetItems();
            List<int> titleIds = new List<int>();
            titleIds.Add(boxItemInfo.titleId);
            return new BoxItem(id, itemsData, itemArgs, boxItemInfo.titleId != 0 ? titleIds : null);
        }
        return null;
    }
}
