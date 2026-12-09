using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using System.Numerics;

public class ItemCountText : MonoBehaviour
{
    [SerializeField] protected TextMeshProUGUI itemCountText;
    [SerializeField] protected int targetItemID;
    [SerializeField] private bool isUnitText = false;
    [SerializeField] private bool isAlphabetical = false;

    [SerializeField] private ItemIconUI itemIconUI;

    [SerializeField] private bool waitForSave = false;

    protected ItemsDB itemsDB;

    public void Start()
    {
        itemsDB = DatabaseCenter.Get<ItemsDB>();
        Init();

        SetCount(itemsDB.GetItem(targetItemID).value);
    }

    public virtual void Init()
    {
        if(waitForSave)
        {
            itemsDB = DatabaseCenter.Get<ItemsDB>();
            SaveDataManager.Instance.OnSaveSuccess.Subscribe(_ => SetCount(itemsDB.GetItem(targetItemID).value)).AddTo(this);
        }
        else
        {
            itemsDB = DatabaseCenter.Get<ItemsDB>();
            itemsDB.OnChangedItemValue.Where(x => x == targetItemID)
                .Subscribe((x) => SetCount(itemsDB.GetItem(targetItemID).value)).AddTo(this);
        }
    }

    public void SetItem(int itemID)
    {
        itemsDB = DatabaseCenter.Get<ItemsDB>();
        targetItemID = itemID;
        if(itemIconUI != null)
        {
            itemIconUI.SetItem(new ItemArgs(targetItemID, itemsDB.GetItem(targetItemID).value));
        }
        SetCount(itemsDB.GetItem(targetItemID).value);
    }

    public virtual void SetCount(BigInteger count)
    {
        if(itemIconUI != null)
        {
            itemIconUI.SetItem(new ItemArgs(targetItemID, count));
        }
        if(isAlphabetical)
        {
            itemCountText.text = BigNumber.BigIntegerManager.GetUnitAlphabet(count);
            return;
        }

        if(isUnitText)
        {
            itemCountText.text = BigNumber.BigIntegerManager.GetUnit(count);
        }
        else
        {
            itemCountText.text = count.ToString();
        }
    }
}
