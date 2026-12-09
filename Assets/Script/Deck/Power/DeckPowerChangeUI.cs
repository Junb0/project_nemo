using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Zenject;
using UniRx;
using DG.Tweening;

public class DeckPowerChangeUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI powerText;

    [Inject] private DeckPowerCounter deckPowerCounter;
    [SerializeField] private CanvasGroup canvasGroup;

    private System.IDisposable disposable = null;

    private void Start()
    {
        deckPowerCounter.OnChangeSubject.Subscribe(addPower =>
        {
            // powerText.text = power.ToString();
            if(addPower == 0) return;
            if(addPower > 0)
            {
                StartTween(deckPowerCounter.NowPower.ToString("N0") + $"<color=green>(+{addPower.ToString("N0")})</color>");
            }
            else
            {
                StartTween(deckPowerCounter.NowPower.ToString("N0") + $"<color=red>({addPower.ToString("N0")})</color>");
            }
        });
    }    

    public void StartTween(string text)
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
