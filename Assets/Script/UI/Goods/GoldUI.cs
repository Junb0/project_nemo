using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using UniRx;

public class GoldUI : GoodsUI<GoldData>
{
    [SerializeField] private TextMeshProUGUI goldText;
    private GoldDB goldDB;
    private int nowCount = 0;

    private DG.Tweening.Core.TweenerCore<int, int, DG.Tweening.Plugins.Options.NoOptions> goldTween;

    public void Start()
    {
        goldDB = DatabaseCenter.Get<GoldDB>();
        
        nowCount = goldDB.Data.value;
        goldText.text = nowCount.ToString();

        goldDB.Data.OnChanged.Subscribe(gold => DoCountGold(gold)).AddTo(this);
    }

    public void DoCountGold(int goalGold)
    {
        if(goldTween != null)
        {
            goldTween.Kill();
        }

        goldTween = DOTween.To(() => nowCount, x => nowCount = x, goalGold, 0.5f)
            .OnUpdate(() => goldText.text = nowCount.ToString());
    }
}
