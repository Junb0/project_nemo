using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Numerics;

public class GachaRateElement : MonoBehaviour
{
    public class ItemRate
    {
        public int id;
        public string name;
        public float rate;
        public BigInteger count = 1;
    }

    [SerializeField] private ItemIconUI itemIconUI;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemRateText;

    public void SetData(ItemRate itemRate)
    {
        itemIconUI.SetItem(itemRate.id, itemRate.count);
        itemNameText.text = itemRate.name;
        itemRateText.text = $"{itemRate.rate * 100f:0.0000}%";
    }
}
