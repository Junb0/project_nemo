using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class PresetSlotUI : MonoBehaviour
{
    [SerializeField] private NemoIcon[] nemoIcons;

    [SerializeField] private PresetEquipSlotUI[] presetEquipSlotUI_1;
    [SerializeField] private PresetEquipSlotUI[] presetEquipSlotUI_2;
    [SerializeField] private PresetEquipSlotUI[] presetEquipSlotUI_3;
    [SerializeField] private PresetEquipSlotUI[] presetEquipSlotUI_4;
    [SerializeField] private PresetEquipSlotUI[] presetEquipSlotUI_5;
    [SerializeField] private TextMeshProUGUI presetNameText;
    [SerializeField] private Image bannerImage;
    [SerializeField] private Sprite[] bannerSprites;

    public Subject<PresetDatabase.PresetSlotData> OnClickPresetSlotUI = new Subject<PresetDatabase.PresetSlotData>();
    
    private PresetDatabase.PresetSlotData currentPresetSlotData;
    private System.IDisposable subscription;

    public void SetIndex(int index)
    {
        presetNameText.text = $"장비 프리셋 {index + 1}";
        bannerImage.sprite = bannerSprites[index % bannerSprites.Length];
    }
    
    public void SetPresetSlotUI(PresetDatabase.PresetSlotData presetSlotData)
    {
        currentPresetSlotData = presetSlotData;

        subscription?.Dispose();
        subscription = presetSlotData.OnNemoIdChanged.Subscribe(index =>
        {
            int nemoId = presetSlotData.nemoIds[index];
            nemoIcons[index].SetId(nemoId);
        }).AddTo(this);

        for(int i = 0; i < nemoIcons.Length; i++)
        {
            int nemoId = presetSlotData.nemoIds[i];
            nemoIcons[i].SetId(nemoId);
        }
        
        for(int i = 0; i < 5; ++i)
        {
            PresetDatabase.EquipPresetData[] equipPresetDatas = presetSlotData.equipPresetDatas[i];
            for(int j = 0; j < 2; ++j)
            {
                switch(i)
                {
                    case 0:
                        presetEquipSlotUI_1[j].SetEquipmentIcon(presetSlotData, equipPresetDatas[j]);
                        break;
                    case 1:
                        presetEquipSlotUI_2[j].SetEquipmentIcon(presetSlotData, equipPresetDatas[j]);
                        break;
                    case 2:
                        presetEquipSlotUI_3[j].SetEquipmentIcon(presetSlotData, equipPresetDatas[j]);
                        break;
                    case 3:
                        presetEquipSlotUI_4[j].SetEquipmentIcon(presetSlotData, equipPresetDatas[j]);
                        break;
                    case 4:
                        presetEquipSlotUI_5[j].SetEquipmentIcon(presetSlotData, equipPresetDatas[j]);
                        break;
                }
            }
        }
    }

    public void OnClickEditButton()
    {
        OnClickPresetSlotUI.OnNext(currentPresetSlotData);
    }

    public void OnClickApplyButton()
    {
        PresetDatabase presetDatabase = DatabaseCenter.Get<PresetDatabase>();
        presetDatabase.ApplyDeck(currentPresetSlotData);
    }
    public void OnDistroy()
    {
        subscription?.Dispose();
    }

    public void OnDisable()
    {
        subscription?.Dispose();
    }
}
