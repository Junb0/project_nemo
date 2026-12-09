using TMPro;
using UnityEngine;
using Zenject;
using UnityEngine.Purchasing;
using UnityEngine.UI;
public class PassPopup : MonoBehaviour
{
    [SerializeField] private PassNodeList passNodeList;
    [Inject] private LevelPassSystem _levelPassSystem;
    [Inject] private IAPManager iAPManager;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private string stagePassPurchaseID = "stage_pass";
    [SerializeField] private string world2PassPurchaseID = "stage_pass_world2";
    [SerializeField] private TextMeshProUGUI priceText;

    [SerializeField] private GameObject claimedImage;

    [SerializeField] private Button purchaseButton;
    [SerializeField] private Button rubyPurchaseButton;
    [SerializeField] private TextMeshProUGUI rubyPriceText;
    [SerializeField] private ItemIconUI rubyIcon; 

    [SerializeField] private Button world1Button;
    [SerializeField] private Button world2Button;
    [SerializeField] private Button world3Button;
    [SerializeField] private Button world4Button;

    private string nowProductID;

    public void Start()
    {
        OnClickWorld1();

        world1Button.onClick.AddListener(OnClickWorld1);
        world2Button.onClick.AddListener(OnClickWorld2);
        world3Button.onClick.AddListener(OnClickWorld3);
        world4Button.onClick.AddListener(OnClickWorld4);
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

    public void OnClickWorld3Pass()
    {
        ItemArgs deficit = _levelPassSystem.GetGetDeficientCostWorld3();
        if(_levelPassSystem.IsCanPurchaseWorld3Pass())
        {
            popupAgent.ShowYesOrNo("월드3 패스를 구매하시겠습니까?", () =>
            {
                _levelPassSystem.PurchaseWorld3Pass();
                rubyPurchaseButton.gameObject.SetActive(false);
            }, null);
        }
        else if(deficit.value > 0)
        {
            popupAgent.PushPopup("Popup/RubyPastPurchasePopup").GetComponent<RubyPastPurchasePopup>().OpenPopup((int)deficit.value);
            // popupAgent.ShowYesOrNo("루비가 부족합니다.", null, null).SetNoButtonActive(false);
        }
    }

    public void OnClickWorld4Pass()
    {
        ItemArgs deficit = _levelPassSystem.GetGetDeficientCostWorld4();
        if(_levelPassSystem.IsCanPurchaseWorld4Pass())
        {
            popupAgent.ShowYesOrNo("월드4 패스를 구매하시겠습니까?", () =>
            {
                _levelPassSystem.PurchaseWorld4Pass();
                rubyPurchaseButton.gameObject.SetActive(false);
            }, null);
        }
        else if(deficit.value > 0)
        {
            popupAgent.PushPopup("Popup/RubyPastPurchasePopup").GetComponent<RubyPastPurchasePopup>().OpenPopup((int)deficit.value);
        }
    }

    public void SetProduct(string productId, Pass pass)
    {
        if(productId == "world3")
        {
            productId = "stage_pass_world3";
            purchaseButton.gameObject.SetActive(false);
            rubyPurchaseButton.gameObject.SetActive(true);
            rubyPurchaseButton.interactable = !pass.IsAdvancedActivated;
            ItemArgs cost = _levelPassSystem.GetWorld3PassCost();
            rubyPriceText.text = cost.value.ToString("N0");
            rubyIcon.SetItem(cost);
        }
        else if(productId == "world4")
        {
            productId = "stage_pass_world4";
            purchaseButton.gameObject.SetActive(false);
            rubyPurchaseButton.gameObject.SetActive(true);
            rubyPurchaseButton.interactable = !pass.IsAdvancedActivated;
            ItemArgs cost = _levelPassSystem.GetWorld4PassCost();
            rubyPriceText.text = cost.value.ToString("N0");
            rubyIcon.SetItem(cost);
        }
        else
        {
            purchaseButton.gameObject.SetActive(true);
            rubyPurchaseButton.gameObject.SetActive(false);
            Product product = iAPManager.GetProduct(productId);
            if(product == null)
            {
                Debug.LogError($"Product with ID {productId} not found.");
                return;
            }
            priceText.text = "₩" + product.metadata.localizedPrice.ToString();
        
            purchaseButton.interactable = !pass.IsAdvancedActivated;

            nowProductID = productId;
        }
        claimedImage.gameObject.SetActive(pass.IsAdvancedActivated);
    }

    public void OnClickWorld1()
    {
        passNodeList.SetPass(_levelPassSystem.CurrentPass);
        world1Button.interactable = false;
        world2Button.interactable = true;
        world3Button.interactable = true;
        world4Button.interactable = true;

        SetProduct(stagePassPurchaseID, _levelPassSystem.CurrentPass);
    }

    public void OnClickWorld2()
    {
        passNodeList.SetPass(_levelPassSystem.World2Pass);
        world1Button.interactable = true;
        world2Button.interactable = false;
        world3Button.interactable = true;
        world4Button.interactable = true;

        SetProduct(world2PassPurchaseID, _levelPassSystem.World2Pass);
    }

    public void OnClickWorld3()
    {
        passNodeList.SetPass(_levelPassSystem.World3Pass);
        world1Button.interactable = true;
        world2Button.interactable = true;
        world3Button.interactable = false;
        world4Button.interactable = true;

        rubyPurchaseButton.onClick.RemoveAllListeners();
        rubyPurchaseButton.onClick.AddListener(OnClickWorld3Pass);
        SetProduct("world3", _levelPassSystem.World3Pass);
    }

    public void OnClickWorld4()
    {
        passNodeList.SetPass(_levelPassSystem.World4Pass);
        world1Button.interactable = true;
        world2Button.interactable = true;
        world3Button.interactable = true;
        world4Button.interactable = false;

        rubyPurchaseButton.onClick.RemoveAllListeners();
        rubyPurchaseButton.onClick.AddListener(OnClickWorld4Pass);
        SetProduct("world4", _levelPassSystem.World4Pass);
    }
}
