using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using TMPro;
using System.Numerics;
using Zenject;
using UnityEngine.UI;
using Coffee.UIExtensions;

public class EquipmentLevelUpUI : EquipmentReinforceUIElement
{
    private EquipmentData equipmentData;
    private EquipmentLevelController equipmentLevelController;
    [SerializeField] private Button levelUpButton;
    public Button LevelUpButton
    {
        get { return levelUpButton; }
    }
    [SerializeField] private Button levelUp10Button;
    [SerializeField] private EquipmentLevelStatUI beforeStat;
    [SerializeField] private EquipmentLevelStatUI afterStat;

    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI materialText;
    [SerializeField] private TextMeshProUGUI maxLevelText;

    [SerializeField] private GameObject goldObject;
    [SerializeField] private GameObject materialObject;

    [SerializeField] private EquipmentAdditionalReUI equipmentAdditionalReUI;

    [Inject] private PopupAgent popupAgent;

    [SerializeField] private EquipmentReinforceParticle reinforceParticle;


    private bool isInit = false;

    private int targetItem = 30;

    private EquipmentInfoDatabase.EquipmentInfoData equipmentInfoData;

    private CompositeDisposable disposables = new CompositeDisposable();

    public override EquipmentReinforceUI.EquipmentReinforceType GetEquipmentReinforceType()
    {
        return EquipmentReinforceUI.EquipmentReinforceType.LevelUp;
    }

    public void Init()
    {
        if(isInit)
        {
            return;
        }
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
       
        equipmentLevelController = new EquipmentLevelController();
        isInit = true; 
        // EquipmentInfoDatabase.UpgradeCostData requireCount = equipmentInfoDatabase.GetUpgradeCost(equipmentData.level, equipmentInfoData.grade);
        // SetCostText(requireCount);

        SetStat();
    }

    public void SetCostText()
    {
        EquipmentInfoDatabase.UpgradeCostData upgradeCostData = this.equipmentLevelController.GetCost(1);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger goldCount = itemsDB.GetItem(11).value;
        BigInteger materialCount = itemsDB.GetItem(30).value;
        goldText.text = goldCount.ToString() + "/" + upgradeCostData.gold;
        materialText.text = materialCount.ToString() + "/" + upgradeCostData.material;

        materialText.gameObject.SetActive(upgradeCostData.material > 0);
        Color reqColor = Color.white;
        Color lowColor = Color.red;

        goldText.color = goldCount >= upgradeCostData.gold ? reqColor : lowColor;
        materialText.color = materialCount >= upgradeCostData.material ? reqColor : lowColor;   

        maxLevelText.text = equipmentData.level + "Lv / " + equipmentInfoData.maxLevel.ToString() + "Lv";

        goldObject.SetActive(upgradeCostData.gold > 0);
        materialObject.SetActive(upgradeCostData.material > 0);

        levelUpButton.interactable = equipmentLevelController.IsCanLevelUp(upgradeCostData);
        levelUp10Button.gameObject.SetActive(equipmentLevelController.IsCanLevelUp(10));
    }

    public void OnLevelUp()
    {
        equipmentLevelController.LevelUp(1);
        SetStat();
        EventBroadcaster.Broadcast(new PlaySFX(21, UnityEngine.Vector2.zero));
        reinforceParticle.Play(equipmentInfoData.grade);
        SetCostText();
    }

    public void OnClickLevelUp10()
    {
        equipmentLevelController.LevelUp(10);
        SetStat();
        EventBroadcaster.Broadcast(new PlaySFX(21, UnityEngine.Vector2.zero));
        reinforceParticle.Play(equipmentInfoData.grade);
        SetCostText();
    }

    public void SetEquipmentData(EquipmentData equipmentData)
    {
        disposables.Clear();
        this.equipmentData = equipmentData;
        if(equipmentData == null)
        {
            return;
        }
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        equipmentInfoData = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);
        Init();
        equipmentLevelController.SetEuqipmentData(equipmentData);
        // levelText.text = "Lv." + equipmentData.level.ToString();
        SetStat();
        SetCostText();

        disposables.Add(equipmentData.OnChangeLevel.Subscribe((level) => 
        {
            SetStat();
            SetCostText();
        }).AddTo(this));
        disposables.Add(equipmentData.OnChangeSmelting.Subscribe((level) => 
        {
            SetStat();
            SetCostText();
        }).AddTo(this));
    }
    public void SetStat()
    {
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        int grade = equipmentInfoData.grade;
        
        beforeStat.SetStat(equipmentData.equipmentId, equipmentData.level, grade, equipmentData.smeltingLevel);
        afterStat.SetStat(equipmentData.equipmentId, equipmentData.level + 1, grade, equipmentData.smeltingLevel);
    }

    public void OnResetLevel()
    {
        GameObject popup = popupAgent.PushPopup("Popup/EquipmentLevelResetQuestion", true);
        EquipmentLevelResetQuestionPopup questionPopup = popup.GetComponent<EquipmentLevelResetQuestionPopup>();
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        List<ItemArgs> item = userEquipmentDB.GetLevelResetReward(equipmentData);
        questionPopup.SetRewards(item);
    
        questionPopup.Init(
            () => { 
                userEquipmentDB.ResetLevel(equipmentData);
                Observable.NextFrame().Take(1).Subscribe(_ =>
                {
                    ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                    itemRewardPopup.SetReward(item);
                });
                SetEquipmentData(equipmentData);
                },
            () => { },
            "레벨 초기화 시 재료들은 모두 반환됩니다.\n정말 초기화 하시겠습니까?"
        );
    }

    public void SaveCall()
    {

    }

    public void Save()
    {
        
    }
}
