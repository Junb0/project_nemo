using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using System.Linq;
using UniRx;

public class SMEventCoinShopPopup : MonoBehaviour
{
    [SerializeField] private SMEventCoinShopElement[] coinShopElements;

    [Inject] private PopupAgent popupAgent;

    private SMEventCoinShopSystem currentCoinShop;

    [SerializeField] private bool isInitToStart = true;

    private int currentPage = 0;
    public int CurrentPage => currentPage;

    public Subject<int> OnChangePage = new Subject<int>();

    public void OnEnable()
    {
        if(currentCoinShop != null)
        {
            SetUI(currentPage);
        }
    }

    public void SetCoinShop(SMEventCoinShopSystem coinShop)
    {
        currentCoinShop = coinShop;
        SetUI(currentPage);
    }

    public void SetUI(int page)
    {
        currentPage = page;
        int[] ids = currentCoinShop.GetPageData(currentPage).Select(data => data.id).ToArray();
        for (int i = 0; i < coinShopElements.Length; ++i)
        {
            if (i < ids.Length)
            {
                coinShopElements[i].gameObject.SetActive(true);
                coinShopElements[i].Init(ids[i], currentCoinShop, popupAgent);
            }
            else
            {
                coinShopElements[i].gameObject.SetActive(false);
            }
        }

        OnChangePage.OnNext(page);
    }
}
