using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using UniRx;

public class MainProgressOpenPopup : MonoBehaviour
{
    [System.Serializable]
    public class MainProgressData
    {
        public int openId;
        public Sprite contentSprite;
        public string contentText;
    }
    [SerializeField] private Image lightImage;
    [SerializeField] private Image contentImage;
    [SerializeField] private TextMeshProUGUI contentText;
    [SerializeField] private Image background;

    [SerializeField] private PopupAgent popupAgent;

    public Subject<Unit> OnEndSubject = new Subject<Unit>();

    public void Open(MainProgressData data)
    {
        lightImage.gameObject.SetActive(true);
        contentImage.gameObject.SetActive(true);
        contentText.gameObject.SetActive(true);
        lightImage.transform.DOKill();
        contentImage.transform.DOKill();
        
        lightImage.transform.localRotation = Quaternion.identity;
        lightImage.transform.DORotate(new Vector3(0, 0, 360), 5f, RotateMode.FastBeyond360).SetLoops(-1, LoopType.Restart).SetEase(Ease.Linear);

        contentImage.sprite = data.contentSprite;
        contentText.text = data.contentText;

        contentImage.transform.localScale = Vector3.zero;
        contentImage.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);

        Observable.Timer(System.TimeSpan.FromSeconds(1.2f)).Subscribe(_ =>
        {
            popupAgent.ClosePopup();
            OnEndSubject.OnNext(Unit.Default);
        });
    }

    public void VoidOpen(float sec)
    {
        lightImage.gameObject.SetActive(false);
        contentImage.gameObject.SetActive(false);
        contentText.gameObject.SetActive(false);

        Observable.Timer(System.TimeSpan.FromSeconds(sec)).Subscribe(_ =>
        {
            popupAgent.ClosePopup();
            OnEndSubject.OnNext(Unit.Default);
        });
    }
}
