using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using DG.Tweening;

public class TitleToastMessage : MonoBehaviour
{
    [SerializeField] private PlayerTitlePanel playerTitle;
    private Vector3 startPosition;
    [SerializeField] private CanvasGroup canvasGroup;

    public void Start()
    {
        startPosition = transform.localPosition;
        PlayerTitleDB titleDB = DatabaseCenter.Get<PlayerTitleDB>();
        titleDB.OnTitleGet.Subscribe(titleId =>
        {
            Show(titleId);
        }).AddTo(this);
    }

    public void Show(int id)
    {
        gameObject.gameObject.SetActive(true);
        playerTitle.SetTitle(id);
        canvasGroup.alpha = 1f;

        transform.localPosition = startPosition + Vector3.up * 300;
        transform.DOLocalMoveY(startPosition.y, 0.5f).SetEase(Ease.OutBack).OnComplete(() =>
        {
            Observable.Timer(System.TimeSpan.FromSeconds(2)).Subscribe(_ =>
            {
                canvasGroup.DOFade(0f, 1f).OnComplete(() =>
                {
                    gameObject.SetActive(false);
                });
            }).AddTo(this);
        });
    }
}
