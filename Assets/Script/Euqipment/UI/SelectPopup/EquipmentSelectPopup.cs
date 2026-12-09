using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;
using Zenject;

public class EquipmentSelectPopup : MonoBehaviour
{
    [SerializeField] private EquipmentIconWithNemo equipmentIconPrefab;
    private List<EquipmentIconWithNemo> spawnedEquipmentIcons = new List<EquipmentIconWithNemo>();
    public List<EquipmentIconWithNemo> SpawnedEquipmentIcons => spawnedEquipmentIcons;
    [SerializeField] private Transform content;
    [Inject] private PopupAgent popupAgent;
    private CompositeDisposable disposables = new CompositeDisposable();

    private int nemoId = 0;

    public Subject<EquipmentData> OnSelect = new Subject<EquipmentData>();
    public System.Action<EquipmentData> OnSelectAction;

    public void Clear()
    {
        disposables.Clear();
        for (int i = 0; i < spawnedEquipmentIcons.Count; ++i)
        {
            ObjectPool.Recycle(spawnedEquipmentIcons[i]);
        }

        spawnedEquipmentIcons.Clear();
        OnSelect = new Subject<EquipmentData>();
    }

    public void Init(PresetDatabase.PresetSlotData slotData, System.Action<EquipmentData> onSelectAction)
    {
        Clear();
        OnSelectAction = onSelectAction;
        
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();

        int[] hasPrimaryKeys = slotData.equipPresetDatas.Values
            .SelectMany(equipPresetDatas => equipPresetDatas)
            .Where(equipPresetData => equipPresetData != null)
            .Select(equipPresetData => equipPresetData.primaryKey)
            .ToArray();

        EquipmentData[] data =  userEquipmentDB.EquipmentDatas.Where(x => x != null && !hasPrimaryKeys.Contains(x.primaryKey)).ToArray();
        data = data.OrderByDescending(x => equipmentInfoDatabase.GetEquipmentInfo(x.equipmentId).grade)
            .ThenByDescending(x => x.level).ToArray();
        disposables.Clear();

        for (int i = 0; i < data.Length; i++)
        {
            if (i < data.Length)
            {
                if(data[i] == null)
                {
                    continue;
                }

                EquipmentIconWithNemo newIcon = ObjectPool.Spawn(equipmentIconPrefab, content);
                newIcon.transform.localScale = Vector3.one;
                disposables.Add(newIcon.OnClickEquipmentIcon.Subscribe(OnSelectEquipment).AddTo(this));
                spawnedEquipmentIcons.Add(newIcon);

                newIcon.gameObject.SetActive(true);
                newIcon.SetEquipmentData(data[i]);

                int eqNemo = 0;

                int[] keys = slotData.equipPresetDatas.Keys.ToArray();
                for (int k = 0; k < keys.Length; k++)
                {
                    PresetDatabase.EquipPresetData equipPresetData
                        = slotData.equipPresetDatas[keys[k]].FirstOrDefault(e => e != null && e.primaryKey == data[i].primaryKey);
                    if (equipPresetData != null)
                    {
                        eqNemo = slotData.nemoIds[keys[k]];
                        break;
                    }
                }

                newIcon.SetNemo(eqNemo);
                newIcon.SetInteractable(true);
                newIcon.SetActiveNemoLevel(false);
            }
        }
    }

    public void Init(int nemoId, System.Action<EquipmentData> onSelectAction)
    {
        Clear();
        this.nemoId = nemoId;
        OnSelectAction = onSelectAction;

        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        EquipmentData[] data =  userEquipmentDB.EquipmentDatas.Where(x => x != null).ToArray();

        data = data.OrderByDescending(x => equipmentInfoDatabase.GetEquipmentInfo(x.equipmentId).grade)
            .ThenByDescending(x => x.level).ToArray();

        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        UserNemoDB.NemoData nemoData = userNemoDB.GetNemoData(nemoId);
        int nemoLevel = nemoData.level;

        disposables.Clear();

        for (int i = 0; i < data.Length; i++)
        {
            if (i < data.Length)
            {
                if(data[i] == null)
                {
                    continue;
                }

                EquipmentIconWithNemo newIcon = ObjectPool.Spawn(equipmentIconPrefab, content);
                newIcon.transform.localScale = Vector3.one;
                disposables.Add(newIcon.OnClickEquipmentIcon.Subscribe(OnSelectEquipment).AddTo(this));
                spawnedEquipmentIcons.Add(newIcon);

                newIcon.gameObject.SetActive(true);
                newIcon.SetEquipmentData(data[i]);

                int eqNemo = data[i].equipmentingNemo;

                newIcon.SetNemo(eqNemo);
                newIcon.SetInteractable(true);
                newIcon.SetActiveNemoLevel(false);
            }
        }
    }

    public void OnSelectEquipment(EquipmentData equipmentData)
    {
        OnSelectAction?.Invoke(equipmentData);
        OnSelect.OnNext(equipmentData);

        OnSelectAction = null;

        popupAgent?.ClosePopup();
    }
}
