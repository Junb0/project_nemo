using UnityEngine;
using Zenject;
using UnityEngine.UI;
using TMPro;
using UniRx;

public class EquipmentGrindUI : EquipmentReinforceUIElement
{
    [SerializeField] private TextMeshProUGUI nowSmeltingLevelText;
    [SerializeField] private TextMeshProUGUI returnSmeltingCountText;
    [SerializeField] private TextMeshProUGUI allGetSmeltingCountText;

    [SerializeField] private ItemIconUI returnSmeltingStoneIcon;
    [SerializeField] private ItemIconUI allGetSmeltingStoneIcon;
    [SerializeField] private ItemIconUI defaultGrindIcon;

    [SerializeField] private GameObject[] hasReturnObjects;
    [SerializeField] private Button grindButton;

    [Inject] private PopupAgent popupAgent;

    private EquipmentData currentEquipmentData;

    private CompositeDisposable compositeDisposable = new CompositeDisposable();

    
    public void SetEquipmentData(EquipmentData equipmentData)
    {
        currentEquipmentData = equipmentData;

        RefreshUI();

        compositeDisposable.Clear();

        if(currentEquipmentData == null)
            return;
            
        compositeDisposable.Add(currentEquipmentData.OnChangeSmelting
            .Subscribe(_ => RefreshUI()));
    }

    public void OnDestroy()
    {
        compositeDisposable.Dispose();
    }

    public override EquipmentReinforceUI.EquipmentReinforceType GetEquipmentReinforceType()
    {
        return EquipmentReinforceUI.EquipmentReinforceType.Grind;
    }

    public void RefreshUI()
    {
        if(currentEquipmentData == null)
        {
            grindButton.interactable = false;
            return;
        }
        EquipmentSmeltingInfoDatabse smeltingInfoDB = DatabaseCenter.Get<EquipmentSmeltingInfoDatabse>();

        nowSmeltingLevelText.text = $"현재 제련 등급 +{currentEquipmentData.smeltingLevel}";
        ItemArgs returnItem = smeltingInfoDB.GetGrindSmeltingLevelReward(currentEquipmentData.smeltingLevel);
        ItemArgs allGetItem = smeltingInfoDB.GetGrindReturnSmeltingStone(currentEquipmentData);

        if(returnItem == null)
        {
            returnItem = new ItemArgs(0, 0);
        }
        if(allGetItem == null)
        {
            allGetItem = new ItemArgs(0, 0);
        }
        
        bool hasReturn = returnItem.id != 0 && returnItem.value > 0;
        foreach(var obj in hasReturnObjects)
        {
            obj.SetActive(hasReturn);
        }

        returnSmeltingCountText.text = $"{returnItem.value}";
        allGetSmeltingCountText.text = $"{allGetItem.value}";

        returnSmeltingStoneIcon.SetItem(returnItem);
        allGetSmeltingStoneIcon.SetItem(allGetItem);
        defaultGrindIcon.SetItem(new ItemArgs(36, 30));

        grindButton.interactable = smeltingInfoDB.IsCanGrind(currentEquipmentData);
    }

    public void OnGrind()
    {
        if(currentEquipmentData == null)
        {
            Debug.LogError("No Equipment Data");
            return;
        }
        // EquipmentSmeltingInfoDatabse smeltingInfoDB = DatabaseCenter.Get<EquipmentSmeltingInfoDatabse>();
        // ItemArgs rewardItem = smeltingInfoDB.GrindEquipment(currentEquipmentData);
        // if(rewardItem != null)
        // {
        //     SetEquipmentData(null);
        // }

        EquipmentGrindPopup popup = popupAgent.PushPopup("Popup/EquipmentGrindPopup").GetComponent<EquipmentGrindPopup>();
        popup.SetEquipmentData(currentEquipmentData);
    }
}
