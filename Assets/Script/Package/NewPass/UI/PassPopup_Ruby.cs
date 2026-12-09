using TMPro;
using UnityEngine;
using Zenject;
using UnityEngine.Purchasing;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Numerics;
public class PassPopup_Ruby : MonoBehaviour
{
    [SerializeField] private PassNodeList passNodeList;
    [SerializeField] private TextMeshProUGUI priceText;

    [SerializeField] private GameObject claimedImage;

    [SerializeField] private Button purchaseButton; 
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private ItemIconUI rubyIconUI;

    private IRubyPassSystem iRubbyPassSystem;

    private string nowProductID;

    public void Start()
    {
        ItemArgs cost = iRubbyPassSystem.GetActiveCost();
        priceText.text = cost.value.ToString("N0");
        rubyIconUI.SetItem(cost);
    }


    public void OnClickPremiumPass()
    {
        ItemArgs cost = iRubbyPassSystem.GetActiveCost();
        popupAgent.ShowYesOrNo(cost.value.ToString("N0") + " 루비를 사용하여\n프리미엄 패스를 구매하시겠습니까?", () =>
        {
            if(iRubbyPassSystem.IsCostEnoughForPass())
            {
                List<ItemArgs> itemArgs = iRubbyPassSystem.OnPurchasePass();
                claimedImage.gameObject.SetActive(true);
                purchaseButton.interactable = false;
            }
            else
            {
                int rubyDeficit = 0;
                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                BigInteger currentAmount = itemsDB.GetItem(cost.id).value;
                if(currentAmount < cost.value)
                {
                    rubyDeficit = (int)(cost.value - currentAmount);
                }

                popupAgent.PushPopup("Popup/RubyPastPurchasePopup").GetComponent<RubyPastPurchasePopup>().OpenPopup(rubyDeficit);
            }
        }, null);
    }

    public void SetProduct(string productId, Pass pass, IRubyPassSystem rubyPassSystem)
    {
        iRubbyPassSystem = rubyPassSystem;
        passNodeList.SetPass(pass);
        // Product product = iAPManager.GetProduct(productId);
        // priceText.text = "₩" + product.metadata.localizedPrice.ToString();
    
        claimedImage.gameObject.SetActive(pass.IsAdvancedActivated);
        purchaseButton.interactable = !pass.IsAdvancedActivated;

        nowProductID = productId;
    }

    // public void OnClickWorld1()
    // {
    //     world1Button.interactable = false;
    //     world2Button.interactable = true;

    //     SetProduct(stagePassPurchaseID, _levelPassSystem.CurrentPass);
    // }

    // public void OnClickWorld2()
    // {
    //     passNodeList.SetPass(_levelPassSystem.World2Pass);
    //     world1Button.interactable = true;
    //     world2Button.interactable = false;

    //     SetProduct(world2PassPurchaseID, _levelPassSystem.World2Pass);
    // }
}
