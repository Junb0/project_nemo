using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using UniRx;
using System.Linq;

public class GoodsUI<T> : MonoBehaviour where T : GoodsDataBase
{
    [SerializeField] protected TextMeshProUGUI countText;
    [SerializeField] protected Image iconImage;
    [SerializeField] protected Button button;

    protected T goodsDB;
    protected int nowCount = 0;

    protected DG.Tweening.Core.TweenerCore<int, int, DG.Tweening.Plugins.Options.NoOptions> countTween;
    protected GoodsDBBase<T> goodsDBBase;

    public void Start()
    {
        Database targetDB = DatabaseCenter.GetAll().Find((x) => x is GoodsDBBase<T>);
        goodsDBBase = targetDB as GoodsDBBase<T>;
        
        nowCount = goodsDBBase.Data.value;
        SetCountText(nowCount);

        goodsDBBase.Data.OnChanged.Subscribe(count => DoCount(count)).AddTo(this);
    }

    public void SetCountText(int count)
    {
        countText.text = BigNumber.BigIntegerManager.GetUnit(count);
    }

    public void DoCount(int goalCount)
    {   
        SetCountText(goalCount);
    }
}
