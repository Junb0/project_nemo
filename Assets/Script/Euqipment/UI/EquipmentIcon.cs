using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UniRx;

public class EquipmentIcon : MonoBehaviour
{
    [SerializeField] protected Image icon;
    [SerializeField] protected Image backgroundImage;
    [SerializeField] protected TextMeshProUGUI levelText;
    [SerializeField] protected TextMeshProUGUI smeltingLevelText;

    [SerializeField] private PopupAgent popupAgent;
    [SerializeField] private GameObject infoButtonObject;
    [SerializeField] private bool isActiveInfo = true;

    [SerializeField] private EquipmentAddIcon[] equipmentAddIcons;
    protected CompositeDisposable disposables = new CompositeDisposable();

    protected EquipmentData equipmentData;
    public EquipmentData TargetEquipmentData { get { return equipmentData; } }

    public Subject<EquipmentData> OnClickEquipmentIcon = new Subject<EquipmentData>();
    
    public void SetItemIcon(int id)
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentInfoDatabase.EquipmentInfoData infoData = equipmentInfoDatabase.GetEquipmentInfo(id);
        
        icon.sprite = AddressableLoader.GetSprite(infoData.image);

        int grade = infoData.grade;
        backgroundImage.sprite = AddressableLoader.GetSprite($"Equipment/Grade_{grade}");
    }

    public virtual void SetEquipmentData(EquipmentData equipmentData)
    {
        this.equipmentData = equipmentData;

        icon.gameObject.SetActive(equipmentData != null);
        infoButtonObject.SetActive(equipmentData != null && isActiveInfo);

        if(levelText != null)
        {
            levelText.gameObject.SetActive(equipmentData != null);
        }
        if(smeltingLevelText != null)
        {
            smeltingLevelText.gameObject.SetActive(equipmentData != null);
        }
        SetEquipmentAddIcons();
        if(equipmentData == null)
        {
            backgroundImage.sprite = AddressableLoader.GetSprite($"Equipment/Grade_{0}");

            for(int i = 0; i < equipmentAddIcons.Length; i++)
            {
                equipmentAddIcons[i].gameObject.SetActive(false);
            }
            return;
        }
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentInfoDatabase.EquipmentInfoData infoData = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);


        SetItemIcon(equipmentData.equipmentId);
        SetLevelText(equipmentData.level, equipmentData.smeltingLevel);
        disposables.Clear();
        disposables.Add(equipmentData.OnChangeLevel.Subscribe(level => SetLevelText(level, equipmentData.smeltingLevel)).AddTo(this));
        disposables.Add(equipmentData.OnChangeSmelting.Subscribe(level => SetLevelText(equipmentData.level, equipmentData.smeltingLevel)).AddTo(this));
        disposables.Add(equipmentData.OnChangeGrade.Subscribe(SetItemIcon).AddTo(this));
        disposables.Add(equipmentData.OnChangeOption.Subscribe((_) => { SetEquipmentAddIcons(); }).AddTo(this));

    }

    public void SetEquipmentAddIcons()
    {
        if(equipmentData == null)
        {
            for(int i = 0; i < equipmentAddIcons.Length; i++)
            {
                equipmentAddIcons[i].gameObject.SetActive(false);
            }
            return;
        }
        for(int i = 0; i < equipmentAddIcons.Length; i++)
        {
            if(equipmentData.optionInfos == null)
            {
                equipmentAddIcons[i].gameObject.SetActive(false);
                continue;
            }

            if(i < equipmentData.optionInfos.Length)
            {

                if(equipmentData.optionInfos[i].id != 0)
                {
                    equipmentAddIcons[i].SetAddOption(equipmentData.optionInfos[i]);
                    equipmentAddIcons[i].gameObject.SetActive(true);
                }
                else
                {
                    equipmentAddIcons[i].gameObject.SetActive(false);
                }
            }
            else
            {
                equipmentAddIcons[i].gameObject.SetActive(false);
            }
        }
    }
    
    public void SetInfoButtonActive(bool isActive)
    {
        infoButtonObject.SetActive(isActive);
    }

    public void SetLevelText(int level, int smeltingLevel = 0)
    {
        if (levelText != null)
        {
            levelText.text = "Lv." + level.ToString();
        }

        if (smeltingLevelText != null)
        {
            if (smeltingLevel > 0)
            {
                smeltingLevelText.gameObject.SetActive(true);
                smeltingLevelText.text = "+" + smeltingLevel.ToString();
            }
            else
            {
                smeltingLevelText.gameObject.SetActive(false);
            }
        }
    }

    public void SetGradeBackground(int grade)
    {
        backgroundImage.sprite = AddressableLoader.GetSprite($"Equipment/Grade_{grade}");
    }

    public void OnClick()
    {
        OnClickEquipmentIcon.OnNext(equipmentData);
    }

    public void OnClickEquipInfo()
    {
        EquipmentInfoPopup popup = popupAgent.PushPopup("Popup/EquipmentInfo")
            .GetComponent<EquipmentInfoPopup>();

        popup.SetEquipment(equipmentData);
    }

    public void SetActiveEquipmentInfo(bool isActive)
    {
        isActiveInfo = isActive;
        infoButtonObject.SetActive(isActive && equipmentData != null);
    }
}
