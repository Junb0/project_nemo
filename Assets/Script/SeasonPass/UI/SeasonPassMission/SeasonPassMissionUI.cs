using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeasonPassMissionUI : MonoBehaviour
{
    [SerializeField] private SeasonPassMissionButton[] seasonPassMissionButtons;

    public void SetSeasonPassMissionUI()
    {
        for (int i = 0; i < seasonPassMissionButtons.Length; ++i)
        {
            seasonPassMissionButtons[i].SetMissionButton(i, i, 0, 150);
        }
    }
}
