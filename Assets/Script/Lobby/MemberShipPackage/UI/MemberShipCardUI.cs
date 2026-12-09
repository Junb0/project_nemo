using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using TMPro;
using UnityEngine.Purchasing;
using UniRx;
using UnityEngine.UI;
using BackEnd;

public class MemberShipCardUI : MonoBehaviour
{
    [SerializeField] private MemberShipType memeberShipType;
    [SerializeField] private GameObject exturnalPurchaseBubble;
    [SerializeField] private GameObject activateRewardBubble;
    [SerializeField] private string productID;
    [SerializeField] private TextMeshProUGUI leftTimeText;
    [SerializeField] private ItemIconUI[] dailyRewardIcons;
    [SerializeField] private ItemIconUI[] activateRewardIcons; 
    [SerializeField] private Button dailyClaimButton;

    [Header("BuyButton")]
    [SerializeField] private Button buyProductButton;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private GameObject rubyCostObject;
    [SerializeField] private TextMeshProUGUI rubyCostText;

    [Header("NULLABLe")]
    [SerializeField] private GameObject buyPermanentObject;

    private MemberShip targetMemberShip;

    [Inject] private MemberShipSystem memberShipSystem;
    [Inject] private PurchaseFactory purchaseFactory;
    [Inject] private IAPManager iAPManager;
    [Inject] private PopupAgent popupAgent;

    public void Start()
    {
        targetMemberShip = memberShipSystem.GetMemberShip(memeberShipType);

        SetCostButton();

        List<ItemArgs> itemArgs = targetMemberShip.MemberShipData.dayRewards;

        for (int i = 0; i < dailyRewardIcons.Length; ++i)
        {
            if (i < itemArgs.Count)
            {
                dailyRewardIcons[i].gameObject.SetActive(true);
                dailyRewardIcons[i].SetItem(itemArgs[i]);
            }
            else
            {
                dailyRewardIcons[i].gameObject.SetActive(false);
            }
        }

        for(int i = 0; i < activateRewardIcons.Length; ++i)
        {
            if (i < targetMemberShip.MemberShipData.activateRewards.Count)
            {
                activateRewardIcons[i].gameObject.SetActive(true);
                activateRewardIcons[i].SetItem(targetMemberShip.MemberShipData.activateRewards[i]);
            }
            else
            {
                activateRewardIcons[i].gameObject.SetActive(false);
            }
        }

        targetMemberShip.OnClaimDailyReward.Subscribe(_ =>
        {
            RestoreButton();
        }).AddTo(this);

        RestoreButton();
    }

    public void SetCostButton()
    {
        if(targetMemberShip.MemberShipData.isRuby)
        {
            rubyCostObject.gameObject.SetActive(true);
            rubyCostText.text = targetMemberShip.MemberShipData.rubyPrice.value.ToString();
            costText.gameObject.SetActive(false);
        }
        else
        {
            rubyCostObject.gameObject.SetActive(false);
            Product product = iAPManager.GetProduct(productID);

            costText.text = "₩" + product.metadata.localizedPrice.ToString();
            costText.gameObject.SetActive(true);
        }
    }

    public void Update()
    {
        if (targetMemberShip.IsActive())
        {
            if(targetMemberShip.MemberShipData.isPermanent)
            {
                leftTimeText.text = "영구적용";
                exturnalPurchaseBubble.SetActive(false);
                buyProductButton.gameObject.SetActive(false);
                activateRewardBubble.SetActive(false);
                return;
            }

            System.DateTime endTime = targetMemberShip.GetEndTime();
            System.TimeSpan timeLeft = endTime - BackEndManager.Instance.GetCurrentServerTime();
            if (timeLeft.TotalSeconds > 0)
            {
                leftTimeText.text = "D-" + ((int)timeLeft.TotalDays).ToString();
            }
            else
            {
                leftTimeText.text = "D-0";
            }
            exturnalPurchaseBubble.SetActive(true);
        }
        else
        {
            leftTimeText.text = "비활성화";
            exturnalPurchaseBubble.SetActive(false);
        }   
    }

    public void OnClick()
    {
        if(targetMemberShip.MemberShipData.isRuby)
        {
            ItemArgs cost = targetMemberShip.MemberShipData.rubyPrice;
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();

            if(cost.value > itemsDB.GetItem(cost.id).value)
            {
                int rubyDeficit = (int)cost.value - (int)itemsDB.GetItem(cost.id).value;
                popupAgent.PushPopup("Popup/RubyPastPurchasePopup").GetComponent<RubyPastPurchasePopup>().OpenPopup(rubyDeficit);
                return;
            }

            popupAgent.ShowYesOrNo($"루비 {cost.value}개를 사용하여 멤버쉽을 구매하시겠습니까?", () =>
            {
                itemsDB.AddItem(cost.id, -cost.value);

                targetMemberShip.ActiveMemberShip(30);
                SaveDataManager.Instance.SaveImmediately();

                Param param = new Param();
                param.Add("product_id", productID);
                Backend.GameLog.InsertLogV2("membership_ruby_purchase", param);
            }, () => {});

        }
        else
        {
            iAPManager.BuyProduct(productID, (args) =>
            {
                RestoreButton();
                // List<ItemArgs> itemArgs = OnActive();

                // if(itemArgs.Count > 0)
                // {
                //     ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                //     itemRewardPopup.SetReward(itemArgs);
                // }

                LogRewardItem();
            },
            () =>
            {
            });
        }
    }
    public void LogRewardItem()
    {
        Param param = new Param();
        param.Add("product_id", productID);
        Backend.GameLog.InsertLogV2("iap_reward_m", param);
    }

    // public List<ItemArgs> OnActive()
    // {
    //     List<ItemArgs> activateReward = targetMemberShip.ActiveMemberShip(30);
    //     RestoreButton();

    //     return activateReward;
    // }

    public void RestoreButton()
    {
        dailyClaimButton.gameObject.SetActive(targetMemberShip.IsActive() && !targetMemberShip.IsClaimedDailyReward());

        if(buyPermanentObject != null)
        {
            buyPermanentObject.SetActive(targetMemberShip.IsActive() && targetMemberShip.MemberShipData.isPermanent);
        }
    }

    public void OnClaimDaily()
    {
        if (targetMemberShip.IsClaimedDailyReward())
        {
            popupAgent.ShowMessage("이미 보상을 받았습니다.");
            return;
        }

        List<ItemArgs> itemArgs = targetMemberShip.ClaimDailyReward();
        if (itemArgs == null || itemArgs.Count == 0)
        {
            popupAgent.ShowMessage("오늘의 보상을 받을 수 없습니다.");
            return;
        }

        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(itemArgs);

        RestoreButton();
    }
}
