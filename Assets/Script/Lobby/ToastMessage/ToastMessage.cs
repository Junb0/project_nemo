using UnityEngine;
using TMPro;
using Zenject;
using UniRx;
using DG.Tweening;

public class ToastMessage : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI powerText;

    [SerializeField] private CanvasGroup canvasGroup;

    private System.IDisposable disposable = null;

    public void DoMessage(string text)
    {
        disposable?.Dispose();
        canvasGroup.transform.DOKill();
        canvasGroup.DOKill();
        powerText.text = text;
        canvasGroup.alpha = 1;
        canvasGroup.transform.localPosition = new Vector3(0, 0, 0);
        canvasGroup.transform.DOLocalMoveY(20, 0.4f).OnComplete(() =>
        {
            disposable = Observable.Timer(System.TimeSpan.FromSeconds(0.6f)).Subscribe((_) =>
            {
                canvasGroup.DOFade(0, 0.3f).OnComplete(() =>
                {
                    // canvasGroup.alpha = 1;
                    canvasGroup.transform.localPosition = new Vector3(0, 0, 0);
                });
            });
        });
    }
}
