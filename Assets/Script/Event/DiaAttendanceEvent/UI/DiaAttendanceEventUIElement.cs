using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class DiaAttendanceEventUIElement : MonoBehaviour
{
    private DiaAttendanceEventSystem.AttendanceData attendanceData;
    public DiaAttendanceEventSystem.AttendanceData AttendanceData => attendanceData;
    [SerializeField] private TextMeshProUGUI dateText;
    [SerializeField] private ItemIconUI itemIconUI;
    [SerializeField] private GameObject receivedMark;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private GameObject canClaimMark;

    public Subject<DiaAttendanceEventUIElement> OnClickSubject = new Subject<DiaAttendanceEventUIElement>();
    public void Init(DiaAttendanceEventSystem.AttendanceData data)
    {
        attendanceData = data;
        SetUI();
    }

    public void SetUI()
    {
        itemIconUI.SetItem(attendanceData.GetReward());
        dateText.text = attendanceData.GetDateTime().ToString("MM/dd");
    }
    public void SetReceived(bool received)
    {
        receivedMark.SetActive(received);
    }

    public void SetActive(bool active)
    {
        // activeMark.SetActive(active);
        // backgroundImage.color = active ? Color.white : Color.gray;
    }

    public void SetCanClaim(bool canClaim)
    {
        backgroundImage.color = canClaim ? Color.white : Color.gray;
        canClaimMark.SetActive(canClaim);
    }

    public void OnClick()
    {
        OnClickSubject.OnNext(this);
    }
}
