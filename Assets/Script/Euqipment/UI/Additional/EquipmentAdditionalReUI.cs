using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.UI;
using Coffee.UIExtensions;
using System.Numerics;
using System.Linq;
using UniRx;
using Zenject;
public class EquipmentAdditionalReUI : EquipmentReinforceUIElement
{
    [SerializeField] private EquipmentAdditionalRow[] equipmentAdditionalRows;
    [SerializeField] private ItemIconUI costText;
    [SerializeField] private Button rollButton;

    [SerializeField] private Transform groupTransform;

    [SerializeField] private ParticleSystem[] particles;
    [SerializeField] private UIParticle uIParticle;
    [Inject] private PopupAgent popupAgent;
    private EquipmentData equipmentData;

    private bool isOpen = false;

    private Sequence seq;

    public override EquipmentReinforceUI.EquipmentReinforceType GetEquipmentReinforceType()
    {
        return EquipmentReinforceUI.EquipmentReinforceType.AdditionalRestore;
    }

    public void Start()
    {
        equipmentAdditionalRows.Select(row => row.OnClickToggleLockSubject).Merge().Subscribe(_ => {
            CheckOpen();
            
            EventBroadcaster.Broadcast(new PlaySFX(23, UnityEngine.Vector3.zero));
        }).AddTo(this);
    }

    public void OnEnable()
    {
        if(equipmentData != null)
        {
            SetEquipmentData(equipmentData);
        }

        for(int i = 0; i < equipmentAdditionalRows.Length; ++i)
        {
            equipmentAdditionalRows[i].SetIndex(i);
        }
    }
    public void SetEquipmentData(EquipmentData equipmentData)
    {
        if(equipmentData == null)
        {
            return;
        }
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        int grade = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId).grade;

        this.equipmentData = equipmentData;

        CheckOpen();

        if(equipmentData.optionInfos == null)
        {
            for (int i = 0; i < equipmentAdditionalRows.Length; i++)
            {
                equipmentAdditionalRows[i].SetEquipmentOptionInfo(new EquipmentOptionInfo());
            }
            return;
        }

        for (int i = 0; i < equipmentAdditionalRows.Length; i++)
        {
            if (i < equipmentData.optionInfos.Length)
            {
                equipmentAdditionalRows[i].gameObject.SetActive(true);
                equipmentAdditionalRows[i].SetEquipmentOptionInfo(equipmentData.optionInfos[i]);
            }
            else
            {
                equipmentAdditionalRows[i].gameObject.SetActive(false);
            }
        }
    }

    public bool[] GetLockStates()
    {
        bool[] lockStates = new bool[equipmentAdditionalRows.Length];
        for(int i = 0; i < equipmentAdditionalRows.Length; ++i)
        {
            lockStates[i] = equipmentAdditionalRows[i].IsLock;
        }
        return lockStates;
    }

    public int GetLockCount()
    {
        bool[] lockStates = GetLockStates();
        int lockCount = 0;
        for(int i = 0; i < lockStates.Length; ++i)
        {
            if(lockStates[i])
            {
                lockCount++;
            }
        }

        return lockCount;
    }

    public void CheckOpen()
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        int grade = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId).grade;
        EquipmentInfoDatabase.GradeData gradeData = equipmentInfoDatabase.GetGradeData(grade);
        

        EquipAddOptionDB equipAddOptionDB = DatabaseCenter.Get<EquipAddOptionDB>();
        ItemArgs costArgs = equipAddOptionDB.GetCostArgs(GetLockCount());

        isOpen = true;

        costText.SetItem(costArgs);
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger itemValue = itemsDB.GetItem(costArgs.id).value;

        string costString = $"{itemValue}/{costArgs.value}";
        costText.SetText(costString);

        if(rollButton != null)
        {
            if (itemsDB.GetItem(costArgs.id).value < costArgs.value)
            {
                rollButton.interactable = false;
            }
            else
            {
                rollButton.interactable = true;
            }
        }

        int lockCount = GetLockCount();

    
        for(int i = 0; i < equipmentAdditionalRows.Length; ++i)
        {
            equipmentAdditionalRows[i].SetConnectLockCount(lockCount);
        }
    }

    public void OnRestore()
    {
        popupAgent.ShowYesOrNo("잠재능력을 재설정 하시겠습니까?", () =>
        {
            RestoreAdd();
        }, null);
    }

    private void RestoreAdd()
    {
        EquipAddOptionDB equipAddOptionDB = DatabaseCenter.Get<EquipAddOptionDB>();
        ItemArgs costArgs = equipAddOptionDB.GetCostArgs(GetLockCount());
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        if (itemsDB.GetItem(costArgs.id).value < costArgs.value)
        {
            return;
        }

        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        EquipmentInfoDatabase.EquipmentInfoData equipmentInfoData = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);
        
        equipAddOptionDB.Restore(equipmentData, GetLockStates());

        rollButton.interactable = false;
        
        BackEndSaveWaiter.Instance.WaitCall(() =>
        {
            SetEquipmentData(equipmentData);

            EventBroadcaster.Broadcast(new FlowDot.Events.QuestAction(MainQuestInfoDatabase.MainQuestGoalType.AdditionalReEquipment, 1));

            CheckOpen();

            int maxGrade = 0;
            for(int i = 0; i < equipmentData.optionInfos.Length; i++)
            {
                if(equipmentData.optionInfos[i].optionGrade > maxGrade)
                {
                    maxGrade = equipmentData.optionInfos[i].optionGrade;
                }
            }

            StartTween(maxGrade);
            EventBroadcaster.Broadcast(new PlaySFX(24, UnityEngine.Vector3.zero));
        });

        SaveDataManager.Instance.SaveImmediately();
    }

    public void StartTween(int maxGrade)
    {
        if(seq != null && seq.IsActive())
        {
            seq.Kill();
        }
        seq = DOTween.Sequence();
        seq.Append(groupTransform.DOScale(0.9f, 0.2f)).SetEase(Ease.OutBack);
        seq.Append(groupTransform.DOScale(1.0f, 0.04f)).SetEase(Ease.OutBack);
        seq.Play();

        for(int i = 0; i < particles.Length; i++)
        {
            particles[i].startColor = EquipAddOptionInfoDatabase.GetGradeColor(maxGrade);
        }
        uIParticle.Play();
    }
}
