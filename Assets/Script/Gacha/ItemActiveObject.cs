using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class ItemActiveObject : MonoBehaviour
{
    [SerializeField] private GameObject activeObject;
    [SerializeField] private int itemId;
    [SerializeField] private int activeCount = 0;

    public void Start()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        UpdateObject();

        itemsDB.OnChangedItemValue.Subscribe((item) =>
        {
            if(item == itemId)
            {
                UpdateObject();
            }
        }).AddTo(this);
        
    }

    public void UpdateObject()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        if(itemsDB.GetItem(itemId).value >= activeCount)
        {
            activeObject.SetActive(true);
        }
        else
        {
            activeObject.SetActive(false);
        }
    }
}
