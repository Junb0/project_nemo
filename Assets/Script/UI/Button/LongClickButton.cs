using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UniRx;


public class LongClickButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private System.IDisposable addTicketDisposable;
    public Subject<Unit> OnClickSubject = new Subject<Unit>();
    private bool isLongClick = false;

    public void OnPointerDown(PointerEventData eventData)
    {
        addTicketDisposable = Observable.Timer(System.TimeSpan.FromSeconds(0.5f)).Subscribe(_ =>
        {
            OnClickSubject.OnNext(Unit.Default);

            isLongClick = true;
            addTicketDisposable?.Dispose();

            addTicketDisposable = Observable.Timer(System.TimeSpan.FromSeconds(0.04f)).Repeat().Subscribe(_ =>
            {
                OnClickSubject.OnNext(Unit.Default);
            });
        });
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if(!isLongClick)
        {
            OnClickSubject.OnNext(Unit.Default);
        }
        addTicketDisposable?.Dispose();
        isLongClick = false;
    }
}
