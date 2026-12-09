using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
using Zenject;

public class TradeItemButton : MonoBehaviour
{
    [SerializeField] private ItemIconUI itemIcon;

    [SerializeField] private CostText priceText;

    [Inject] private PopupAgent popupAgent;

    [SerializeField] private int reqKey;
    [SerializeField] private int reqValue;
    [SerializeField] private int rewardKey;
    [SerializeField] private int rewardValue;
    [SerializeField] private bool isBuyCheck = false;

    private KeyValuePair<int, int> requestItem;
    private KeyValuePair<int, int> rewardItem;

    [SerializeField] private GameObject soldOutImage;

    public void Start()
    {
        if (reqKey != 0 && reqValue != 0 && rewardKey != 0 && rewardValue != 0)
        {
            SetTradeItem(new KeyValuePair<int, int>(reqKey, reqValue),
                new KeyValuePair<int, int>(rewardKey, rewardValue));
        }
    }

    public void SetTradeItem(KeyValuePair<int, int> requestItem,
        KeyValuePair<int, int> rewardItem)
    {
        this.requestItem = requestItem;
        this.rewardItem = rewardItem;

        itemIcon.SetItem(rewardItem.Key, rewardItem.Value);
        priceText.SetCost(requestItem.Key, requestItem.Value);
    }

    public void SetSoldOut(bool isSoldOut)
    {
        soldOutImage.SetActive(isSoldOut);
    }

    public void OnClick()
    {
        if (isBuyCheck)
        {
            popupAgent.ShowYesOrNo("아이템을 구매하시겠습니까?",
                () => { BuyItem(); },
                null);
        }
        else
        {
            BuyItem();
        }

    }
    public void BuyItem()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        List<ItemArgs> itemArgs = new List<ItemArgs>();

        if (itemsDB.GetItem(requestItem.Key).value < requestItem.Value)
        {
            Debug.Log("아이템이 부족합니다.");
            return;
        }

        itemsDB.AddItem(rewardItem.Key, rewardItem.Value);
        itemsDB.AddItem(requestItem.Key, -requestItem.Value);

        itemArgs.Add(new ItemArgs(rewardItem.Key, rewardItem.Value));

        if(popupAgent != null)
        {
            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(itemArgs);
        }
        else
        {
            Debug.Log("popupAgent null: " + rewardItem.Key + ", " + rewardItem.Value);
        }
        SaveDataManager.Instance.SaveImmediately();
    }
}
