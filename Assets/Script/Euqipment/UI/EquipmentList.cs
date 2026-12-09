using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;

public class EquipmentList : MonoBehaviour
{
    [SerializeField] private EquipmentIcon[] equipmentIcons;
    [SerializeField] private Transform content;
    [SerializeField] private EquipmentIcon equipmentIconPrefab;
    private List<EquipmentIcon> equipmentIconList = new List<EquipmentIcon>();
    public List<EquipmentIcon> EquipmentIconList => equipmentIconList;
    [SerializeField] private PopupAgent popupAgent;

    [SerializeField] private RedDot levelUpRedDotPrefab;
    [SerializeField] private RedDot gradeUpRedDotPrefab;

    private List<RedDot> redDots = new List<RedDot>();

    private EquipmentReinforceUI equipmentReinforceUI;
    private CompositeDisposable restoreSubjects = new CompositeDisposable();

    public Subject<EquipmentData> OnSelectEquipment = new Subject<EquipmentData>();

    private CompositeDisposable iconClickSubjects = new CompositeDisposable();

    public void OnEnable()
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        ReSpawnIcon();

        restoreSubjects.Clear();
        restoreSubjects.Add(userEquipmentDB.OnAddEquipment.Subscribe((equipmentData) => { ReSpawnIcon(); }).AddTo(this));
        restoreSubjects.Add(userEquipmentDB.OnRemoveEquipment.Subscribe((equipmentData) => { ReSpawnIcon(); }).AddTo(this));
    }

    public void AddRestoreSubject()
    {
        restoreSubjects.Clear();
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>(); 
        restoreSubjects.Add(userEquipmentDB.OnAddEquipment.Subscribe((equipmentData) => { ReSpawnIcon(); }).AddTo(this));
        restoreSubjects.Add(userEquipmentDB.OnRemoveEquipment.Subscribe((equipmentData) => { ReSpawnIcon(); }).AddTo(this));
    }

    public void ClearRestoreSubject()
    {
        restoreSubjects.Clear();
    }

    public void ReSpawnIcon()
    {        
        iconClickSubjects.Clear();

        // for(int i = 0; i < equipmentIconList.Count; i++)
        // {
        //     ObjectPool.Recycle(equipmentIconList[i]);
        // }
        // equipmentIconList.Clear();

        for(int i = 0; i < redDots.Count; i++)
        {
            ObjectPool.Recycle(redDots[i]);
        }
        redDots.Clear();

        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();

        EquipmentData[] equipmentDatas = userEquipmentDB.EquipmentDatas.ToArray();
        equipmentDatas = equipmentDatas.Where(equipmentData => equipmentData != null).ToArray();
        equipmentDatas = equipmentDatas.OrderByDescending(equipmentData => equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId).grade)
            .ThenByDescending(equipmentData => equipmentData.level).ToArray();

        for(int i = 0; i < equipmentIconList.Count; ++i)
        {
            if(i >= equipmentDatas.Length)
            {
                break;
            }

            equipmentIconList[i].gameObject.SetActive(true);
            equipmentIconList[i].SetEquipmentData(equipmentDatas[i]);

            if(equipmentIconList[i] is EquipmentIconWithNemo equipmentIconWithNemo)
            {
                equipmentIconWithNemo.SetNemo(equipmentDatas[i].equipmentingNemo);
            }
            RegistRedDot(equipmentIconList[i]);
        }


        for(int i = equipmentIconList.Count; i < equipmentDatas.Length; i++)
        {
            EquipmentIcon equipmentIcon;
            equipmentIcon = ObjectPool.Spawn(equipmentIconPrefab, content);
            equipmentIconList.Add(equipmentIcon);
            equipmentIcon.transform.localScale = Vector3.one;

            equipmentIcon.gameObject.SetActive(true);
            equipmentIcon.SetEquipmentData(equipmentDatas[i]);

            if(equipmentIcon is EquipmentIconWithNemo equipmentIconWithNemo)
            {
                equipmentIconWithNemo.SetNemo(equipmentDatas[i].equipmentingNemo);
            }

            // iconClickSubjects.Add(equipmentIcon.OnClickEquipmentIcon.Subscribe((equipmentData) => { OnClickEquipmentIcon(equipmentData); }).AddTo(this));
            RegistRedDot(equipmentIcon);
        }

        for(int i = equipmentDatas.Length; i < equipmentIconList.Count; i++)
        {
            ObjectPool.Recycle(equipmentIconList[i]);
            equipmentIconList.RemoveAt(i);
            i--;
        }

        for(int i = 0; i <equipmentIconList.Count; ++i)
        {
            iconClickSubjects.Add(equipmentIconList[i].OnClickEquipmentIcon.Subscribe((equipmentData) => { OnClickEquipmentIcon(equipmentData); }).AddTo(this));
        }
    }

    public void RegistRedDot(EquipmentIcon equipmentIcon)
    {
        RedDot newLevelUpRedDot = ObjectPool.Spawn(levelUpRedDotPrefab, equipmentIcon.transform);
        newLevelUpRedDot.SetPath(UserEquipmentDB.LevelUpRedDot + equipmentIcon.TargetEquipmentData.GetHashCode());
        ((RectTransform)newLevelUpRedDot.transform).anchoredPosition = new Vector2(-15, -40);
        newLevelUpRedDot.transform.localScale = Vector2.one;

        redDots.Add(newLevelUpRedDot);
        RedDot newGradeUpRedDot = ObjectPool.Spawn(gradeUpRedDotPrefab, equipmentIcon.transform);
        newGradeUpRedDot.SetPath(UserEquipmentDB.GradeUpRedDot + equipmentIcon.TargetEquipmentData.GetHashCode());
        ((RectTransform)newGradeUpRedDot.transform).anchoredPosition = new Vector2(20, -20);
        newGradeUpRedDot.transform.localScale = Vector2.one;
        redDots.Add(newGradeUpRedDot);
    }

    public void OnDisable()
    {
        restoreSubjects.Clear();
    }

    public void Restore()
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        for(int i = 0; i < equipmentIcons.Length; i++)
        {
            if(userEquipmentDB.EquipmentDatas[i] == null)
            {
                equipmentIcons[i].gameObject.SetActive(false);
                continue;
            }
            equipmentIcons[i].gameObject.SetActive(true);
            equipmentIcons[i].SetEquipmentData(userEquipmentDB.EquipmentDatas[i]);
        }
    }

    public void OnClickEquipmentIcon(EquipmentData equipmentData)
    {
        // GameObject popup = popupAgent.PushPopup("Popup/EquipmentReinforce");
        // equipmentReinforceUI = popup.GetComponent<EquipmentReinforceUI>();
        // equipmentReinforceUI.SetEquipmentData(equipmentData);
        OnSelectEquipment.OnNext(equipmentData);
    }
}
