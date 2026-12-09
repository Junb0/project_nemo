using UnityEngine;
using Zenject;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using UniRx;
public class GuaidMissionPopup : MonoBehaviour
{
    [Inject] private GuaidMissionSystem guaidMissionSystem;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private Button claimAllButton;
    [SerializeField] private Button buyIAPButton;
    [SerializeField] public GuaidMissionPopupElement[] guaidMissionPopupElements;

    [SerializeField] private GuaidMissionDayButton[] daysButtons;

    [SerializeField] private ItemIconUI dayAllClearRewardIcon;
    [SerializeField] private Button dayAllClearRewardButton;

    [SerializeField] private GameObject dayProgressObject;
    [SerializeField] private SlicedFilledImage dayProgressBar;
    [SerializeField] private TextMeshProUGUI dayProgressText;
    [SerializeField] private SlicedFilledImage totalProgressBar;
    [SerializeField] private TextMeshProUGUI totalProgressText;
    [SerializeField] private ItemIconUI totalRewardIcon;
    [SerializeField] private Button totalRewardButton;

    private int currentDay = 1;

    private bool isInit = false;

    public void Start()
    {
        ShowDay(1);

        claimAllButton.interactable = guaidMissionSystem.IsCanAnyRewards();

        claimAllButton.onClick.AddListener(OnClaimAll);
        buyIAPButton.onClick.AddListener(OnClickBuyIAP);
        buyIAPButton.interactable = !guaidMissionSystem.IsActivePriemium();

        dayAllClearRewardButton.onClick.AddListener(OnClaimDayAllClearReward);

        // var product = IAPManager.Instance.GetProduct("guaid_mission_premium");
        // priceText.text = product.metadata.localizedPriceString;

        for(int i = 0; i < daysButtons.Length; i++)
        {
            int day = i + 1;
            daysButtons[i].Button.onClick.AddListener(() => { ShowDay(day); });
            daysButtons[i].SetDay(day);
            daysButtons[i].SetLock(!guaidMissionSystem.IsUnlockDay(day));
        }

        guaidMissionPopupElements.Select(x => x.OnClaimNormalReward).Merge().Subscribe(_ =>
        {
            SetProgressUI();    
            SetDayProgressUI();
        }).AddTo(this);

        SetProgressUI();
        SetDayProgressUI();

        totalRewardButton.onClick.AddListener(OnClaimTotalReward);

        isInit = true;
    }

    public void ShowDay(int day)
    {
        currentDay = day;
        GuaidMissionElement[] days = guaidMissionSystem.GetDayMissions(day);

        for (int i = 0; i < guaidMissionPopupElements.Length; i++)
        {
            if (days.Length <= i)
            {
                guaidMissionPopupElements[i].gameObject.SetActive(false);
                continue;
            }

            GuaidMissionElement element = days[i];
            guaidMissionPopupElements[i].gameObject.SetActive(true);
            Mission mission = guaidMissionSystem.GetMission(day, element.id);
            guaidMissionPopupElements[i].SetData(guaidMissionSystem, element, mission);
        } 
        SetDayRewardUI(day);

        for(int i = 0; i < daysButtons.Length; i++)
        {
            daysButtons[i].SetInteractable(i + 1 != day);
        }
    
        SetDayProgressUI();
    }

    public void OnEnable()
    {
        if(guaidMissionSystem == null)
        {
            return;
        }
        if(!isInit)
        {
            return;
        }
        claimAllButton.interactable = guaidMissionSystem.IsCanAnyRewards();

        
        ShowDay(1);
        for(int i = 0; i < daysButtons.Length; i++)
        {
            daysButtons[i].SetInteractable(i + 1 != this.currentDay);
        }
    }

    public void OnClaimAll()
    {
        // List<ItemArgs> rewardItems = guaidMissionSystem.ClaimAll();
        // ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        // itemRewardPopup.SetReward(rewardItems);
    }


    public void OnClaimDayAllClearReward()
    {
        ItemArgs rewardItem = guaidMissionSystem.ClaimDayAllClearReward(currentDay);
        List<ItemArgs> rewardItems = new List<ItemArgs>();
        rewardItems.Add(rewardItem);

        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(rewardItems);

        SetDayProgressUI();
        SetProgressUI();
    }

    public void OnClickBuyIAP()
    {
        IAPManager.Instance.BuyProduct("guaid_mission_premium", (_) => { buyIAPButton.interactable = false; }, null);
    }

    public void SetDayRewardUI(int day)
    {
        ItemArgs itemArgs = guaidMissionSystem.GetDayAllClearReward(day);
        dayAllClearRewardIcon.SetItem(itemArgs);
    }

    public void SetProgressUI()
    {
        int rewardedDayCount = guaidMissionSystem.GetRewardedDayCount();
        int totalDayCount = 14;

        totalProgressBar.fillAmount = (float)rewardedDayCount / (float)totalDayCount;
        totalProgressText.text = $"{rewardedDayCount}/{totalDayCount}";

        totalRewardButton.interactable = guaidMissionSystem.IsCanReciveTotalReward();

        totalRewardIcon.SetItem(guaidMissionSystem.GetTotalClearItem());

    }

    public void SetDayProgressUI()
    {
        bool isAllClear = guaidMissionSystem.IsAllClearDayMissions(currentDay);
        dayAllClearRewardButton.interactable = guaidMissionSystem.IsCanClaimDayReward(currentDay);
        dayAllClearRewardButton.gameObject.SetActive(isAllClear);
        dayProgressObject.SetActive(!isAllClear);
        
        int nowProgress = guaidMissionSystem.GetCompletedDayMissionCount(currentDay);
        int totalProgress = guaidMissionSystem.GetDayMissionCount(currentDay);
        dayProgressText.text = $"{nowProgress}/{totalProgress}";
        dayProgressBar.fillAmount = (float)nowProgress / (float)totalProgress;
    }

    public void OnClaimTotalReward()
    {
        ItemArgs rewardItem = guaidMissionSystem.OnReciveTotalReward();
        List<ItemArgs> rewardItems = new List<ItemArgs>();
        rewardItems.Add(rewardItem);

        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(rewardItems);

        SetProgressUI();

    }
}
