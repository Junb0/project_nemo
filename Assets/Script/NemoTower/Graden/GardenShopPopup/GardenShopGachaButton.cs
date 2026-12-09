using BigNumber;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using UniRx;

public class GardenShopGachaButton : MonoBehaviour
{
    [SerializeField] private Button gachaButton;
    [Inject] private PopupAgent popupAgent;
    [Inject] private GardenShopSystem gardenShopSystem;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private GameObject lockObject;
    [SerializeField] private TextMeshProUGUI gachaCountText;

    private int gachaCount = 1;

    public void Start()
    {
        GardenGachaDatabase gardenGachaDatabase = DatabaseCenter.Get<GardenGachaDatabase>();
        ItemArgs cost = gardenGachaDatabase.GetCost();
        costText.text = BigIntegerManager.GetUnitAlphabet(cost.value);

        SetLockUI();

        gardenShopSystem.OnLevelUp.Subscribe(_ =>
        {
            SetLockUI();
        }).AddTo(this);

        SetMaxCount();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.OnChangedItemValue.Subscribe(_ =>
        {
            SetMaxCount();
        }).AddTo(this);
    }

    public void SetMaxCount()
    {
        gachaCount = DatabaseCenter.Get<GardenGachaDatabase>().CanGachaCount();
        gachaCountText.text = gachaCount.ToString();
        ItemArgs cost = DatabaseCenter.Get<GardenGachaDatabase>().GetCost(gachaCount);
        costText.text = BigIntegerManager.GetUnitAlphabet(cost.value);

        bool isCostEnough = DatabaseCenter.Get<GardenGachaDatabase>().CanDoGacha(gachaCount);

        gachaButton.interactable = isCostEnough && IsOtherAllFullUpgrade();
    }

    public bool IsOtherAllFullUpgrade()
    {
        bool isFullUpgrade = gardenShopSystem.IsAllMaxLevel();
        return isFullUpgrade;
    }

    public void SetLockUI()
    {
        bool isFullUpgrade = IsOtherAllFullUpgrade();
        lockObject.SetActive(!isFullUpgrade);
        gachaButton.interactable = isFullUpgrade;
    }

    public void OnClick()
    {
        popupAgent.ShowYesOrNo("비밀열매를 구매하시겠습니까?", DoGacha, null);
    }

    public void DoGacha()
    {
        GardenGachaDatabase gardenGachaDatabase = DatabaseCenter.Get<GardenGachaDatabase>();
        if (!gardenGachaDatabase.CanDoGacha(gachaCount))
        {
            // popupAgent.("Not enough currency to do gacha.");
            return;
        }
    
        var results = gardenGachaDatabase.DoGacha(gachaCount);
        if (results != null)
        {
            BackEndSaveWaiter.Instance.WaitCall(() =>
            {
                ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
                itemRewardPopup.SetReward(results);
            });
        
            SaveDataManager.Instance.SaveImmediately();
        }
        else
        {
            // popupAgent.ShowPopup("Failed to do gacha.");
        }
    }
}
