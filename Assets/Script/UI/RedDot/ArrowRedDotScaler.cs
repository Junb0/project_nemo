using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ArrowRedDotScaler : MonoBehaviour
{
    public void OnEnable()
    {
        this.transform.DOScaleY(1.08f, 0.25f).SetLoops(-1, LoopType.Yoyo);
    }
}
