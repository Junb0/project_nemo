using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Zenject;

public class GuaidMissionPopupElement : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI missionText;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private ItemIconUI normalRewardIcon;
    [SerializeField] private ItemIconUI premiumRewardIcon;

    [SerializeField] private Button normalRewardButton;
    [SerializeField] private Button premiumRewardButton;

    [SerializeField] private GameObject rewardNormalClaimedObject;
    [SerializeField] private GameObject rewardPremiumClaimedObject;

    [SerializeField] private SlicedFilledImage progressBar;

    [SerializeField] private Button claimButton;
    [SerializeField] private Image clearedImage;

    [Inject] private PopupAgent popupAgent;

    private GuaidMissionSystem guaidMissionSystem;
    private GuaidMissionElement guaidMissionElement;
    private Mission mission;

    private CompositeDisposable disposables = new CompositeDisposable();
    public Subject<Unit> OnClaimNormalReward { get; } = new Subject<Unit>();

    public void Start()
    {
        normalRewardButton.onClick.AddListener(OnReward);
    }

    public void OnReward()
    {
        List<ItemArgs> rewards = this.mission.Claim();

        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(rewards);

        OnClaimNormalReward.OnNext(Unit.Default);

        SetButton();
    }

    public void SetData(GuaidMissionSystem guaidMissionSystem, GuaidMissionElement guaidMissionElement, Mission mission)
    {
        this.mission = mission;
        this.guaidMissionSystem = guaidMissionSystem;
        this.guaidMissionElement = guaidMissionElement;
        ItemInfoDatabase itemDB = DatabaseCenter.Get<ItemInfoDatabase>();

        missionText.text = mission.GetDescription();

        ItemArgs itemArgs = new ItemArgs(guaidMissionElement.item_id, guaidMissionElement.item_count);
        normalRewardIcon.SetItem(itemArgs);

        ItemArgs premiumItemData = new ItemArgs(guaidMissionElement.premium_item_id, guaidMissionElement.premium_item_count);
        premiumRewardIcon.SetItem(premiumItemData);

        SetButton();

        disposables.Clear();
        disposables.Add(
            mission.Progress
            .Subscribe(_ =>
            {
                progressText.text = mission.GetProgressString();
                SetButton();
            })
        );

        disposables.Add(guaidMissionSystem.OnClaimAll
            .Subscribe(_ => SetButton()));

        disposables.Add(guaidMissionSystem.OnBuyPremium
            .Subscribe(_ => SetButton()));
    }

    public void OnDestroy()
    {
        disposables.Clear();
    }

    public void SetButton()
    {
        // normalRewardButton.interactable = guaidMissionSystem.IsCanClaimRewardNormal(guaidMissionElement.id);
        // premiumRewardButton.interactable = guaidMissionSystem.IsCanClaimRewardPremium(guaidMissionElement.id);
        progressText.text = mission.GetProgressString();
        progressBar.fillAmount = (float)mission.Progress.Value / (float)mission.Objective;
        // rewardNormalClaimedObject.SetActive(guaidMissionSystem.IsClaimedRewardNormal(guaidMissionElement.id));
        // rewardPremiumClaimedObject.SetActive(guaidMissionSystem.IsClaimedRewardPremium(guaidMissionElement.id));

        claimButton.interactable = this.mission.IsRewardsClaimable;
        clearedImage.gameObject.SetActive(this.mission.IsRewardsClaimed);
    }
}
