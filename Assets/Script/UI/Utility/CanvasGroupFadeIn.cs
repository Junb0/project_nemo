using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UniRx;

public class CanvasGroupFadeIn : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float delay = 0f;
    private System.IDisposable delayDisposable;

    public void OnEnable()
    {
        delayDisposable?.Dispose();
        delayDisposable = Observable.Timer(System.TimeSpan.FromSeconds(delay)).Subscribe(_ => StartTween()).AddTo(this);
        canvasGroup.DOKill();
        canvasGroup.alpha = 0;
    }

    public void StartTween()
    {

        canvasGroup.DOFade(1, 0.3f).SetEase(Ease.OutQuad);
    }
}
