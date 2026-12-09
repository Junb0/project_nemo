using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using Unity.VisualScripting;

public class PresetEquipSlotUI : MonoBehaviour
{
    [SerializeField] private EquipmentIcon equipmentIcon;
    [SerializeField] private TextMeshProUGUI levelText;

    private PresetDatabase.PresetSlotData currentSlotData;
    private PresetDatabase.EquipPresetData currentEquipPresetData;

    [SerializeField] private Button discountLevelButton;
    [SerializeField] private Button discount10LevelButton;
    [SerializeField] private Button addLevelButton;
    [SerializeField] private Button add10LevelButton;

    [SerializeField] private Button releaseButton;

    private CompositeDisposable equipDisposable = new CompositeDisposable();

    public void Start()
    {
        if(discountLevelButton != null)
        {
            discountLevelButton.onClick.AddListener(() =>
            {
                AddLevel(-1);
            });
        }
        if(addLevelButton != null)
        {
            addLevelButton.onClick.AddListener(() =>
            {
                AddLevel(1);
            });
        }
        if(discount10LevelButton != null)
        {
            discount10LevelButton.onClick.AddListener(() =>
            {
                AddLevel(-10);
            });
        }

        if(add10LevelButton != null)
        {
            add10LevelButton.onClick.AddListener(() =>
            {
                AddLevel(10);
            });
        }

        if(releaseButton != null)
        {
            releaseButton.onClick.AddListener(() =>
            {
                ReleaseEquipment();
            });
        }
    }

    public void OnDistroy()
    {
        equipDisposable.Clear();
    }

    public void OnDisable()
    {
        equipDisposable.Clear();
    }

    public void SetEquipmentIcon(PresetDatabase.PresetSlotData slotData, PresetDatabase.EquipPresetData equipPresetData)
    {
        currentSlotData = slotData;
        currentEquipPresetData = equipPresetData;
        if(equipPresetData == null)
        {
            equipmentIcon.SetEquipmentData(null);
            levelText.text = string.Empty;
            releaseButton?.gameObject.SetActive(false);
            return;
        }
        equipDisposable.Clear();

        equipPresetData.OnTargetLevelChanged.Subscribe(level =>
        {
            levelText.text = $"Lv. {level}";
        }).AddTo(this.gameObject);

        equipPresetData.OnPrimaryKeyChanged.Subscribe(primaryKey =>
        {
            UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();

            EquipmentData equipmentData = userEquipmentDB.GetEquipmentDataByPrimaryKey(equipPresetData.primaryKey);
            equipmentIcon.SetEquipmentData(equipmentData);
            releaseButton?.gameObject.SetActive(equipmentData != null);
        }).AddTo(this.gameObject);

        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();

        EquipmentData equipmentData = userEquipmentDB.GetEquipmentDataByPrimaryKey(equipPresetData.primaryKey);
        if(equipmentData != null)
        {
            equipmentIcon.SetEquipmentData(equipmentData);
            levelText.text = $"Lv. {equipPresetData.targetLevel}";
            releaseButton?.gameObject.SetActive(true);
            return;
        }
        else
        {
            equipmentIcon.SetEquipmentData(null);
            levelText.text = string.Empty;
            releaseButton?.gameObject.SetActive(false);
            return;
        }
    }

    public void AddLevel(int level)
    {
        if(currentEquipPresetData == null)
        {
            return;
        }

        PresetDatabase presetDatabase = DatabaseCenter.Get<PresetDatabase>();
        presetDatabase.AddEquipLevel(currentSlotData, currentEquipPresetData, level);
        // currentEquipPresetData.SetTargetLevel(currentEquipPresetData.targetLevel + level);
        levelText.text = $"Lv. {currentEquipPresetData.targetLevel}";
    }

    public void ReleaseEquipment()
    {
        currentEquipPresetData.SetPrimaryKey(0);
        currentEquipPresetData.SetTargetLevel(1);
    }
}
