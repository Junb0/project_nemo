using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using UniRx;
public class OilmanShopPopup : MonoBehaviour
{
    public enum ShopType
    {
        Essential,
        Treasure,
        EquipmentUpgrade
    }

    private ShopType currentType;
    
    [SerializeField] private SequenceShopItem[] shopItems;
    [SerializeField] private Button[] tabs;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private Animator animator;

    [Inject] private ShopItemSystem shopItemSystem;
    public void Start()
    {
        SetShopType(ShopType.Essential);   

        for(int i = 0; i < tabs.Length; i++)
        {
            int index = i;
            tabs[i].onClick.AddListener(() => OnClickTab(index));
        }
        shopItemSystem.OnPurchaseShopItem.Subscribe(_ =>
        {
            SetShopType(currentType);
        }).AddTo(this);
    }

    public void SetShopType(ShopType type)
    {
        currentType = type;

        shopItems[(int)type].Refresh();

        for(int i = 0; i < tabs.Length; i++)
        {
            tabs[i].interactable = (i != (int)type);
        }

        messageText.text = GetMessage(type);

        ItemIconUI[] icons = shopItems[(int)type].GetShopItemButton().GetItemIconUIs();

        int activeCount = 0;
        for(int i = 0; i < icons.Length; i++)
        {
            if(icons[i].gameObject.activeSelf)
            {
                activeCount++;
            }
        }
        animator.SetTrigger("Appear"+activeCount);
    }

    public string GetMessage(ShopType type)
    {
        switch(type)
        {
            case ShopType.Essential:
                return "꼭 필요한 상품만 알짜배기로 준비했습니다!\n더 많은 동료, 더욱 강력한 장비와 함게 원정대를 꾸리세요!";
            case ShopType.Treasure:
                return "다양한 보물을 수집하고 원정대의 한계를 뛰어넘으세요!";
            case ShopType.EquipmentUpgrade:
                return "강대한 적에게 대항할 강력한 장비를 만들어보세요!";
            default:
                return "";
        }
    }

    public void OnClickTab(int index)
    {
        SetShopType((ShopType)index);
    }
}
