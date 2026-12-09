using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using Zenject;
using UnityEngine.UI;
public class FactoryUI : MonoBehaviour
{
    [SerializeField] private EquipmentReinforceUI equipmentReinforceUI;
    [Inject] private PopupAgent popupAgent;

    private int index = 0;
    public int Index
    {
        get{ return index;}
    }

    public Subject<int> OnChangeTab = new Subject<int>();
    public System.Action[] actions;

    public void OnEnable()
    {
        OnClickReinforce();
        actions = new System.Action[5];
        actions[0] = OnClickReinforce;
        actions[1] = OnClickGradeUp;
        actions[2] = OnClickAdditional;
        actions[3] = OnClickSmelting;
        actions[4] = OnClickGrind;
    }

    public void OnAction(int index)
    {
        actions[index]?.Invoke();
    }

    public void OnAllGradeUp()
    {
        popupAgent.ShowYesOrNo("고급 장비이하의 장비를 모두 합성합니다.\n합성 시 레벨업에 사용된 재화를 돌려받습니다.\n합성하시겠습니까?", 
            () => { AllGradeUp(); }, 
            () => { });
    }

    public void AllGradeUp()
    {
        // equipmentReinforceUI.EquipmentList.ClearRestoreSubject();
        // List<ItemArgs> itemArgs = new List<ItemArgs>();
        // UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        // itemArgs = userEquipmentDB.AllGradeUp();

        // equipmentReinforceUI.SetEquipmentData(null);
        // OnClickReinforce();

        // if(itemArgs.Count > 0)
        // {
        //     ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        //     itemRewardPopup.SetReward(itemArgs);
        // }
        // equipmentReinforceUI.EquipmentList.AddRestoreSubject();
        // equipmentReinforceUI.EquipmentList.ReSpawnIcon();
    }

    public void OnClickReinforce()
    {
        equipmentReinforceUI.SetEquipmentReinforceType(EquipmentReinforceUI.EquipmentReinforceType.LevelUp);
        index = 0;
        OnChangeTab.OnNext(index);
    }

    public void OnClickGradeUp()
    {
        equipmentReinforceUI.SetEquipmentReinforceType(EquipmentReinforceUI.EquipmentReinforceType.GradeUp);
        index = 1;
        OnChangeTab.OnNext(index);
    }

    public void OnClickAdditional()
    {
        equipmentReinforceUI.SetEquipmentReinforceType(EquipmentReinforceUI.EquipmentReinforceType.AdditionalRestore);
        index = 2;
        OnChangeTab.OnNext(index);
    }

    public void OnClickSmelting()
    {
        equipmentReinforceUI.SetEquipmentReinforceType(EquipmentReinforceUI.EquipmentReinforceType.Smelting);
        index = 3;
        OnChangeTab.OnNext(index);
    }

    public void OnClickGrind()
    {
        equipmentReinforceUI.SetEquipmentReinforceType(EquipmentReinforceUI.EquipmentReinforceType.Grind);
        index = 4;
        OnChangeTab.OnNext(index);
    }
}
