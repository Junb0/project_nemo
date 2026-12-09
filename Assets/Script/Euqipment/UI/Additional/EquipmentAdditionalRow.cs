using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using OutGameValueType = OutGameValueDatabase.OutGameValueType;
using UniRx;

public class EquipmentAdditionalRow : MonoBehaviour
{
    [SerializeField] private EquipmentOptionInfo equipmentOptionInfo;
    [SerializeField] private TextMeshProUGUI optionNameText;
    // [SerializeField] private Sprite[] backgroundSprites;
    [SerializeField] private Image backImage;
    [SerializeField] private EquipmentAddIcon equipmentAddIcon;

    private int index = 0;
    public int Index
    {
        get{ return index; }
    }

    [SerializeField] private bool isLock = false;
    public bool IsLock
    {
        get{ return isLock;}
    }

    [SerializeField] private Button lockButton;
    [SerializeField] private Sprite activeLockSprite;
    [SerializeField] private Sprite deactiveLockSprite;
    [SerializeField] private GameObject lockImage;


    private int connectLockCount = 0;

    public Subject<Unit> OnClickToggleLockSubject = new Subject<Unit>();

    public void SetConnectLockCount(int count)
    {
        connectLockCount = count;
    }

    public void SetIndex(int index)
    {
        this.index = index;

        isLock = false;
        SetLockImage();

        OnClickToggleLockSubject.OnNext(Unit.Default);
    }

    public void OnClickToggleLock()
    {
        if(!isLock && connectLockCount >= 2)
        {
            return;
        }

        isLock = !isLock;
        SetLockImage();

        OnClickToggleLockSubject.OnNext(Unit.Default);
    }

    public void SetLockImage()
    {
        lockImage.SetActive(isLock);
        lockButton.image.sprite = isLock ? activeLockSprite : deactiveLockSprite;
    }

    public void SetEquipmentOptionInfo(EquipmentOptionInfo equipmentOptionInfo)
    {
        if(equipmentOptionInfo == null)
        {
            optionNameText.text = "없음";
            equipmentAddIcon.gameObject.SetActive(false);
            return;
        }

        EquipAddOptionInfoDatabase equipAddOptionInfoDatabase = DatabaseCenter.Get<EquipAddOptionInfoDatabase>();

        this.equipmentOptionInfo = equipmentOptionInfo;
        OutGameValueInfoDatabase outGameValueInfoDatabase = DatabaseCenter.Get<OutGameValueInfoDatabase>();
        (OutGameValueType optionType, float value) = equipAddOptionInfoDatabase.GetAddOption(equipmentOptionInfo.id, equipmentOptionInfo.optionGrade);
        optionNameText.text = outGameValueInfoDatabase.GetOutGameValueText(optionType, value);

        equipmentAddIcon.gameObject.SetActive(equipmentOptionInfo.id != 0);

        equipmentAddIcon.SetAddOption(optionType, equipmentOptionInfo.optionGrade - 1);
        optionNameText.color = EquipAddOptionInfoDatabase.GetGradeColor(equipmentOptionInfo.optionGrade);
        // if(equipmentOptionInfo.optionGrade - 1 < 0 || equipmentOptionInfo.optionGrade - 1 >= backgroundSprites.Length)
        // {
        //     return;
        // }
        // backImage.sprite = backgroundSprites[equipmentOptionInfo.optionGrade - 1];
    }
}
