using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeasonPassUIController : MonoBehaviour
{
    [SerializeField] private SeasonPassUI seasonPassUI;
    [SerializeField] private SeasonMissionUI seasonMissionUI;

    public void Start()
    {
        SetPass(1);
    }

    public void SetPass(int passID)
    {
        seasonPassUI.Load(passID);
        seasonMissionUI.SetPass(passID);
    }

    public void OnOpenMission()
    {
        seasonMissionUI.gameObject.SetActive(true);
    }

    public void OnCloseMission()
    {
        seasonMissionUI.gameObject.SetActive(false);
    }
}
