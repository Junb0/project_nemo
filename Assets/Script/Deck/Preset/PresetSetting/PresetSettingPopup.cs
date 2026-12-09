using UnityEngine;
using System.Collections.Generic;
using UniRx;
using System.Linq;
using Zenject;
public class PresetSettingPopup : MonoBehaviour
{
    [SerializeField] private PresetSettingRowUI[] presetSettingRowUIs;
    [SerializeField] private ItemIconUI equipStoneIconUI;
    [SerializeField] private ItemIconUI goldIconUI;

    private Dictionary<int, ItemArgs> useableEquipCurrency = new Dictionary<int, ItemArgs>();

    private PresetDatabase.PresetSlotData currentSlotData;
    private CompositeDisposable disposable = new CompositeDisposable();

    [Inject] private ToastMessage toastMessage;
    public void Start()
    {
        // PresetDatabase presetDatabase = DatabaseCenter.Get<PresetDatabase>();

        // useableEquipCurrency = presetDatabase.GetUseableEquipCurrency();
        // ItemArgs stone = null;
        // ItemArgs gold = null;

        // if(useableEquipCurrency.ContainsKey(30))
        // {
        //     stone = useableEquipCurrency[30];
        //     equipStoneIconUI.SetItem(stone);
        // }

        // if(useableEquipCurrency.ContainsKey(11))
        // {
        //     gold = useableEquipCurrency[11];
        //     goldIconUI.SetItem(gold);
        // }

        PresetDatabase presetDatabase = DatabaseCenter.Get<PresetDatabase>();
        presetDatabase.OnUndoAddEquipLevel
            .Subscribe(_ =>
            {
                toastMessage.DoMessage("재화가 부족합니다.");
            })
            .AddTo(gameObject);

        presetDatabase.OnTryMaxLevelOver
            .Subscribe(_ =>
            {
                toastMessage.DoMessage("최대 레벨을 초과할 수 없습니다.");
            })
            .AddTo(gameObject);
    }

    public void UpdateUseableEquip()
    {
        PresetDatabase presetDatabase = DatabaseCenter.Get<PresetDatabase>();

        Dictionary<int, ItemArgs> used = presetDatabase.GetUsedEquipCurrency(currentSlotData);
        ItemArgs stone = null;
        ItemArgs gold = null;

        if(useableEquipCurrency.ContainsKey(30))
        {
            stone = useableEquipCurrency[30] - (used.ContainsKey(30) ? used[30] : new ItemArgs(30, 0));
            equipStoneIconUI.SetItem(stone);
        }

        if(useableEquipCurrency.ContainsKey(11))
        {
            gold = useableEquipCurrency[11] - (used.ContainsKey(11) ? used[11] : new ItemArgs(11, 0));
            goldIconUI.SetItem(gold);
        }
    }

    public void SetSlotData(PresetDatabase.PresetSlotData slotData)
    {
        currentSlotData = slotData;
        for(int i = 0; i < presetSettingRowUIs.Length; ++i)
        {
            presetSettingRowUIs[i].SetPresetSettingRowUI(slotData, i);
        }
        PresetDatabase presetDatabase = DatabaseCenter.Get<PresetDatabase>();
        useableEquipCurrency = presetDatabase.GetUseableEquipCurrency();
        UpdateUseableEquip();
        disposable.Clear();

        foreach(var element in slotData.equipPresetDatas.Values)
        {
            foreach(var equipData in element)
            {
                disposable.Add(equipData.OnTargetLevelChanged
                    .Subscribe(_ =>
                    {
                        UpdateUseableEquip();
                    })
                    .AddTo(disposable));
            }
        }
    }
}
