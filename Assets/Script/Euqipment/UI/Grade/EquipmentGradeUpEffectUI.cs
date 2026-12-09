using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class EquipmentGradeUpEffectUI : MonoBehaviour
{
    [SerializeField] private EquipmentGradeUpUI equipmentGradeUpUI;
    [SerializeField] private GameObject progressingEffect;
    [SerializeField] private GameObject successEffect;
    [SerializeField] private GameObject failEffect;

    [SerializeField] private EquipmentIcon mainEquipment;
    [SerializeField] private EquipmentReinforceParticle reinforceParticle;
    private Vector3[] originElementPos;

    public void Start()
    {
        originElementPos = new Vector3[equipmentGradeUpUI.equipmentIcons.Length];
        for(int i = 0; i < equipmentGradeUpUI.equipmentIcons.Length; ++i)
        {
            originElementPos[i] = equipmentGradeUpUI.equipmentIcons[i].transform.position;
        }
    }

    public void ResetUI()
    {
        progressingEffect.SetActive(false);
        successEffect.SetActive(false);
        failEffect.SetActive(false);

        if(originElementPos == null)
        {
            return;
        }

        for(int i = 0; i < equipmentGradeUpUI.equipmentIcons.Length; ++i)
        {
            if(originElementPos[i] == null)
            {
                break;
            }

            equipmentGradeUpUI.equipmentIcons[i].transform.position = originElementPos[i];
            equipmentGradeUpUI.equipmentIcons[i].transform.localScale = Vector3.one;
        }
    }

    public void DoTryEffect(float time)
    {
        progressingEffect.SetActive(true);
        
        Sequence sequence = DOTween.Sequence();
        for(int i = 0; i < equipmentGradeUpUI.equipmentIcons.Length; ++i)
        {
            sequence.Join(equipmentGradeUpUI.equipmentIcons[i].transform.DOMove(mainEquipment.transform.position, time).SetEase(Ease.InQuad));
            sequence.Join(equipmentGradeUpUI.equipmentIcons[i].transform.DOScale(Vector3.zero, time).SetEase(Ease.OutBack));
            sequence.AppendInterval(0.04f);
        }

        sequence.AppendInterval(0.2f);

        sequence.AppendCallback(() =>
        {
            for(int i = 0; i < equipmentGradeUpUI.equipmentIcons.Length; ++i)
            {
                equipmentGradeUpUI.equipmentIcons[i].transform.position = originElementPos[i];
                equipmentGradeUpUI.equipmentIcons[i].transform.DOScale(Vector3.one, 0.3f);
            }
            
            EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
            EquipmentInfoDatabase.EquipmentInfoData infoData = equipmentInfoDatabase.GetEquipmentInfo(equipmentGradeUpUI.TargetEquipmentData.equipmentId);

            reinforceParticle.Play(infoData.grade);
            EventBroadcaster.Broadcast(new PlaySFX(101, UnityEngine.Vector2.zero));
        });

        sequence.Play();
        EventBroadcaster.Broadcast(new PlaySFX(21, UnityEngine.Vector2.zero));
    }

    public void PlaySuccessEffect()
    {
        successEffect.SetActive(true);
    }

    public void PlayFailEffect()
    {
        failEffect.SetActive(true);
    }
}
