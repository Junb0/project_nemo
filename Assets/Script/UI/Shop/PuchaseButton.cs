using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Purchasing;
using Zenject;
using UnityEngine.UI;
using UniRx;
using BackEnd;

public class PuchaseButton : MonoBehaviour
{
    [System.Serializable]
    public class PackageSaveData
    {
        public int buyCount = 0;
    }
    [Inject] private PurchaseFactory purchaseFactory;
    [Inject] private IAPManager iAPManager;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private string productID;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private ItemIconUI[] itemIconUIs;
    [SerializeField] private TextMeshProUGUI efficiencyText;

    [SerializeField] private Image backgroundImage;
    [SerializeField] private Sprite[] backgroundSprites;

    [Header("NULLABLE")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI leftBuyCountText;
    
    public Subject<Unit> OnPurchaseSubject = new Subject<Unit>();

    private IAPProductInfo iAPProductInfo;
    private PackageSaveData packageSaveData;

    [SerializeField] private bool isInitStart = true;

    private void Awake()
    {
        if(titleText != null)
            titleText.text = "상품 준비중입니다.";
    }

    public void Start()
    {
        if(isInitStart)
        {
            SetProduct(productID);

            Clock.OnHourTick.Subscribe(_ =>
            {
                SetProduct(productID);
            }).AddTo(this);
        }
    }

    public void SetProduct(string productID)
    {
        this.productID = productID;
        packageSaveData = SaveDataManager.Instance.Get<PackageSaveData>(productID);

        Product product = iAPManager.GetProduct(productID);

        costText.text = "₩" + product.metadata.localizedPrice.ToString();
        iAPProductInfo = purchaseFactory.GetPurchase(productID);
        titleText.text = iAPProductInfo.package_name;
        if(efficiencyText != null)
            efficiencyText.text = iAPProductInfo.efficiency.ToString() +"% 효율!";
        List<ItemArgs> itemArgs = purchaseFactory.GetRewardItems(productID);
        if (itemArgs == null)
        {
            Debug.Log("No reward items found for product ID: " + productID);
            return;
        }

        if(backgroundImage != null)
        {
            int maxGrade = 0;
            ItemInfoDatabase itemInfoDatabase = DatabaseCenter.Get<ItemInfoDatabase>();
            foreach (var itemArg in itemArgs)
            {
                int rarity = itemInfoDatabase.GetRarity(itemArg.id);
                maxGrade = Mathf.Max(maxGrade, rarity);
            }

            if(maxGrade >= backgroundSprites.Length)
            {
                maxGrade = backgroundSprites.Length - 1;
            }
            backgroundImage.sprite = backgroundSprites[maxGrade];
        }

        for (int i = 0; i < itemIconUIs.Length; ++i)
        {
            if (i < itemArgs.Count)
            {
                itemIconUIs[i].gameObject.SetActive(true);
                itemIconUIs[i].SetItem(itemArgs[i]);
            }
            else
            {
                itemIconUIs[i].gameObject.SetActive(false);
            }
        }

        CheckButton();
    }

    public void CheckButton()
    {
        if(iAPProductInfo.buyLimit <= 0)
        {
            titleText.text = iAPProductInfo.package_name;
            return;
        }

        if(packageSaveData.buyCount >= iAPProductInfo.buyLimit)
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);
        titleText.text = iAPProductInfo.package_name + string.Format(" ({0}/{1})", packageSaveData.buyCount, iAPProductInfo.buyLimit);
    }

    public void OnClick()
    {
        List<ItemArgs> itemArgs = purchaseFactory.GetRewardItems(productID);
        
        if(itemArgs == null)
        {
            popupAgent.ShowMessage("상품 정보가 로드되지 않았습니다.");
            return;
        }
        if(itemArgs.Count == 0)
        {
            popupAgent.ShowMessage("상품 정보가 로드되지 않았습니다.");
            return;
        }
        
        iAPManager.BuyProduct(productID, (args) =>
        {
            OnClaim();
        },
        () =>
        {
        });
    }

    public void OnClaim()
    {
        // List<ItemArgs> itemArgs = purchaseFactory.GetRewardItems(productID);
        // ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        // itemsDB.AddItem(itemArgs);

        // packageSaveData.buyCount += 1;
        CheckButton();

        // SaveDataManager.Instance.Save();

        OnPurchaseSubject.OnNext(Unit.Default);

        // ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        // itemRewardPopup.SetReward(itemArgs);

        // LogRewardItem();
    }

    public void LogRewardItem()
    {
        List<ItemArgs> itemArgs = purchaseFactory.GetRewardItems(productID);
        if (itemArgs == null)
        {
            Debug.Log("No reward items found for product ID: " + productID);
            return;
        }

        Param param = new Param();
        foreach (var itemArg in itemArgs)
        {
            param.Add("item" + itemArg.id.ToString(), itemArg.value.ToString());
        }
        Backend.GameLog.InsertLogV2("iap_reward_p", param);
    }
}
