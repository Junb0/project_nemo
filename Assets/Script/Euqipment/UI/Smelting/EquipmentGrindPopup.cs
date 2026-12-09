using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using UniRx;
using Zenject;

public class EquipmentGrindPopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI equipNameText;
    [SerializeField] private TextMeshProUGUI defaultSmeltingStoneText;
    [SerializeField] private TextMeshProUGUI smeltingReturnStoneText;
    [SerializeField] private TextMeshProUGUI returnLevelElementText;

    [SerializeField] private EquipmentShortRow equipmentShortRow;
    [SerializeField] private EquipmentLevelStatUI equipmentLevelStatUI;
    [SerializeField] private EquipmentTierUI equipmentTierUI;

    [SerializeField] private EquipmentAdditionalRow[] equipmentAdditionalRows;

    [SerializeField] private Button grindButton;

    [Inject] private PopupAgent popupAgent;

    private EquipmentData currentEquipmentData;

    public void Start()
    {
        grindButton.onClick.AddListener(OnClickGrind);
    }

    public void SetEquipmentData(EquipmentData equipmentData)
    {
        currentEquipmentData = equipmentData;

        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();
        EquipmentInfoDatabase.EquipmentInfoData equipmentInfo = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();

        EquipmentSmeltingInfoDatabse equipmentSmeltingInfoDatabse = DatabaseCenter.Get<EquipmentSmeltingInfoDatabse>();

        string equipmentName = equipmentInfo.name;
        equipNameText.text = equipmentName + $"(+ {equipmentData.smeltingLevel.ToString()})";

        equipmentShortRow.SetEquipmentIndex(equipmentData);
        equipmentLevelStatUI.SetStat(equipmentData.equipmentId, equipmentData.level, equipmentInfo.grade, equipmentData.smeltingLevel);
        equipmentTierUI.SetStat(equipmentData.equipmentId);

        int defaultSmeltingStone = EquipmentSmeltingInfoDatabse.SMELTING_STONE_REWARD_COUNT;
        int smeltingReturnStone = (int)equipmentSmeltingInfoDatabse.GetGrindSmeltingLevelReward(equipmentData.smeltingLevel).value;
        List<ItemArgs> returnLevelElement = userEquipmentDB.GetLevelResetReward(equipmentData);

        defaultSmeltingStoneText.text = defaultSmeltingStone.ToString() + " 제련석을 획득합니다.";
        smeltingReturnStoneText.text = smeltingReturnStone.ToString() + " 제련석을 회수합니다.";

        smeltingReturnStoneText.gameObject.SetActive(smeltingReturnStone > 0);

        returnLevelElementText.text = "";

        bool hasReturnLevel = false;

        for(int i = 0; i < returnLevelElement.Count; i++)
        {
            ItemArgs itemArgs = returnLevelElement[i];
            if(itemArgs.id == 11 && itemArgs.value > 0)
            {
                returnLevelElementText.text += $"골드 {itemArgs.value}";
                hasReturnLevel = true;
            }
            else if(itemArgs.id == 30 && itemArgs.value > 0)
            {
                returnLevelElementText.text += $" 강화석 {itemArgs.value}";
                hasReturnLevel = true;
            }
        }
        returnLevelElementText.gameObject.SetActive(hasReturnLevel);

        returnLevelElementText.text += "을 회수합니다.";

        if(equipmentData.optionInfos == null)
        {
            for (int i = 0; i < equipmentAdditionalRows.Length; i++)
            {
                equipmentAdditionalRows[i].SetEquipmentOptionInfo(null);
            }
        }
        else
        {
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

        grindButton.interactable = equipmentSmeltingInfoDatabse.IsCanGrind(equipmentData);
    }

    public void OnClickGrind()
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        EquipmentSmeltingInfoDatabse equipmentSmeltingInfoDatabse = DatabaseCenter.Get<EquipmentSmeltingInfoDatabse>();

        if(equipmentSmeltingInfoDatabse.IsCanGrind(currentEquipmentData) == false)
        {
            Debug.LogError("Grind Not Possible");
            return;
        }

        if(currentEquipmentData.equipmentingNemo != 0)
        {
            NemoInfoDatabase nemoInfoDatabase = DatabaseCenter.Get<NemoInfoDatabase>();
            NemoInfoDatabase.NemoInfoData nemoInfo = nemoInfoDatabase.GetNemoInfo(currentEquipmentData.equipmentingNemo);

            popupAgent.ShowYesOrNo("현재 " + nemoInfo.name + "에 장착중인 장비입니다. 그래도 분해하시겠습니까?", RealGrind, null);
        }
        else
        {
            RealGrind();
        }
        // popupAgent.ShowYesOrNo()

    }

    private void RealGrind()
    {
        if(currentEquipmentData == null)
        {
            return;
        }
        EquipmentSmeltingInfoDatabse equipmentSmeltingInfoDatabse = DatabaseCenter.Get<EquipmentSmeltingInfoDatabse>();
        popupAgent.ClosePopup();

        List<ItemArgs> rewards = equipmentSmeltingInfoDatabse.GrindEquipment(currentEquipmentData);

        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(rewards);
    }
}
