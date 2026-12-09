using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using DG.Tweening;
using Coffee.UIExtensions;
using System.Collections.Generic;

public class EquipmentSmeltingUI : EquipmentReinforceUIElement
{
    [SerializeField] private EquipmentLevelStatUI beforeStatUI;
    [SerializeField] private EquipmentLevelStatUI afterStatUI;

    [SerializeField] private Button smeltButton;
    [SerializeField] private ItemIconUI costItemIconUI;
    [SerializeField] private TextMeshProUGUI costText;

    [SerializeField] private UIParticle beforeParticle;
    [SerializeField] private UIParticle afterParticle;

    [SerializeField] private GameObject[] normalLevelObjects;
    [SerializeField] private GameObject[] maxLevelObjects;

    [SerializeField] private Button resetSmeltingButton;
    [SerializeField] private ItemIconUI resetCostItemIconUI;
    [SerializeField] private TextMeshProUGUI resetSmeltingCostText;

    [Inject] private PopupAgent popupAgent;

    private EquipmentData currentEquipmentData;

    public void Start()
    {
        resetSmeltingButton.onClick.AddListener(()=>
        {
            EquipmentSmeltingInfoDatabse smeltingInfoDB = DatabaseCenter.Get<EquipmentSmeltingInfoDatabse>();
            ItemArgs rewardCount = smeltingInfoDB.GetSmeltingResetRewards(currentEquipmentData);

            popupAgent.ShowYesOrNo($"제련을 초기화 하시겠습니까?\n" + rewardCount.value + "제련석이 반환됩니다.", ()=>
            {
                EquipmentSmeltingInfoDatabse smeltingInfoDB = DatabaseCenter.Get<EquipmentSmeltingInfoDatabse>();
                ItemArgs rewards = smeltingInfoDB.SmeltingReset(currentEquipmentData);

                ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                itemRewardPopup.SetReward(new List<ItemArgs>() { rewards });
                RefreshUI();
            }, null);
        });

        EquipmentSmeltingInfoDatabse smeltingInfoDB = DatabaseCenter.Get<EquipmentSmeltingInfoDatabse>();
        ItemArgs resetcostItem = smeltingInfoDB.GetSmeltingResetCost();
        resetSmeltingCostText.text = $"{resetcostItem.value}";
        resetCostItemIconUI.SetItem(resetcostItem);
    }

    public void OnEnable()
    {
        AppearTween();
    }

    public void SetEquipmentData(EquipmentData equipmentData)
    {
        currentEquipmentData = equipmentData;

        RefreshUI();
    }
    public override EquipmentReinforceUI.EquipmentReinforceType GetEquipmentReinforceType()
    {
        return EquipmentReinforceUI.EquipmentReinforceType.Smelting;
    }


    public void RefreshUI()
    {
        if(currentEquipmentData == null)
        {
            costText.text = $"0/0";
            smeltButton.interactable = false;
            return;
        }
        EquipmentSmeltingInfoDatabse smeltingInfoDB = DatabaseCenter.Get<EquipmentSmeltingInfoDatabse>();
        EquipmentInfoDatabase equipmentInfoDB = DatabaseCenter.Get<EquipmentInfoDatabase>();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemArgs costItem = smeltingInfoDB.GetSmeltingCost(currentEquipmentData.smeltingLevel);

        if(costItem == null)
        {
            costText.text = $"0/0";
            smeltButton.interactable = false;
            return;
        }

        BigInteger nowCurrency = itemsDB.GetItem(costItem.id).value;

        EquipmentInfoDatabase.EquipmentInfoData equipmentInfo = equipmentInfoDB.GetEquipmentInfo(currentEquipmentData.equipmentId);

        costItemIconUI.SetItem(costItem);

        costText.text = $"{nowCurrency}/{costItem.value}";
        costText.color = nowCurrency >= costItem.value ? Color.white : Color.red;

        smeltButton.interactable = smeltingInfoDB.IsCanSmelting(currentEquipmentData);

        beforeStatUI.SetStat(currentEquipmentData.equipmentId, currentEquipmentData.level, equipmentInfo.grade, currentEquipmentData.smeltingLevel);
        afterStatUI.SetStat(currentEquipmentData.equipmentId, currentEquipmentData.level, equipmentInfo.grade, currentEquipmentData.smeltingLevel + 1);

        bool isMaxLevel = smeltingInfoDB.IsMaxSmeltingLevel(currentEquipmentData.smeltingLevel);
        for(int i = 0; i < normalLevelObjects.Length; i++)
        {
            normalLevelObjects[i].SetActive(!isMaxLevel);
        }
        for(int i = 0; i < maxLevelObjects.Length; i++)
        {
            maxLevelObjects[i].SetActive(isMaxLevel);
        }

        resetSmeltingButton.gameObject.SetActive(currentEquipmentData.smeltingLevel > 0);
        resetSmeltingButton.interactable = smeltingInfoDB.IsCanSmeltingReset(currentEquipmentData);
    }

    public void AppearTween()
    {
        beforeStatUI.transform.localScale = new UnityEngine.Vector3(1, 0, 1);
        afterStatUI.transform.localScale = new UnityEngine.Vector3(1, 0, 1);
        beforeStatUI.transform.DOScaleY(1, 0.1f).SetEase(Ease.OutCirc);
        afterStatUI.transform.DOScaleY(1, 0.1f).SetEase(Ease.OutCirc).SetDelay(0.05f);
    }

    public void UpgradeTween()
    {
        beforeStatUI.transform.DOScale(UnityEngine.Vector3.one * 0.8f, 0.3f).OnComplete(()=>
        {
            beforeStatUI.transform.DOScale(UnityEngine.Vector3.one, 0.1f);
            beforeParticle.Play();
        });

        afterStatUI.transform.DOScale(UnityEngine.Vector3.one * 0.8f, 0.3f).OnComplete(()=>
        {
            afterStatUI.transform.DOScale(UnityEngine.Vector3.one, 0.1f);
            afterParticle.Play();
        });
    }

    public void OnLevelUp()
    {
        popupAgent.ShowYesOrNo("제련을 진행하시겠습니까?", ()=>
        {
            EquipmentSmeltingInfoDatabse smeltingInfoDB = DatabaseCenter.Get<EquipmentSmeltingInfoDatabse>();
            smeltingInfoDB.SmeltingLevelUpEquip(currentEquipmentData);
            RefreshUI(); 

            UpgradeTween();
        }, null);

    }
}
