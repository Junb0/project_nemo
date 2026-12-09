using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UniRx;
using System;
using System.Linq;
using UnityEngine.UI;
using Zenject;
using System.Numerics;
using DG.Tweening;

public class NemoAbilityInfoPopup : MonoBehaviour
{
    private int nemoId = 0;

    [SerializeField] private NemoAbilityIcon[] nemoAbilityIcons;

    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;

    [SerializeField] private TextMeshProUGUI leftCostText;
    [SerializeField] private Button applyButton;
    [SerializeField] private Button resetButton;
    [SerializeField] private TextMeshProUGUI resetCostText;

    [Inject] private PopupAgent popupAgent;

    private int curreitnIndex = 0;

    public void Start()
    {
        nemoAbilityIcons.Select(icon => icon.OnClickAbility)
            .Merge()
            .Subscribe(abilityInfo =>
            {
                curreitnIndex = Array.IndexOf(nemoAbilityIcons, nemoAbilityIcons.FirstOrDefault(icon => icon.AbilityInfo.id == abilityInfo.id));
                SelectAbility(abilityInfo);
            })
            .AddTo(this);
    
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.OnChangedItemValue
            .Where(item => item == 12)
            .Subscribe(item =>
            {
                UpdateResetButton();
            }).AddTo(this);
    }

    public void Initialize(int nemoId)
    {
        this.nemoId = nemoId;
        UpdateAbilityIcons();

        nameText.text = "";
        descriptionText.text = "";
    }

    public void UpdateAbilityIcons()
    {
        NemoAbilityDatabase nemoAbilityDatabase = DatabaseCenter.Get<NemoAbilityDatabase>();
        NemoAbilityInfoDatabase nemoAbilityInfoDatabase = DatabaseCenter.Get<NemoAbilityInfoDatabase>();
        NemoAbilityInfoDatabase.NemoAbilityInfo[] nemoAbilityInfos = nemoAbilityInfoDatabase.GetNemoAbilityInfos(nemoId);
        NemoAbilityInfoDatabase.NemoAbilityInfo[] selected = nemoAbilityDatabase.GetNowAbilityInfos(nemoId);

        for (int i = 0; i < nemoAbilityIcons.Length; i++)
        {
            if (i < nemoAbilityInfos.Length)
            {
                nemoAbilityIcons[i].SetAbilityInfo(nemoAbilityInfos[i]);
                nemoAbilityIcons[i].gameObject.SetActive(true);

                nemoAbilityIcons[i].SetActive(selected.Any(info => info.id == nemoAbilityInfos[i].id));
            }
            else
            {
                nemoAbilityIcons[i].gameObject.SetActive(false);
            }
        }

        UpdateResetButton();    
        UpdateApplyButton();
    }

    public void UpdateResetButton()
    {        
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemArgs resetCost = DatabaseCenter.Get<NemoAbilityDatabase>().GetResetCost(nemoId);
        BigInteger currentCount = itemsDB.GetItem(resetCost.id).value;
        NemoAbilityDatabase nemoAbilityDatabase = DatabaseCenter.Get<NemoAbilityDatabase>();

        bool isCostEnough = currentCount >= resetCost.value;
        bool isAbilitySelected = nemoAbilityDatabase.GetCurrentAbilityCount(nemoId) > 0;

        resetButton.interactable = isCostEnough && isAbilitySelected;
        resetCostText.text = string.Format("{0}", resetCost.value);
    }

    public void UpdateApplyButton()
    {
        NemoAbilityDatabase nemoAbilityDatabase = DatabaseCenter.Get<NemoAbilityDatabase>();
        NemoAbilityInfoDatabase.NemoAbilityInfo[] selected = nemoAbilityDatabase.GetNowAbilityInfos(nemoId);
        leftCostText.text = string.Format("{0}", nemoAbilityDatabase.GetMaxAbilityPoint(nemoId) - nemoAbilityDatabase.GetCurrentAbilityCount(nemoId));
        applyButton.interactable = nemoAbilityDatabase.GetMaxAbilityPoint(nemoId) > nemoAbilityDatabase.GetCurrentAbilityCount(nemoId);
        
        if(selected.Contains(nemoAbilityIcons[curreitnIndex].AbilityInfo))
        {
            applyButton.interactable = false;
        }

        int leftPoint = nemoAbilityDatabase.GetMaxAbilityPoint(nemoId) - nemoAbilityDatabase.GetCurrentAbilityCount(nemoId);
        if(leftPoint <= 0)
        {
            leftCostText.text = "0";
        }
        else
        {
            leftCostText.text = string.Format("{0}->{1}", leftPoint, leftPoint - 1);
        }
    }

    public void SelectAbility(NemoAbilityInfoDatabase.NemoAbilityInfo abilityInfo)
    {
        nameText.text = abilityInfo.name;
        descriptionText.text = abilityInfo.ToAbilityString();
        UpdateApplyButton();

        for(int i = 0; i < nemoAbilityIcons.Length; ++i)
        {
            if(nemoAbilityIcons[i].AbilityInfo.id == abilityInfo.id)
            {
                nemoAbilityIcons[i].transform.DOKill();
                nemoAbilityIcons[i].transform.DOScale(1.2f, 0.2f).SetEase(Ease.OutBack);
            }
            else
            {
                nemoAbilityIcons[i].transform.DOKill();
                nemoAbilityIcons[i].transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack);
            }
        }
    }

    public void OnClickApply()
    {
        popupAgent.ShowYesOrNo(nemoAbilityIcons[curreitnIndex].AbilityInfo.name + " 특성을 적용하시겠습니까?", 
            () => 
            {
                NemoAbilityDatabase nemoAbilityDatabase = DatabaseCenter.Get<NemoAbilityDatabase>();
                nemoAbilityDatabase.AddAbility(nemoId, nemoAbilityIcons[curreitnIndex].AbilityInfo.id);
                UpdateAbilityIcons();
                EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(22, UnityEngine.Vector3.zero));
            }, 
            () => { });

    }

    public void OnClickReset()
    {
        popupAgent.ShowYesOrNo(resetCostText.text + "다이아를 소모하여 특성을 초기화 하시겠습니까?", 
            () => 
            {
                NemoAbilityDatabase nemoAbilityDatabase = DatabaseCenter.Get<NemoAbilityDatabase>();
                nemoAbilityDatabase.ResetAbility(nemoId);
                UpdateAbilityIcons();
            }, 
            () => { });

    }
}
