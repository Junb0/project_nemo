using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HalloweenPopup : MonoBehaviour
{
    [SerializeField] private Button attendanceButton;
    [SerializeField] private Button packageButton;

    [SerializeField] private GameObject attendancePanel;
    [SerializeField] private GameObject packagePanel;

    public void Start()
    {
        attendanceButton.onClick.AddListener(OnClickAttendanceButton);
        packageButton.onClick.AddListener(OnClickPackageButton);
        OnClickAttendanceButton();
    }

    public void OnClickAttendanceButton()
    {
        attendancePanel.SetActive(true);
        packagePanel.SetActive(false);
        attendanceButton.interactable = false;
        packageButton.interactable = true;
    }

    public void OnClickPackageButton()
    {
        attendancePanel.SetActive(false);
        packagePanel.SetActive(true);
        attendanceButton.interactable = true;
        packageButton.interactable = false;
    }
}
