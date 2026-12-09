using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;

public class EquipmentSelectButton : MonoBehaviour
{
    [SerializeField] private NemoIcon equipNemoIcon;
    [SerializeField] private ItemIconUI equipItemIcon;
    [SerializeField] private TextMeshProUGUI levelText;
    private int equipIndex = 0;

    public Subject<int> OnClick = new Subject<int>();

    public void OnClickButton()
    {
        OnClick.OnNext(equipIndex);
    }

    public void SetEquipIndex(int index)
    {
        equipIndex = index;

        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();

        EquipmentData equipmentData = userEquipmentDB.GetEquipmentData(index);

        if(equipmentData == null)
        {
            gameObject.SetActive(false);
            return;
        }
        EquipmentInfoDatabase equipmentInfoDatabase = DatabaseCenter.Get<EquipmentInfoDatabase>();

        EquipmentInfoDatabase.EquipmentInfoData equipmentInfo = equipmentInfoDatabase.GetEquipmentInfo(equipmentData.equipmentId);
        
        int equipmentingNemo = equipmentData.equipmentingNemo;
        if(equipmentingNemo > 0)
        {
            equipNemoIcon.gameObject.SetActive(true);
            equipNemoIcon.SetId(equipmentingNemo);
        }
        else
        {
            equipNemoIcon.gameObject.SetActive(false);
        }
        equipItemIcon.SetItem(equipmentInfo.id, 1);
        levelText.text = "Lv." + equipmentData.level.ToString();
    }
}
