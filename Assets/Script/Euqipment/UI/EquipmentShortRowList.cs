using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class EquipmentShortRowList : MonoBehaviour
{
    [SerializeField] private List<EquipmentShortRow> equipmentShortRows = new List<EquipmentShortRow>();
    public List<EquipmentShortRow> EquipmentShortRows => equipmentShortRows;
    private int nemoId = 0;
    public void Awake()
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        userEquipmentDB.EquipmentingNemoChange.Where(tuple => tuple.nemoId == this.nemoId).Subscribe(_ =>
        {
            Init(nemoId);
        }).AddTo(this);
    }


    public void Init(int nemoId)
    {
        this.nemoId = nemoId;
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        EquipmentData[] equipmentDatas = userEquipmentDB.GetEquipmentDatas(nemoId);

        for (int i = 0; i < equipmentShortRows.Count; ++i)
        {
            if(equipmentDatas.Length <= i)
            {
                equipmentShortRows[i].SetEquipmentIndex(null);
            }
            else
            {
                equipmentShortRows[i].SetEquipmentIndex(equipmentDatas[i]);
            }
            
            if(equipmentShortRows[i].gameObject
                .TryGetComponent<EquipmentSelectPopupOpenButton>
                (out EquipmentSelectPopupOpenButton equipmentSelectPopupOpenButton))
            {
                equipmentSelectPopupOpenButton.Init(nemoId, i ,equipmentShortRows[i].EquipmentData);
            }
        }
    }
}
