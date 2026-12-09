using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class PlayerTitleObj : MonoBehaviour
{
    [SerializeField] private TMP_Text titleName;
    [SerializeField] private Image titleImage;

    public void SetTitleName(string name,int rarity)
    {
        titleName.text = name;
        titleName.color = GetRarityColor(rarity);
    }
    Color GetRarityColor(int rarity)
    {
        switch (rarity)
        {
            case 1:
                return Color.white;
            case 2:
                return Color.green;
            case 3:
                return Color.blue;
            case 4:
                return Color.yellow;
            default:
                return Color.red;
        }
    }
}
