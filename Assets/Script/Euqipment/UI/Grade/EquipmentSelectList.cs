using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class EquipmentSelectList : MonoBehaviour
{
    [SerializeField] private EquipmentIconWithNemo equipmentIconsPrefab;
    private List<EquipmentIconWithNemo> spawnedEquipmentIcons = new List<EquipmentIconWithNemo>();
    public List<EquipmentIconWithNemo> SpawnedEquipmentIcons => spawnedEquipmentIcons;
    [SerializeField] private Transform content;
    public Subject<EquipmentData> OnClickEquipment = new Subject<EquipmentData>();
    private CompositeDisposable disposables = new CompositeDisposable();

    public void SetData(EquipmentData[] targetData)
    {
        Clear();
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        for(int i = 0; i < targetData.Length; ++i)
        {
            EquipmentIconWithNemo equipmentIconWithNemo = ObjectPool.Spawn(equipmentIconsPrefab, content);
            equipmentIconWithNemo.transform.localScale = Vector3.one;
            disposables.Add(equipmentIconWithNemo.OnClickEquipmentIcon.Subscribe(OnClickEquipmentIcon));
            equipmentIconWithNemo.SetEquipmentData(targetData[i]);
            int targetNemo = targetData[i].equipmentingNemo;
            equipmentIconWithNemo.SetNemo(targetNemo);

            // if(targetNemo > 0)
            // {
            //     equipmentIconWithNemo.SetInteractable(false);
            // }
            // else
            // {
            //     equipmentIconWithNemo.SetInteractable(true);
            // }

            spawnedEquipmentIcons.Add(equipmentIconWithNemo);
        }
    }

    public void Clear()
    {
        disposables.Clear();
        for(int i = 0; i < spawnedEquipmentIcons.Count; ++i)
        {
            ObjectPool.Recycle(spawnedEquipmentIcons[i]);
        }

        spawnedEquipmentIcons.Clear();
    }

    public void OnClickEquipmentIcon(EquipmentData equipmentData)
    {
        OnClickEquipment.OnNext(equipmentData);
    }
}
