using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UniRx;

public class BingoEventNowPatternUI : MonoBehaviour
{
    [SerializeField] private Image[] partternImages;
    [SerializeField] private Sprite[] partternSprites; // 0: None, 1: Row, 2: Column, 3: Cross, 4: X

    private BingoEventSystem bingoEventSystem;
    private BingoEventPatternSystem bingoEventPatternSystem;

    public void Init(BingoEventSystem bingoEventSystem)
    {
        this.bingoEventSystem = bingoEventSystem;
        this.bingoEventPatternSystem = bingoEventSystem.BingoEventPatternSystem;

        bingoEventPatternSystem.OnUsePattern.Subscribe(x =>
        {
            SetData();
        }).AddTo(this);

        SetData();
    }

    public void SetData()
    {
        int[] patterns = bingoEventSystem.PatternQueue().ToArray();
        for(int i = 0; i < partternImages.Length; i++)
        {
            if(i < patterns.Length)
            {
                partternImages[i].sprite = partternSprites[patterns[i] - 1];
            }
            else
            {
                partternImages[i].sprite = partternSprites[0];
            }
        }
    }
}
