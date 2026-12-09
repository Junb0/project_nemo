using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;
using UniRx;


public class AttenDancePopupIndex : MonoBehaviour
{
    [SerializeField] private AttendanceElement[] attendanceElements;
    
    [Inject] private PopupAgent popupAgent;

    private Attendance attendance;
    public void SetAttendance(Attendance attendance)
    {
        this.attendance = attendance;
        for(int i = 0; i < attendanceElements.Length; ++i)
        {
            attendanceElements[i].SetData(attendance.GetAttendanceItem(i + 1), i + 1);
            attendanceElements[i].SetState(attendance.GetAttendanceState(i + 1));
        }
        
        attendanceElements.Select(x => x.OnClickSubject).Merge().Subscribe(x =>
        {
            ClaimAll();
        });
        Debug.Log("Start");
    }

    public void ClaimAll()
    {
        List<ItemArgs> itemArgs = attendance.AllClaim();

        for (int i = 0; i < attendanceElements.Length; ++i)
        {
            attendanceElements[i].SetState(attendance.GetAttendanceState(i + 1));
        }
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(itemArgs);
    }
}
