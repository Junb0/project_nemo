using System.Collections;
using System.Collections.Generic;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class SMEventCoinShopElement : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private ItemIconUI targetItemIcon;
    [SerializeField] private ItemIconUI costItemIcon;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private Image dim;
    private SMEventCoinShopSystem.CoinShopData coinShopData;
    private SMEventCoinShopSystem smEventCoinShopSystem;
    private PopupAgent popupAgent;
    private CompositeDisposable disposables = new CompositeDisposable();
    public void Init(int id, SMEventCoinShopSystem smEventCoinShopEvent, PopupAgent popupAgent)
    {
        smEventCoinShopSystem = smEventCoinShopEvent;
        coinShopData = smEventCoinShopSystem.GetCoinShopData(id);
        targetItemIcon.SetItem(coinShopData.item_id, coinShopData.amount);
        costItemIcon.SetItem(coinShopData.cost_id, coinShopData.cost_amount);
    
        this.popupAgent = popupAgent;

        SetUI();

        ItemsDB itemDB = DatabaseCenter.Get<ItemsDB>();
        itemDB.OnChangedItemValue
            .Where(x => x == coinShopData.cost_id)
            .Subscribe(_ => SetUI())
            .AddTo(disposables);
    }
    
    private void OnDestroy()
    {
        disposables.Dispose();
    }

    public void SetUI()
    {
        bool isCanPurchase = smEventCoinShopSystem.IsCanPurchase(coinShopData.id);
        button.interactable = isCanPurchase;

        ItemInfoDatabase itemInfoDatabase = DatabaseCenter.Get<ItemInfoDatabase>();
        string itemName = itemInfoDatabase.GetItemData(coinShopData.item_id).name;

        countText.text = itemName + string.Format("\n({0}/{1})", (coinShopData.count - smEventCoinShopSystem.GetPurchaseCount(coinShopData.id)), coinShopData.count.ToString());
    
        if (smEventCoinShopSystem.IsCostEnough(coinShopData.id))
        {
            costItemIcon.CountText.color = Color.white;
        }
        else
        {
            costItemIcon.CountText.color = Color.red;
        }

        dim.gameObject.SetActive(smEventCoinShopSystem.IsBuyCountEnough(coinShopData.id) == false);
    }

    public void OnClick()
    {
        string message = string.Format("[{0}]\n아이템을 구매하시겠습니까?", 
            DatabaseCenter.Get<ItemInfoDatabase>().GetItemData(coinShopData.item_id).name);
        popupAgent.ShowYesOrNo(message, () =>
        {
            List<ItemArgs> result = smEventCoinShopSystem.PurchaseItem(coinShopData.id);

            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(result);
            SetUI();
        }, () =>
        {
            // 취소 시 동작
        });
    }
}
