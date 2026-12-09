using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TreasureStatRow : MonoBehaviour
{
    [SerializeField] private Image backImage;
    [SerializeField] private Sprite[] backSprites;

    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI levelText;

    public void SetRow(int level, string name)
    {
        TreasureDB treasureDB = DatabaseCenter.Get<TreasureDB>();
        int grade = treasureDB.GradeToLevel(level);

        backImage.sprite = backSprites[grade];
        nameText.text = name;
        levelText.text = $"Lv.{level}";
    }
}
