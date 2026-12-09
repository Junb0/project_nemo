using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Numerics;

public class AnotherWorldBonusStatPopup : MonoBehaviour
{
    private AnotherWorldBonusStatSystem bonusStatSystem;

    [SerializeField] private AnotherWorldBonusStatPanel currentStatPanel;
    [SerializeField] private AnotherWorldBonusStatPanel nextStatPanel;

    [SerializeField] private Button levelUpButton;
    [SerializeField] private TextMeshProUGUI levelUpCostText;
    [SerializeField] private ItemIconUI costIcon;

    [SerializeField] private GameObject[] progressActiveObjs;
    [SerializeField] private GameObject[] doneActiveObjs;

    public void Init(AnotherWorldBonusStatSystem system)
    {
        bonusStatSystem = system;
        UpdateUI();
    }

    public void UpdateUI()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger pieces = itemsDB.GetItem(AnotherWorldBonusStatSystem.LEVELUP_COST_ID).value;

        var currentStats = bonusStatSystem.GetAddStats();
        var nextStats = bonusStatSystem.GetNextAddStats();
        currentStatPanel.SetData(bonusStatSystem.GetNowLevel(), currentStats.damage, currentStats.hp);
        nextStatPanel.SetData(bonusStatSystem.GetNowLevel() + 1, nextStats.damage, nextStats.hp);

        levelUpButton.interactable = bonusStatSystem.CanLevelUp();
        levelUpCostText.text = pieces.ToString() + "/" + bonusStatSystem.GetCost().ToString();
        costIcon.SetItem(AnotherWorldBonusStatSystem.LEVELUP_COST_ID, 0);

        bool isMax = bonusStatSystem.MaxLevel() <= bonusStatSystem.GetNowLevel();
        
        for(int i = 0; i < progressActiveObjs.Length; i++)
        {
            progressActiveObjs[i].SetActive(!isMax);
        }
        for (int i = 0; i < doneActiveObjs.Length; i++)
        {
            doneActiveObjs[i].SetActive(isMax);
        }
    }

    public void OnClickLevelUp()
    {
        bonusStatSystem.LevelUp();
        UpdateUI();
    }
}
