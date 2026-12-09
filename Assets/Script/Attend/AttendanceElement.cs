using System.Collections;
using System.Collections.Generic;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
public class AttendanceElement : MonoBehaviour
{
    [SerializeField] private ItemIconUI[] items;
    [SerializeField] private TextMeshProUGUI dayText;
    [SerializeField] private Button button;

    [SerializeField] private GameObject claimedImage;
    [SerializeField] private GameObject normalImage;
    [SerializeField] private GameObject canClaimImage;

    private AttendanceState state = AttendanceState.Normal;

    public Subject<int> OnClickSubject = new Subject<int>();

    private int day;

    public void SetData(List<ItemArgs> targetItem, int day)
    {
        for(int i = 0; i < items.Length; ++i)
        {
            if (i < targetItem.Count)
            {
                items[i].SetItem(targetItem[i]);
                items[i].gameObject.SetActive(true);
            }
            else
            {
                items[i].gameObject.SetActive(false);
            }
        }
        dayText.text = day.ToString()+"일차";
        this.day = day;
    }

    public void SetState(AttendanceState state)
    {
        this.state = state;
        switch (state)
        {
            case AttendanceState.Normal:
                button.interactable = false;
                break;
            case AttendanceState.CanClaim:
                button.interactable = true;
                break;
            case AttendanceState.Claimed:
                button.interactable = false;
                break;
        }

        claimedImage.SetActive(state == AttendanceState.Claimed);
        canClaimImage.SetActive(state == AttendanceState.CanClaim);
        normalImage.SetActive(state == AttendanceState.Normal);

    }

    public void OnClick()
    {
        OnClickSubject.OnNext(day);
    }
}