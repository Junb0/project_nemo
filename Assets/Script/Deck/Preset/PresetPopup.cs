using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UniRx;
using System.Linq;

public class PresetPopup : MonoBehaviour
{
    [SerializeField] private PresetSlotUI presetSlotUIPrefab;
    [SerializeField] private Transform contentParent;
    [Inject] private PopupAgent popupAgent;

    private List<PresetSlotUI> presetSlotUIs = new List<PresetSlotUI>();

    public void Start()
    {
        PresetDatabase presetDatabase = DatabaseCenter.Get<PresetDatabase>();

        for(int i = 0; i < presetDatabase.CurrentSaveData.presetSlotDatas.Count; i++)
        {
            PresetDatabase.PresetSlotData presetSlotData = presetDatabase.CurrentSaveData.presetSlotDatas[i];

            PresetSlotUI presetSlotUI = ObjectPool.Spawn(presetSlotUIPrefab, contentParent);
            presetSlotUI.transform.localScale = Vector3.one;
            presetSlotUI.gameObject.SetActive(true);
            presetSlotUI.SetPresetSlotUI(presetSlotData);
            presetSlotUIs.Add(presetSlotUI);

            presetSlotUI.SetIndex(i);
        }

        presetSlotUIs.Select(ui => ui.OnClickPresetSlotUI.Subscribe(slotData =>
        {
            OpenSetting(slotData);
        })).ToList();
    }

    public void OpenSetting(PresetDatabase.PresetSlotData slotData)
    {
        PresetSettingPopup presetSettingPopup = popupAgent.PushPopup("Popup/PresetSetting").GetComponent<PresetSettingPopup>();
        presetSettingPopup.SetSlotData(slotData);
    }
}
