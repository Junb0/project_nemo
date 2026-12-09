using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using TMPro;
using DG.Tweening;

public class StageMessagePopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private Image backgroundImage;

    private System.IDisposable disposable;

    public void StartPopup(string message)
    {
        messageText.text = message;
        backgroundImage.transform.DOScaleY(1, 1);

        disposable?.Dispose();
        
        disposable = Observable.Timer(System.TimeSpan.FromSeconds(3)).Subscribe(_ =>
        {
            backgroundImage.transform.DOScaleY(0, 1);
        });
    }
}
