using System.Linq;
using UnityEngine;
using Zenject;
using UniRx;
using UnityEngine.UI;

public class PresetSettingRowUI : MonoBehaviour
{
    [SerializeField] private NemoIcon nemoIcon;
    [SerializeField] private PresetEquipSlotUI[] presetEquipSlotUIs;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private Button equipSelectButton1;
    [SerializeField] private Button equipSelectButton2;

    private PresetDatabase.PresetSlotData currentSlotData;
    private System.IDisposable subscription;
    private int index = 0;

    public void Start()
    {
        nemoIcon.OnClickSubject.Subscribe(_ =>
        {
            OnNemoSelect();
        });

        equipSelectButton1.onClick.AddListener(() =>
        {
            OnEquipSelect(index, 0);
        });
        equipSelectButton2.onClick.AddListener(() =>
        {
            OnEquipSelect(index, 1);
        });
    }
    public void SetPresetSettingRowUI(PresetDatabase.PresetSlotData slotData, int index)
    {
        this.index = index;
        currentSlotData = slotData;
        nemoIcon.SetId(currentSlotData.nemoIds[index]);
        for(int i = 0; i < presetEquipSlotUIs.Length; ++i)
        {
            presetEquipSlotUIs[i].SetEquipmentIcon(slotData, currentSlotData.equipPresetDatas[index][i]);
        }
    }
    
    public void OnNemoSelect()
    {
        NemoSelectList nemoSelectList = popupAgent.PushPopup("Popup/NemoSelect").GetComponent<NemoSelectList>();

        int[] slotNemoIds = currentSlotData.nemoIds;
        UserNemoDB userNemoDB = DatabaseCenter.Get<UserNemoDB>();
        int[] hasNemoIds = userNemoDB.GetHasNemoIds();

        int[] targetNemoIds = hasNemoIds.Where(x => !slotNemoIds.Contains(x)).ToArray();
        nemoSelectList.OpenPopup(targetNemoIds, (selectedNemoId) =>
        {
            currentSlotData.SetNemoId(index, selectedNemoId);
            nemoIcon.SetId(selectedNemoId);
        });
    }

    public void OnEquipSelect(int nemoIndex, int equipIndex)
    {
        EquipmentSelectPopup equipmentSelectPopup = popupAgent.PushPopup("Popup/EquipmentSelectPopup").GetComponent<EquipmentSelectPopup>();
        equipmentSelectPopup.Init(currentSlotData, (selectedEquipmentData) => { 
            currentSlotData.equipPresetDatas[nemoIndex][equipIndex].SetPrimaryKey(selectedEquipmentData.primaryKey);
            subscription?.Dispose();

            presetEquipSlotUIs[equipIndex].SetEquipmentIcon(currentSlotData, currentSlotData.equipPresetDatas[nemoIndex][equipIndex]);
        });
    }
}
