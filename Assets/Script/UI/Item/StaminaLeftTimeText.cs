using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using Zenject;
using System;
public class StaminaLeftTimeText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI leftTimeText;
    [Inject] private ItemTimerTaskContainer itemTimerTaskContainer;

    public enum State
    {
        None,
        Stamina,
        AnotherTicket,
        PvpReload
    }
    public State currentState = State.Stamina;

    public void Start()
    {
        
    }

    public void Update()
    {
        ItemTimerTask targetTask;

        switch (currentState)
        {
            case State.Stamina:
                targetTask = itemTimerTaskContainer.StaminaTimerTask;
                break;
            case State.AnotherTicket:
                targetTask = itemTimerTaskContainer.PvpTicketTimerTask;
                break;
            case State.PvpReload:
                targetTask = itemTimerTaskContainer.PvpReloadTimerTask;
                break;
            default:
                return;
        }

        if(targetTask.IsStopCouting())
        {
            leftTimeText.text = "00:00";
            return;
        }

        TimeSpan leftTime = targetTask.LeftTime;
        leftTimeText.text = string.Format("{0:D2}:{1:D2}", leftTime.Minutes, leftTime.Seconds);
    }
}
