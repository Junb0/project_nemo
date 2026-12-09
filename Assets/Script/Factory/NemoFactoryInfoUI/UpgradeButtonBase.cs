using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
public abstract class UpgradeButtonBase : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    protected float _mouseDownTime = 0;
    protected float _upgradeTime = 0;
    protected bool _isMouseDown = false;
    [SerializeField] protected Button button;

    public const float UPGRADE_READY_TIME = 0.5f;
    public const float UPGRADE_TIME = 0.04f;

    protected System.Action _onUpgradeAction;

    public void OnPointerDown(PointerEventData eventData)
    {
        _isMouseDown = true;
        transform.DOKill();
        transform.DOScale(Vector3.one * 0.8f, 0.1f);
    }

    public void Update()
    {
        if(_isMouseDown)
        {
            if(!button.interactable)
            {
                _isMouseDown = false;
                _mouseDownTime = 0;
                _upgradeTime = 0;
            }

            // _onUpgradeAction?.Invoke();

            if(_mouseDownTime >= UPGRADE_READY_TIME)
            {
                _upgradeTime += Time.deltaTime;

                if(_upgradeTime >= UPGRADE_TIME)
                {
                    _upgradeTime = 0;
                    button.onClick?.Invoke();
                    UpgradeEffect();
                }

            }   
            else
            {
                _mouseDownTime += Time.deltaTime;
            }
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isMouseDown = false;
        _mouseDownTime = 0;
        _upgradeTime = 0;
        
        transform.DOKill();
        transform.DOScale(Vector3.one, 0.1f);
    }

    public abstract void OnClick();

    private void UpgradeEffect()
    {
        transform.DOScale(Vector3.one * 0.8f, 0.1f).OnComplete(() =>
        {
            transform.DOScale(Vector3.one, 0.04f);
        });
    }
}
