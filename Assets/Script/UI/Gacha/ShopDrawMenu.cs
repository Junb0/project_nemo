using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Coffee.UIExtensions;
using UniRx;
using DG.Tweening;

public class ShopDrawMenu : MonoBehaviour
{
    public class CapsuleData
    {
        public enum CapculeType
        {
            Nemo,
            Equipment
        }

        public bool isPiece;
        public int id;
        public int count;
        public CapculeType capculeType;

        public CapsuleData(bool isPiece, int id, int count, CapculeType capculeType)
        {
            this.isPiece = isPiece;
            this.id = id;
            this.count = count;
            this.capculeType = capculeType;
        }

        public int GetGrade()
        {
            if(capculeType == CapculeType.Equipment)
            {
                EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
                return equipmentInfoDatabase.GetEquipmentInfo(id).grade + 1;
            }
            NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
            return nemoInfoDatabase.GetNemoInfo(id).grade;
        }
    }

    private Animation drawAnimation;

    private Coroutine drawSequenceCoroutine = null;

    [SerializeField]
    private GameObject[] objectInnerCapsules;

    [SerializeField]
    private GameObject[] objectDrawnCapsules;

    [SerializeField]
    private GameObject resultPanel;

    [SerializeField]
    private GameObject objetClickText;

    private int[] unitIDs;
    [SerializeField] private PopupAgent popupAgent;

    [SerializeField] private UIParticle drawEffect;
    [SerializeField] private ParticleSystem drawParticleSystem;
    
    private CapsuleData[] capsuleData;

    private void Awake()
    {
        drawAnimation = GetComponent<Animation>();
    }

    public void Initialize(int[] unitIDs, CapsuleData[] capsuleDatas)
    {
        this.capsuleData = capsuleDatas;
        this.unitIDs = unitIDs;
        objetClickText.SetActive(true);
        resultPanel.GetComponent<ShopDrawResultPanel>().Initialize(unitIDs, capsuleDatas);

        for (int i = 0; i < System.Math.Min(objectDrawnCapsules.Length, unitIDs.Length); i++)
        {
            objectDrawnCapsules[i].GetComponentInChildren<ShopDrawCapsuleHalo>().SetID(unitIDs[i]);
        }

        for (int i = 0; i < objectInnerCapsules.Length; i++)
        {
            ShopDrawCapsuleGraphic capsuleGraphic = objectInnerCapsules[i].GetComponent<ShopDrawCapsuleGraphic>();
            if(capsuleDatas[0].capculeType == CapsuleData.CapculeType.Equipment)
            {
                capsuleGraphic.SetEquipmentCapsule();
            }
            else
            {
                capsuleGraphic.SetNemoCapsule();
            }
        }

        for(int i = 0; i < objectDrawnCapsules.Length; i++)
        {
            ShopDrawCapsuleGraphic capsuleGraphic = objectDrawnCapsules[i].GetComponentInChildren<ShopDrawCapsuleGraphic>();
            if(capsuleDatas[0].capculeType == CapsuleData.CapculeType.Equipment)
            {
                capsuleGraphic.SetEquipmentCapsule();
            }
            else
            {
                capsuleGraphic.SetNemoCapsule();
            }
        }
    }

    private void OnEnable()
    {
        drawAnimation.Rewind();
        drawAnimation.Play();
        drawAnimation.Sample();
        drawAnimation.Stop();
        drawParticleSystem.Stop();
        drawEffect.Stop();

        for (int i = 0; i < objectInnerCapsules.Length; i++)
        {
            Transform capsuleTransform = objectInnerCapsules[i].GetComponent<Transform>();
            capsuleTransform.localPosition = Random.insideUnitCircle;
            capsuleTransform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        }
        for (int i = 0; i < objectDrawnCapsules.Length; i++)
        {
            objectDrawnCapsules[i].SetActive(false);
        }
    }

    public void StartDrawSequence()
    {
        if (drawSequenceCoroutine != null)
            return;

        objetClickText.SetActive(false);
        drawSequenceCoroutine = StartCoroutine(DrawSequence());


        int maxGrade = 0;

        for (int i = 0; i < capsuleData.Length; i++)
        {
            int grade = capsuleData[i].GetGrade();
            if (grade > maxGrade)
                maxGrade = grade;
        }
        drawEffect.Play();
        drawParticleSystem.startColor = GradeColor.GetColorByGrade(maxGrade - 2);
        Color nextColor = GradeColor.GetColorByGrade(maxGrade - 1);
        DG.Tweening.DOTween.To(() => drawParticleSystem.startColor, x => drawParticleSystem.startColor = x, nextColor, 0.4f);
    }

    private IEnumerator DrawSequence()
    {
        drawAnimation.Play();
        EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(10, Vector3.zero));

        yield return new WaitForSeconds(1f);

        for (int i = 0; i < this.unitIDs.Length; i++)
        {
            objectDrawnCapsules[i].SetActive(true);
            EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(15, Vector3.zero));
            yield return new WaitForSeconds(0.1f);
        }

        yield return new WaitForSeconds(1f);

        resultPanel.SetActive(true);
        drawSequenceCoroutine = null;
    }

    public void ConfirmResult()
    {
        resultPanel.SetActive(false);
        EventBroadcaster.Broadcast<FlowDot.Events.OnGachaSceneEnd>(new FlowDot.Events.OnGachaSceneEnd(unitIDs));
        popupAgent.ClosePopup();
    }
}
