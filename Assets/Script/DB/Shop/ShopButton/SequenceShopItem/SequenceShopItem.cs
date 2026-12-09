using UnityEngine;
using Zenject;
using System.Collections.Generic;
using UniRx;

public class SequenceShopItem : MonoBehaviour
{
    [Inject] private ShopItemSystem shopItemSystem;
    [SerializeField] private string[] shopItemIds;

    [SerializeField] private ShopItemButton shopItemButton;
    public ShopItemButton GetShopItemButton() { return shopItemButton; }
    [SerializeField] private GameObject doneObject;
    [SerializeField] private bool isInitOnStart = true;
    public void Start()
    {
        // shopItemSystem.OnPurchaseShopItem.Subscribe(_ => Refresh()).AddTo(this);

        if(isInitOnStart)
            Refresh();
    }

    public void Refresh()
    {
        bool isAllDone = true;
        for(int i = 0; i < shopItemIds.Length; i++)
        {
            int leftCount = shopItemSystem.GetLeftCount(shopItemIds[i]);

            if(leftCount <= 0)
            {
            }
            else
            {
                shopItemButton.SetShopItemId(shopItemIds[i]);
                isAllDone = false;
                break;
            }
        }
        doneObject.SetActive(isAllDone);
        shopItemButton.gameObject.SetActive(!isAllDone);
    }
}
