using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using DG.Tweening;
using UniRx;
using FlowDot.Events;

public class ItemRewardPopup : MonoBehaviour
{
    [SerializeField] private Transform content;
    [SerializeField] private ItemIconUI itemIconUIPrefab;
    [SerializeField] private EquipmentIcon equipmentIconUIPrefab;

    private List<ItemIconUI> itemIconUIPools = new List<ItemIconUI>();
    private List<EquipmentIcon> equipmentIconUIPools = new List<EquipmentIcon>();

    public void SetReward(KeyValuePair<int, ItemsData>[] data)
    {
        Clear();

        EventBroadcaster.Broadcast(new PlaySFX(101, Vector3.zero));

        for(int i = 0; i < data.Length; ++i)
        {
            int index = i;
            Observable.Timer(System.TimeSpan.FromSeconds(index * 0.06f)).Subscribe(_ =>
            {
                ItemArgs item = new ItemArgs(data[index].Key, data[index].Value.value);
                SetItem(item);
            });
        }
    }

    public void SetReward(List<ItemArgs> itemArgs)
    {
        Clear();

        EventBroadcaster.Broadcast(new PlaySFX(101, Vector3.zero));

        if(itemArgs == null)
        {
            return;
        }
        for(int i = 0; i < itemArgs.Count; ++i)
        {
            int index = i;
            Observable.Timer(System.TimeSpan.FromSeconds(index * 0.06f)).Subscribe(_ =>
            {
                SetItem(itemArgs[index]);
            });
        }
    }

    public void Clear()
    {
        for(int i = 0; i < itemIconUIPools.Count; ++i)
        {
            ObjectPool.Recycle(itemIconUIPools[i]);
        }

        for(int i = 0; i < equipmentIconUIPools.Count; ++i)
        {
            ObjectPool.Recycle(equipmentIconUIPools[i]);
        }

        itemIconUIPools.Clear();
        equipmentIconUIPools.Clear();
    }

    public void SetItem(ItemArgs item)
    {
        if(item.id > 5000)
        {
            AddEquipmentIcon(item);
        }
        else
        {
            AddItemIcon(item);
        }
    }

    public void AddItemIcon(ItemArgs item)
    {
        ItemIconUI itemIcon = ObjectPool.Spawn(itemIconUIPrefab, content);
        itemIcon.SetItem(item.id, item.value);
        itemIcon.transform.localScale = Vector3.zero;
        itemIcon.transform.DOScale(Vector3.one, 0.2f);
        itemIconUIPools.Add(itemIcon);
    }

    public void AddEquipmentIcon(ItemArgs item)
    {
        EquipmentIcon equipmentIcon = ObjectPool.Spawn(equipmentIconUIPrefab, content);
        equipmentIcon.SetItemIcon(item.id);
        equipmentIcon.SetInfoButtonActive(false);
        equipmentIcon.SetLevelText((int)item.value);
        equipmentIcon.transform.localScale = Vector3.zero;
        equipmentIcon.transform.DOScale(Vector3.one, 0.2f);

        equipmentIconUIPools.Add(equipmentIcon);
    }
}
