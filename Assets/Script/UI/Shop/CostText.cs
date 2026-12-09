using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CostText : MonoBehaviour
{
    [SerializeField] private ItemIconUI itemIconUI;
    [SerializeField] private TextMeshProUGUI costText;

    public void SetCost(int item, int cost)
    {
        itemIconUI.SetItem(item, cost);
        costText.text = cost.ToString();
    }
}
