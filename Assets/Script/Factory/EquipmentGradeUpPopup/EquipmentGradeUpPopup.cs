using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class EquipmentGradeUpPopup : MonoBehaviour
{
    [SerializeField] private EquipmentGradeUpSelectRow[] gradeUpSelectRows;
    [Inject] private PopupAgent popupAgent;

    public void Start()
    {
        for(int i = 0; i < gradeUpSelectRows.Length; i++)
        {
            gradeUpSelectRows[i].SetGrade(i );
        }
    }

    public void OnGradeUp()
    {
        UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
        bool[] gradeUpSelects = new bool[gradeUpSelectRows.Length];
        for(int i = 0; i < gradeUpSelectRows.Length; i++)
        {
            gradeUpSelects[i] = gradeUpSelectRows[i].IsSelected;
        }

        popupAgent.ClosePopup();

        List<ItemArgs> rewards = userEquipmentDB.AllGradeUp(gradeUpSelects);
        if(rewards.Count == 0)
        {
            return;
        }
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(rewards);
    }
}
