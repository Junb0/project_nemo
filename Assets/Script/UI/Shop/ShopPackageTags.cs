using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopPackageTags : MonoBehaviour
{
    [SerializeField] private GameObject daily;
    [SerializeField] private GameObject weekly;
    [SerializeField] private GameObject monthly;
    [SerializeField] private GameObject allDays;

    [SerializeField] private Button dailyButton;
    [SerializeField] private Button weeklyButton;
    [SerializeField] private Button monthlyButton;
    [SerializeField] private Button allDaysButton;

    [SerializeField] private PeriodicResetTimer periodicResetTimer;

    public void Start()
    {
        OnClickMonthly(); // Default to daily view on start
        dailyButton.onClick.AddListener(OnClickDaily);
        weeklyButton.onClick.AddListener(OnClickWeekly);
        monthlyButton.onClick.AddListener(OnClickMonthly);
        allDaysButton.onClick.AddListener(OnClickAllDays);

    }

    public void OnClickDaily()
    {
        daily.SetActive(true);
        weekly.SetActive(false);
        monthly.SetActive(false);
        allDays.SetActive(false);
        
        dailyButton.interactable = false;
        weeklyButton.interactable = true;
        monthlyButton.interactable = true;
        
        allDaysButton.interactable = true;

        periodicResetTimer.SetPeriod(ResetPeriod.Daily);
        periodicResetTimer.gameObject.SetActive(true);
    }

    public void OnClickWeekly()
    {
        daily.SetActive(false);
        weekly.SetActive(true);
        monthly.SetActive(false);
        allDays.SetActive(false);
        dailyButton.interactable = true;
        weeklyButton.interactable = false;
        monthlyButton.interactable = true;
        allDaysButton.interactable = true;

        periodicResetTimer.SetPeriod(ResetPeriod.Weekly);
        periodicResetTimer.gameObject.SetActive(true);
    }

    public void OnClickMonthly()
    {
        daily.SetActive(false);
        weekly.SetActive(false);
        monthly.SetActive(true);
        allDays.SetActive(false);
        dailyButton.interactable = true;
        weeklyButton.interactable = true;
        monthlyButton.interactable = false;
        allDaysButton.interactable = true;

        periodicResetTimer.SetPeriod(ResetPeriod.Monthly);
        periodicResetTimer.gameObject.SetActive(true);
    }

    public void OnClickAllDays()
    {
        daily.SetActive(false);
        weekly.SetActive(false);
        monthly.SetActive(false);
        allDays.SetActive(true);

        dailyButton.interactable = true;
        weeklyButton.interactable = true;
        monthlyButton.interactable = true;
        allDaysButton.interactable = false;

        periodicResetTimer.gameObject.SetActive(false); // Disable timer for All Days
    }
}
