using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;
using UnityEngine.UI;
using DG.Tweening;
using Coffee.UIExtensions;
using TMPro;


public class EquipmentReinforceUI : MonoBehaviour
{
    public enum EquipmentReinforceType
    {
        None,
        LevelUp,
        GradeUp,
        AdditionalRestore,
        Smelting,
        Grind
    }

    [SerializeField] private EquipmentList equipmentList;
    public EquipmentList EquipmentList => equipmentList;

    [SerializeField] private EquipmentLevelUpUI equipmentLevelUpUI;
    [SerializeField] private EquipmentGradeUpUI equipmentGradeUpUI;
    [SerializeField] private EquipmentAdditionalReUI equipmentAdditionalReUI;
    [SerializeField] private EquipmentSmeltingUI equipmentSmeltingUI;
    [SerializeField] private EquipmentGrindUI equipmentGrindUI;
    [SerializeField] private EquipmentIcon equipmentIcon;

    [SerializeField] private GameObject selectEquipmentText;

    [Header("Tab")]
    [SerializeField] private GameObject tabsObject;
    [SerializeField] private GameObject selectEquipmentPanel;
    [SerializeField] private Button[] tabButtons;
    
    [SerializeField] private Button additionalSelectButton;
    [SerializeField] private TextMeshProUGUI nowTabText;


    [SerializeField] private RedDot levelUpRedDot;
    [SerializeField] private RedDot gradeUpRedDot;
    private EquipmentReinforceType nowEquipmentReinforceType;
    private Dictionary<EquipmentReinforceType, EquipmentReinforceUIElement> equipmentReinforceElements 
        = new Dictionary<EquipmentReinforceType, EquipmentReinforceUIElement>();

    private CompositeDisposable compositeDisposable = new CompositeDisposable();

    private EquipmentData currentEquipmentData;

    public void Awake()
    {
        equipmentReinforceElements.Add(EquipmentReinforceType.LevelUp, equipmentLevelUpUI);
        equipmentReinforceElements.Add(EquipmentReinforceType.GradeUp, equipmentGradeUpUI);
        equipmentReinforceElements.Add(EquipmentReinforceType.AdditionalRestore, equipmentAdditionalReUI);
        equipmentReinforceElements.Add(EquipmentReinforceType.Smelting, equipmentSmeltingUI);
        equipmentReinforceElements.Add(EquipmentReinforceType.Grind, equipmentGrindUI);
        equipmentList.OnSelectEquipment.Subscribe((equipment) =>{ SetEquipmentReinforceType(EquipmentReinforceType.LevelUp); SetEquipmentData(equipment);}).AddTo(this);
        equipmentIcon.OnClickEquipmentIcon.Subscribe((_) => { SetActiveEquipmentList(true); }).AddTo(this);
    
        SetEquipmentData(null);

        Init();

        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();

        userEquipmentDB.OnRemoveTryEquipment
            .Subscribe((removeTarget) => 
            {
                if(removeTarget == currentEquipmentData)
                {
                    SetEquipmentData(null);
                }
            }).AddTo(this);
    }

    // public void OnSelectLevelUpEquipment()
    // {
    //     equipmentList.gameObject.SetActive(true);
    //     equipmentList.OnSelectEquipment.Take(1).Subscribe((equipmentData) => { 
    //         equipmentReinforceElements[EquipmentReinforceType.LevelUp].gameObject.SetActive(true);
    //         equipmentList.gameObject.SetActive(false);
    //     }).AddTo(this);   
    // }

    public void Init()
    {
        equipmentGradeUpUI.OnGradeUpSubject
            .Subscribe((equipmentData) => { SetEquipmentData(equipmentData); }).AddTo(this);
    }

    public void OnReselect()
    {
        EquipmentReinforceType[] keys = equipmentReinforceElements.Keys.ToArray();

        for(int i = 0; i < keys.Length; i++)
        {
            equipmentReinforceElements[keys[i]].gameObject.SetActive(false);
        }
    }

