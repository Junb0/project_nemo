using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using Zenject;

public class PeriodicResetTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private ResetPeriod resetPeriod;
    [Inject] private PeriodicResetHandler periodicResetHandler;

    public void SetPeriod(ResetPeriod period)
    {
        resetPeriod = period;
    }
    public void Update()
    {
        TimeSpan leftTime = periodicResetHandler.GetRemainingTime(resetPeriod);

        if(leftTime.TotalSeconds <= 0)
        {
            timerText.text = "00:00:00";
        }
        else
        {
            timerText.text = string.Format("{0:D2}:{1:D2}:{2:D2}:{3:D2}", 
                leftTime.Days, leftTime.Hours, leftTime.Minutes, leftTime.Seconds);
        }
    }
}
