using TMPro;
using UnityEngine;
using Zenject;
using UnityEngine.Purchasing;
using UnityEngine.UI;
public class PassPopup_V2 : MonoBehaviour
{
    [SerializeField] private PassNodeList passNodeList;
    [SerializeField] private TextMeshProUGUI priceText;

    [SerializeField] private GameObject claimedImage;

    [SerializeField] private Button purchaseButton; 

    [Inject] private IAPManager iAPManager;

    private string nowProductID;

    public void Start()
    {
    
    }


    public void OnClickPremiumPass()
    {
        iAPManager.BuyProduct(nowProductID, (args) =>
        {
            // _levelPassSystem.BuyPass(LevelPassSystem.PassType.stage);
            // SaveDataManager.Instance.Save();
            claimedImage.gameObject.SetActive(true);
            purchaseButton.interactable = false;
        },
        () =>
        {
            // Handle failure
        });
    }

    public void SetProduct(string productId, Pass pass)
    {
        passNodeList.SetPass(pass);
        Product product = iAPManager.GetProduct(productId);
        priceText.text = "₩" + product.metadata.localizedPrice.ToString();
    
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
