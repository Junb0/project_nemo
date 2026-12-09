using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UniRx;
using System.Numerics;
public class TicketTableUI : MonoBehaviour
{
    [SerializeField] private int id;
    [SerializeField] private int addExp;
    [SerializeField] private ItemIconUI itemIcon;

    [SerializeField] private LongClickButton addOneMinButton;
    [SerializeField] private LongClickButton zeroButton;

    [SerializeField] private LongClickButton addOneButton;
    [SerializeField] private LongClickButton addMaxButton;

    public Subject<BigInteger> OnChangeTicket = new Subject<BigInteger>();
    private BigInteger _maxCount;
    private BigInteger _nowCount;

    public void Awake()
    {
        addOneMinButton.OnClickSubject.Subscribe(_ =>
        {
            AddCount(-1);
        });

        zeroButton.OnClickSubject.Subscribe(_ =>
        {
            AddCount(-_nowCount);
        });

        addOneButton.OnClickSubject.Subscribe(_ =>
        {
            AddCount(1);
        });

        addMaxButton.OnClickSubject.Subscribe(_ =>
        {
            AddCount(_maxCount);
        });
    }

    public void OnEnable()
    {
        Init();
    }

    public void Init()
    {
        _nowCount = 0;
        itemIcon.SetItem(id, 0);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        ItemsData data = itemsDB.GetItem(id);

        _maxCount = data.value;
        itemIcon.SetText(_nowCount + "/" + _maxCount);
    }

    public void AddCount(BigInteger count)
    {
        _nowCount += count;
        if(_nowCount > _maxCount)
        {
            _nowCount = _maxCount;
        }

        if(_nowCount < 0)
        {
            _nowCount = 0;
        }
        
        itemIcon.SetText(_nowCount + "/" + _maxCount);

        OnChangeTicket.OnNext(id);
    }

    public void UseTicket()
    {
        if(_nowCount <= 0)
        {
            return;
        }
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(id, -_nowCount);

        _nowCount = 0;

        _maxCount = itemsDB.GetItem(id).value;
        
        itemIcon.SetText(_nowCount + "/" + _maxCount);

        OnChangeTicket.OnNext(id);
    }

    public BigInteger GetExp()
    {
        return _nowCount * addExp;
    }
}
