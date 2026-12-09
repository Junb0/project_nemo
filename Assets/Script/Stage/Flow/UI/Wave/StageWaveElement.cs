using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class StageWaveElement : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private Sprite bossSprite;
    [SerializeField] private Sprite battleSprite;
    [SerializeField] private Sprite eventSprite;
    [SerializeField] private Sprite rewardSprite;
    [SerializeField] private Sprite nullSprite;

    public void SetWave(Wave type, int wave)
    {
        image.color = Color.white;
        waveText.text = wave.ToString();
        switch(type)
        {
            case BossWave:
                image.sprite = bossSprite;
                break;
            case BattleWave:
                image.sprite = battleSprite;
                break;
            case EventWave:
                image.sprite = eventSprite;
                break;
            case RewardWave:
                image.sprite = rewardSprite;
                break;
            case null:
                image.sprite = nullSprite;
                waveText.text = string.Empty;
                break;
        }
    }
}
