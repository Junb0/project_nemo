using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UniRx;
using System.Numerics;

public class GachaButton : MonoBehaviour
{
    [SerializeField] protected PopupAgent popupAgent;
    [SerializeField] protected int gahcaId = 1;
    [SerializeField] protected int count;

    [SerializeField] protected int defaultCount;

    [SerializeField] protected GameObject defaultCostObject;
    [SerializeField] protected GameObject overlayCostObject;

    [SerializeField] protected TextMeshProUGUI defaultCostText;
    [SerializeField] protected TextMeshProUGUI overlayCostText;

    [SerializeField] protected TextMeshProUGUI countText;

    [SerializeField] protected int defaultCostId;
    [SerializeField] protected int defaultCostCount;
    [Header("Ticket")]
    [SerializeField] protected int overlayCostId;
    [SerializeField] protected bool isUseOverlayCostMin; // 2이상~defaultCount이하일 때만 사용
    [SerializeField] protected int overlayCostMin = 2; // 최소 사용 티켓 수

    protected ShopDrawMenu shopDrawMenu;

    protected int[] constResult = null;

    protected bool isOverlayCost = false;

    protected bool isWaitingSave = true;

    public void Start()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        SetCostState();

        itemsDB.OnChangedItemValue.Subscribe(_ =>
        {
            SetCostState();
        }).AddTo(this);
    }

    public void SetWaitingSave(bool value)
    {
        isWaitingSave = value;
    }

    public void OnEnable()
    {
        SetCostState();
    }

    public virtual void SetCostState()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger overlayCost = itemsDB.GetItem(overlayCostId).value;
        if(isUseOverlayCostMin)
        {
            if(overlayCost >= overlayCostMin && overlayCost <= defaultCount)
            {
                SetOverlayCost();
                return;
            }
        }

        if(itemsDB.GetItem(overlayCostId).value >= defaultCount)
        {
            SetOverlayCost();
        }
        else
        {
            SetDefaultCost();
        }
    }

    public BigInteger GetUsedOverlayCost()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger overlayCost = itemsDB.GetItem(overlayCostId).value;

        if(isUseOverlayCostMin)
        {
            if(overlayCost >= overlayCostMin && overlayCost <= defaultCount)
            {
                return overlayCost;
            }
            else if(overlayCost > defaultCount)
            {
                return defaultCount;
            }
            else if(overlayCost < overlayCostMin)
            {
                return 0;
            }
        }

        if(overlayCost > 0)
        {
            if(defaultCount > overlayCost)
            {
                return overlayCost;
            }
            else
            {
                return defaultCount;
            }
        }
        else
        {
            return 0;
        }
    }

    public void SetDefaultCost()
    {
        defaultCostObject.SetActive(true);
        overlayCostObject.SetActive(false);

        defaultCostText.text = defaultCostCount.ToString();
        isOverlayCost = false;

        count = defaultCount;
        countText.text = "x" + count.ToString();
    }

    public void SetOverlayCost()
    {
        defaultCostObject.SetActive(false);
        overlayCostObject.SetActive(true);

        overlayCostText.text = GetUsedOverlayCost().ToString();
        isOverlayCost = true;

        count = (int)GetUsedOverlayCost();
        countText.text = "x" + count.ToString();
    }

    public bool UseCost()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

        if(isOverlayCost)
        {
            if(itemsDB.GetItem(overlayCostId).value < GetUsedOverlayCost())
            {
                return false;
            }
            itemsDB.AddItem(overlayCostId, -GetUsedOverlayCost());
            return true;
        }
        else
        {
            if(itemsDB.GetItem(defaultCostId).value < defaultCostCount)
            {
                return false;
            }
            itemsDB.AddItem(defaultCostId, -defaultCostCount);
            return true;
        }
    }


    public virtual void OnClick()
    {
        int gachaCount = count;
        if(UseCost() == false)
        {
            Debug.Log("아이템이 부족합니다.");
            return;
        }
        AnalyticsLog.Event("gacha_pull",
            new Firebase.Analytics.Parameter("gacha_type", GetType().Name),
            new Firebase.Analytics.Parameter("gacha_id", (long)gahcaId),
            new Firebase.Analytics.Parameter("count", (long)gachaCount));
        DoGacha(gachaCount);
    }

    public virtual void DoGacha(int count)
    {
    }

    public void SetConstResult(int[] result)
    {
        constResult = result;
    }

    public void SetNoneConstResult()
    {
        constResult = null;
    }
}