    public void SetEquipmentData(EquipmentData equipmentData)
    {
        currentEquipmentData = equipmentData;
        selectEquipmentText.SetActive(equipmentData == null);

        equipmentIcon.SetEquipmentData(equipmentData);
        equipmentGradeUpUI.SetEquipmentData(equipmentData);
        equipmentLevelUpUI.SetEquipmentData(equipmentData);
        equipmentAdditionalReUI.SetEquipmentData(equipmentData);
        equipmentSmeltingUI.SetEquipmentData(equipmentData);
        equipmentGrindUI.SetEquipmentData(equipmentData);
        SetActiveEquipmentList(equipmentData == null);

        if(equipmentData != null)
        {
            levelUpRedDot.SetPath(UserEquipmentDB.LevelUpRedDot + equipmentData.equipmentId.ToString());
            gradeUpRedDot.SetPath(UserEquipmentDB.GradeUpRedDot + equipmentData.equipmentId.ToString());
            EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
            int grade = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId).grade;
            additionalSelectButton.interactable = grade >= 5;

            tabButtons[(int)EquipmentReinforceType.GradeUp - 1].gameObject.SetActive(grade < 5);
            tabButtons[(int)EquipmentReinforceType.Smelting - 1].gameObject.SetActive(grade >= 5);
            tabButtons[(int)EquipmentReinforceType.Grind - 1].gameObject.SetActive(grade >= 5);
        }
        else
        {
            additionalSelectButton.interactable = false;
        }

    }

    public void SetEquipmentReinforceType(int index)
    {
        SetEquipmentReinforceType((EquipmentReinforceType)index);
    }

    public void SetEquipmentReinforceType(EquipmentReinforceType equipmentReinforceType)
    {
        nowEquipmentReinforceType = equipmentReinforceType;
        if(equipmentIcon.TargetEquipmentData == null)
        {
            SetActiveEquipmentList(true);
        }
        else
        {
            SetActiveEquipmentList(false);
        }

        EquipmentReinforceType[] keys = equipmentReinforceElements.Keys.ToArray();

        // for(int i = 0; i < keys.Length; i++)
        // {
        //     equipmentReinforceElements[keys[i]].gameObject.SetActive(equipmentReinforceType == keys[i]);
        // }

        // if(equipmentReinforceType == EquipmentReinforceType.LevelUp)
        // {
        //     equipmentReinforceElements[equipmentReinforceType].gameObject.SetActive(false);
        //     OnSelectLevelUpEquipment();
        // }
    }

    public void SetActiveEquipmentList(bool isActiveSelect)
    {
        equipmentList.gameObject.SetActive(isActiveSelect);
        if(isActiveSelect)
        {
            nowTabText.text = "장비 선택";
        }

        tabsObject.SetActive(!isActiveSelect);
        selectEquipmentPanel.SetActive(isActiveSelect);

        if(nowEquipmentReinforceType == EquipmentReinforceType.LevelUp)
        {
            equipmentLevelUpUI.gameObject.SetActive(!isActiveSelect);
            if(!isActiveSelect)
                nowTabText.text = "강화";
        }
        else
        {
            equipmentLevelUpUI.gameObject.SetActive(false);
        }
        if(nowEquipmentReinforceType == EquipmentReinforceType.GradeUp)
        {
            equipmentGradeUpUI.gameObject.SetActive(!isActiveSelect);
            if(!isActiveSelect)
                nowTabText.text = "합성";
        }
        else
        {
            equipmentGradeUpUI.gameObject.SetActive(false);
        }
        if(nowEquipmentReinforceType == EquipmentReinforceType.AdditionalRestore)
        {
            equipmentAdditionalReUI.gameObject.SetActive(!isActiveSelect);
            if(!isActiveSelect)
                nowTabText.text = "잠재능력";
        }
        else
        {
            equipmentAdditionalReUI.gameObject.SetActive(false);
        }

        if(nowEquipmentReinforceType == EquipmentReinforceType.Smelting)
        {
            equipmentSmeltingUI.gameObject.SetActive(!isActiveSelect);
            if(!isActiveSelect)
                nowTabText.text = "제련";
        }
        else
        {
            equipmentSmeltingUI.gameObject.SetActive(false);
        }

        if(nowEquipmentReinforceType == EquipmentReinforceType.Grind)
        {
            equipmentGrindUI.gameObject.SetActive(!isActiveSelect);
            if(!isActiveSelect)
                nowTabText.text = "분해";
        }
        else
        {
            equipmentGrindUI.gameObject.SetActive(false);
        }

        // if(isActiveSelect)
        // {
        //     equipmentSelectButton.image.rectTransform.DOSizeDelta(new Vector2(tabFullRect.sizeDelta.x, tabFullRect.sizeDelta.y), 0.2f).SetEase(Ease.OutBack);
        // }
        // else
        // {
        //     equipmentSelectButton.image.rectTransform.DOSizeDelta(new Vector2(200f, tabFullRect.sizeDelta.y), 0.2f).SetEase(Ease.OutBack);
        // }
    }

    public void OnClickSelect()
    {
        SetEquipmentData(null);
    }
}
