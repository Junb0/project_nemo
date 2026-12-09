using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UniRx;

public class TicketTableButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private int id;
    
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private ItemIconUI itemIconUI;

    [SerializeField] private LongClickButton discountButton;

    private float coolTime = 0.5f;
    private bool isLongClick = false;
    public Subject<int> AddTicketSubject = new Subject<int>();
    public Subject<int> RemoveTicketSubject = new Subject<int>();

    private System.IDisposable addTicketDisposable;
    
    public void Start()
    {
        discountButton.OnClickSubject.Subscribe(_ =>
        {
            RemoveTicketSubject.OnNext(id);
        }).AddTo(this);
    }

    public void SetText(int count, int maxCount)
    {
        countText.text = count + "/" + maxCount;
    }

    public void SetId(int id)
    {
        this.id = id;
        itemIconUI.SetItem(id, 1);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        addTicketDisposable = Observable.Timer(System.TimeSpan.FromSeconds(coolTime)).Subscribe(_ =>
        {
            AddTicketSubject.OnNext(id);

            isLongClick = true;
            addTicketDisposable?.Dispose();

            addTicketDisposable = Observable.Timer(System.TimeSpan.FromSeconds(0.04f)).Repeat().Subscribe(_ =>
            {
                AddTicketSubject.OnNext(id);
            });
        });
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if(!isLongClick)
        {
            AddTicketSubject.OnNext(id);
        }
        addTicketDisposable?.Dispose();
        coolTime = 1;
        isLongClick = false;
    }
}
