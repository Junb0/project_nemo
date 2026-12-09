using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Selectable))]
public class ElasticButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum TweenType
    {
        Scale,
        RotationScale
    }

    [SerializeField] private Transform _targetTransform;
    [SerializeField] private bool isPlaySound = true;
    private Vector3 _originScale;
    private int sfxId = 10;
    
    private Selectable _selectable;

    [SerializeField] private TweenType tweenType = TweenType.Scale;

    void Awake()
    {
        _selectable = GetComponent<Selectable>();
        if (_targetTransform == null)
        {
            _targetTransform = transform;
        }
            _originScale = _targetTransform.localScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_selectable.interactable) 
        {
            OnDownTween();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (_selectable.interactable)
        {
            OnUpTween();
        }
    }

    public void OnDownTween()
    {
        switch(tweenType)
        {
            case TweenType.Scale:
                _targetTransform.DOScale(_originScale * 0.9f, 0.15f).SetUpdate(true);
                break;
            case TweenType.RotationScale:
                _targetTransform.DOScale(_originScale * 0.9f, 0.15f).SetUpdate(true);
                _targetTransform.DORotate(new Vector3(0, 0, 10f), 0.15f).SetUpdate(true);
                break;
        }
    }

    public void OnUpTween()
    {
        switch(tweenType)
        {
            case TweenType.Scale:
                _targetTransform.DOScale(_originScale, 0.5f).SetEase(Ease.OutElastic).SetUpdate(true);
                if(isPlaySound)
                {
                    EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(sfxId, Vector3.zero));
                }
                break;
            case TweenType.RotationScale:
                _targetTransform.DOScale(_originScale, 0.5f).SetEase(Ease.OutElastic).SetUpdate(true);
                _targetTransform.DORotate(Vector3.zero, 0.5f).SetEase(Ease.OutElastic).SetUpdate(true);
                if(isPlaySound)
                {
                    EventBroadcaster.Broadcast<PlaySFX>(new PlaySFX(sfxId, Vector3.zero));
                }
            break;
        }
    }
    
    private void Reset()
    {
        _targetTransform = transform;
    }
}
