using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using Zenject;
using System;
public enum PvpTimerTaskItem
{
    PvpTicket,
    RerollTicket
}
public class PvpLeftTimeText : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI leftTimeText;
    [Inject] private ItemTimerTaskContainer itemTimerTaskContainer;
    [SerializeField] private PvpTimerTaskItem pvpTimerTaskItem;
    public void Start()
    {

    }

    public void Update()
    {


        if (pvpTimerTaskItem == PvpTimerTaskItem.PvpTicket)
        {
            if(itemTimerTaskContainer.PvpTicketTimerTask == null)
            {
                return;
            }
            if (itemTimerTaskContainer.PvpTicketTimerTask.IsStopCouting())
            {
                leftTimeText.text = "00:00";
                return;
            }

            TimeSpan leftTime = itemTimerTaskContainer.PvpTicketTimerTask.LeftTime;
            leftTimeText.text = string.Format("{0:D1}:{1:D2}:{2:D2}", leftTime.Hours, leftTime.Minutes, leftTime.Seconds);
        }
        else if (pvpTimerTaskItem == PvpTimerTaskItem.RerollTicket)
        {
            if (itemTimerTaskContainer.PvpReloadTimerTask == null)
            {
                return;
            }   
            if (itemTimerTaskContainer.PvpReloadTimerTask.IsStopCouting())
            {
                leftTimeText.text = "00:00";
                return;
            }

            TimeSpan leftTime = itemTimerTaskContainer.PvpReloadTimerTask.LeftTime;
            leftTimeText.text = string.Format("{0:D2}:{1:D2}", leftTime.Minutes, leftTime.Seconds);
        }
    }
}
