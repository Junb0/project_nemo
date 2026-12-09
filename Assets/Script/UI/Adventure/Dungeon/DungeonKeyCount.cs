using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Numerics;
using UniRx;

public class DungeonKeyCount : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private ItemIconUI itemIconUI;
    [SerializeField] private int id;
    [SerializeField] private int maxKeyCount = 2;
    public void Start()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        itemsDB.OnChangedItemValue.Subscribe((key) =>
        {
            if(key == id)
            {
                SetItem();
            }
        }).AddTo(this);

        itemIconUI?.SetItem(id, 0);
        SetItem();
    }  

    public void SetMaxKeyCount(int count)
    {
        maxKeyCount = count;
        SetItem();
    }

    public void SetItem()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger keyCount = itemsDB.GetItem(id).value;
        if(keyCount > maxKeyCount)
        {
            text.text = keyCount.ToString() + " / " + maxKeyCount.ToString();
        }
        else
        {
            text.text = keyCount.ToString() + " / " + maxKeyCount.ToString();
        }
    }
}
