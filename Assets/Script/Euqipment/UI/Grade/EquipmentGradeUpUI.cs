using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using System.Linq;
using UnityEngine.UI;
using System;
using TMPro;
using Zenject;
using DG.Tweening;

public class EquipmentGradeUpUI : EquipmentReinforceUIElement
{
    [SerializeField] private EquipmentIcon targetEquipmentIcon;
    [SerializeField] private EquipmentIcon[] elementalEquipmentIcons;
    public EquipmentIcon[] equipmentIcons
    {
        get{ return elementalEquipmentIcons; }
    }

    private EquipmentData[] elementalEquipmentIndex = new EquipmentData[2];
    [SerializeField] private EquipmentSelectList equipmentSelectList;
    [SerializeField] private Button upgradeButton;

    [SerializeField] private EquipmentGradeOptionTextGroup equipmentGradeOptionTextGroup;
    private EquipmentData targetEquipmentData;
    public EquipmentData TargetEquipmentData
    {
        get { return targetEquipmentData; }
    }

    public Subject<EquipmentData> OnGradeUpSubject = new Subject<EquipmentData>();
    private int targetIcon = -1;
    [SerializeField] private EquipmentGradeUpEffectUI equipmentGradeUpEffectUI;
    [Inject] private PopupAgent popupAgent;

    private bool isGradeUping = false;

    public override EquipmentReinforceUI.EquipmentReinforceType GetEquipmentReinforceType()
    {
        return EquipmentReinforceUI.EquipmentReinforceType.GradeUp;
    }

    public void Start()
    {
        for(int i = 0; i < elementalEquipmentIcons.Length; ++i)
        {
            // elementalEquipmentIcons[i].gameObject.SetActive(true);
            int index = i;
            elementalEquipmentIcons[i].OnClickEquipmentIcon.Subscribe((_) => { OnClickIcon(index); });
        }
        equipmentSelectList.OnClickEquipment.Subscribe((data) => 
        {
            UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
            elementalEquipmentIcons[targetIcon].SetEquipmentData(data);
            // elementalEquipmentIndex[targetIcon] = userEquipmentDB.GetIndex(data);
            RestoreButton();
            equipmentSelectList.gameObject.SetActive(false);
        });
    }

    public void OnEnable()
    {
        equipmentGradeUpEffectUI.ResetUI();
        equipmentSelectList.gameObject.SetActive(false);

        targetEquipmentIcon.transform.DOLocalMoveX(-200, 0.2f).SetEase(Ease.OutBack);
    }

    public void OnDisable()
    {
        targetEquipmentIcon.transform.DOLocalMoveX(0, 0.2f).SetEase(Ease.OutBack);
    }

    public void SetEquipmentData(EquipmentData equipmentData)
    {
        targetEquipmentData = equipmentData;

        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        for(int i = 0; i < elementalEquipmentIcons.Length; ++i)
        {
            elementalEquipmentIcons[i].gameObject.SetActive(targetEquipmentData != null);
        }

        if(equipmentData == null)
        {
            return;
        }

        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        int grade = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId).grade;
        int elementCount = userEquipmentDB.GetEquipGradeUpElementCount(grade);

