using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentLevelResetQuestionPopup : YesOrNoPopup
{
    [SerializeField] private ItemIconUI[] items;
    public void SetRewards(List<ItemArgs> itemArgs)
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (i < itemArgs.Count)
            {
                items[i].SetItem(itemArgs[i]);
                items[i].gameObject.SetActive(true);
            }
            else
            {
                items[i].gameObject.SetActive(false);
            }
        }
    }
}
