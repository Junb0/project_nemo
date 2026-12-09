using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class EventCoinShopPopup_V2 : MonoBehaviour
{
    [System.Serializable]
    public class CoinShopPage
    {
        public string pageName;
        public int coinShopGroupId;
    }

    [SerializeField] private Button[] tabButtons;
    [SerializeField] private ShopItemButton[] shopItemButtons;
    [SerializeField] private CoinShopPage[] coinShopPages;

    [Inject] private ShopItemSystem shopItemSystem;

    public void Start()
    {
        for (int i = 0; i < tabButtons.Length; i++)
        {
            int index = i; // Capture the current value of i for the lambda
            tabButtons[i].onClick.AddListener(() => SetUI(index));
        }

        SetUI(0); // Initialize with the first page
    }

    public void SetUI(int pageIndex)
    {
        if (pageIndex < 0 || pageIndex >= tabButtons.Length) return;

        for (int i = 0; i < tabButtons.Length; i++)
        {
            tabButtons[i].interactable = i != pageIndex;
        }

        if (pageIndex < 0 || pageIndex >= coinShopPages.Length) return;
        var selectedPage = coinShopPages[pageIndex];
        var shopItems = shopItemSystem.GetShopItemsByGroupId(selectedPage.coinShopGroupId);
        for (int i = 0; i < shopItemButtons.Length; i++)
        {
            if (i < shopItems.Count)
            {
                shopItemButtons[i].SetShopItemId(shopItems[i].productId);
                shopItemButtons[i].gameObject.SetActive(true);
            }
            else
            {
                shopItemButtons[i].gameObject.SetActive(false);
            }
        }
    }
}