        EquipmentInfoDatabase.EquipmentInfoData infoData = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);


        for(int i = 0; i < elementalEquipmentIndex.Length; ++i)
        {
            elementalEquipmentIndex[i] = null;
        }

        for(int i = 0; i < elementalEquipmentIcons.Length; ++i)
        {
            if(grade >= UserEquipmentDB.MAX_GRADE)
            {
                elementalEquipmentIcons[i].gameObject.SetActive(false);
                continue;
            }
            if(i < elementCount)
            {
                elementalEquipmentIcons[i].gameObject.SetActive(true);
            }
            else
            {
                elementalEquipmentIcons[i].gameObject.SetActive(false);
            }
        }

        for(int i = 0; i < elementalEquipmentIcons.Length; ++i)
        {
            elementalEquipmentIcons[i].SetEquipmentData(null);
            elementalEquipmentIcons[i].SetGradeBackground(grade);
        }
        
        RestoreButton();
        float stat = equipmentInfoDatabase.GetEquipmentStat(equipmentData);
        equipmentGradeOptionTextGroup.SetEquipmentData(equipmentData);

        equipmentSelectList.gameObject.SetActive(false);
        SetGradeText();
    }

    public void SetGradeText()
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentInfoDatabase.EquipmentInfoData infoData = equipmentInfoDatabase.GetEquipmentInfo(targetEquipmentData.equipmentId);
        
    }

    public void ResetSelectEquipment()
    {
        for(int i = 0; i < elementalEquipmentIndex.Length; ++i)
        {
            elementalEquipmentIndex[i] = null;
        }

        for(int i = 0; i < elementalEquipmentIcons.Length; ++i)
        {
            elementalEquipmentIcons[i].SetEquipmentData(null);
        }
    }

    public EquipmentData[] GetTargetEquipmentData()
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        return userEquipmentDB.EquipmentDatas.Where((data) => 
        { 
            for(int i = 0; i < elementalEquipmentIcons.Length; ++i)
            {
                if(elementalEquipmentIcons[i].TargetEquipmentData == data)
                {
                    return false;
                }
            }
            return data.equipmentId == targetEquipmentData.equipmentId && data != targetEquipmentData;
        }).ToArray();
    }

    public void OnClickIcon(int index)
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        targetIcon = index;

        equipmentSelectList.gameObject.SetActive(true);
        equipmentSelectList.SetData(GetTargetEquipmentData());
    }

    public void RestoreButton()
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentInfoDatabase.EquipmentInfoData infoData = equipmentInfoDatabase.GetEquipmentInfo(targetEquipmentData.equipmentId);
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        
        int grade = infoData.grade;

        int elementCount = userEquipmentDB.GetEquipGradeUpElementCount(grade);
        
        for(int i = 0; i < elementalEquipmentIcons.Length; ++i)
        {
            if(elementCount <= i)
            {
                continue;
            }

            if(elementalEquipmentIcons[i].TargetEquipmentData == null)
            {
                upgradeButton.interactable = false;
                return;
            }
        }
        upgradeButton.interactable = true;
    }

    public void OnClickOptionLevelUp()
    {
        if(isGradeUping)
        {
            return;
        }

        equipmentGradeUpEffectUI.ResetUI();

        isGradeUping = true;
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        bool isSuccess = equipmentInfoDatabase.IsSuccessRadomGradeUp(targetEquipmentData.equipmentId);
        
        equipmentGradeUpEffectUI.DoTryEffect(0.3f);
        if(isSuccess)
        {
            Observable.Timer(TimeSpan.FromSeconds(0.3f)).Subscribe(_ => 
            {
                GradeUp();
                isGradeUping = false;
            });
        }
        else
        {
            for(int i = 0; i < elementalEquipmentIndex.Length; ++i)
            {
                userEquipmentDB.RemoveEquipment(elementalEquipmentIndex[i]);
                elementalEquipmentIndex[i] = null;
            }

            for(int i = 0; i < elementalEquipmentIcons.Length; ++i)
            {
                elementalEquipmentIcons[i].SetEquipmentData(null);
            }
            
            equipmentGradeUpEffectUI.PlayFailEffect();
            isGradeUping = false;
        }
    }

    private void GradeUp()
    {
        List<ItemArgs> itemArgs = new List<ItemArgs>();
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        
        itemArgs.AddRange(userEquipmentDB.ResetLevel(targetEquipmentData));

        // targetEquipmentData.OnGradeUp();
        userEquipmentDB.GradeUp(targetEquipmentData);

        for(int i = 0; i < elementalEquipmentIcons.Length; ++i)
        {
            if(elementalEquipmentIcons[i].TargetEquipmentData != null)
            {
                itemArgs.AddRange(userEquipmentDB.ResetLevel(elementalEquipmentIcons[i].TargetEquipmentData));
                userEquipmentDB.RemoveEquipment(elementalEquipmentIcons[i].TargetEquipmentData);
            }
        }


        for(int i = 0; i < elementalEquipmentIndex.Length; ++i)
        {
            elementalEquipmentIndex[i] = null;
        }

        for(int i = 0; i < elementalEquipmentIcons.Length; ++i)
        {
            elementalEquipmentIcons[i].SetEquipmentData(null);
        }
        SetEquipmentData(targetEquipmentData);

        OnGradeUpSubject.OnNext(targetEquipmentData);
        equipmentGradeOptionTextGroup.SetEquipmentData(targetEquipmentData);

        ResetSelectEquipment();
        equipmentGradeUpEffectUI.PlaySuccessEffect();
        EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.GradeUpEquipment, 1));

        if(itemArgs.Count > 0)
        {
            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(itemArgs);
        }

        // EventBroadcaster.Broadcast(new PlaySFX(101, Vector2.zero));

        userEquipmentDB.CheckEquipmentRedDot();
    }
}
