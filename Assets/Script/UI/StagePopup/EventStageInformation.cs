using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using Zenject;
using UnityEngine.UI;
using UniRx;

public class EventStageInformation : MonoBehaviour
{
    [Header("Stage DiffiCulty")]
    [SerializeField] private TextMeshProUGUI difficultyText;
    [SerializeField] private TextMeshProUGUI bonusText;
    [SerializeField] private TextMeshProUGUI requireStageText;
    [SerializeField] private Sprite[] difficultyBackgroundSprites;
    [SerializeField] private Image difficultyBackgroundImage;
    [SerializeField] private Button addDifficultyButton;
    [SerializeField] private Button removeDifficultyButton;

    private StageInfoDatabase.StageInfo stageInfo;
    [Inject] private PopupAgent popupAgent;
    [Inject] private SceneLoadingSystem sceneLoadingSystem;

    [Header("Stage Text")]
    [SerializeField] private ItemIconUI useItem;
    [SerializeField] private TextMeshProUGUI stageCostText;

    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI rankText;

    [SerializeField] private Button startButton;
    public Button StartButton
    {
        get { return startButton; }
    }

    [SerializeField] private Button skipButton;
    [SerializeField] private ItemIconUI rewardItemIcon;

    [Inject(Id = "1")] private SummerEventSystem summerEventSystem;
    private SMEventStageRankSystem smEventStageRankSystem;

    [Inject] private OutGameEventSystem outGameEventSystem;

    [SerializeField] private SMEventRankRewardElement rewardElement;
    
    private int difficultyIndex = 0;
    private static int MAX_DIFFICULTY = 1;


    private string infoString;

    public void Start()
    {
        addDifficultyButton.onClick.AddListener(OnAddDifficulty);
        removeDifficultyButton.onClick.AddListener(OnRemoveDifficulty);
        startButton.onClick.AddListener(PlayStage);
        skipButton.onClick.AddListener(PlaySkipStage);

        Initialize();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.OnChangedItemValue
            .Where(id => id == 103 || id == 12)
            .Subscribe(_ =>
            {
                SetDifficulty(difficultyIndex);
            })
            .AddTo(this);
    }

    [Inject]
    public void Inject()
    {
        smEventStageRankSystem = summerEventSystem.StageRankSystem;
        ShowMyRank();

        smEventStageRankSystem.OnRankDataLoad.Subscribe(_ =>
        {
            ShowMyRank();
        }).AddTo(this);
    }

    public void Initialize()
    {

        HashSet<int> waveUnits = new HashSet<int>();
        StageInfoDatabase stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>();
        StageDB stageDB = DatabaseCenter.Get<StageDB>();


        startButton.interactable = IsCanEnterStage();
        SetDifficulty(difficultyIndex);

    }

    public void SetDifficulty(int difficultyIndex)
    {
        ItemArgs enterCost = GetEnterCost();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger useItemValue = itemsDB.GetItem(enterCost.id).value;
        useItem.SetItem(enterCost.id, useItemValue);
        this.difficultyIndex = difficultyIndex;
        difficultyBackgroundImage.sprite = difficultyBackgroundSprites[difficultyIndex];

        difficultyText.text = GetMissionDifficultyName(difficultyIndex + 1);
        bonusText.text = string.Format("점수 보너스 : {0}%", GetBonusCount(difficultyIndex + 1));
        addDifficultyButton.gameObject.SetActive(difficultyIndex < MAX_DIFFICULTY - 1);
        removeDifficultyButton.gameObject.SetActive(difficultyIndex > 0);

        rewardItemIcon.SetItem(GetReward(difficultyIndex + 1));
        requireStageText.text = string.Format("권장 클리어 스테이지\n1-{0}", GetRequireStage(difficultyIndex + 1));
        skipButton.interactable = IsCanEnterStage() && summerEventSystem.StageSystem.IsCleared(difficultyIndex + 1);
        stageCostText.text = string.Format("{0}/{1}", useItemValue, enterCost.value);
    }

    private string GetMissionDifficultyName(int index)
    {
        switch (index)
        {
            case 1:
                return "쉬움";
            case 2:
                return "보통";
            case 3:
                return "어려움";
            case 4:
                return "매우 어려움";
            default:
                return "";
        }
    }

    private int GetRequireStage(int index)
    {
        switch (index)
        {
            case 1:
                return 10;
            case 2:
                return 30;
            case 3:
                return 50;
            case 4:
                return 80;
            default:
                return 0;
        }
    }

    private int GetBonusCount(int index)
    {
        switch (index)
        {
            case 1:
                return 150;
            case 2:
                return 120;
            case 3:
                return 135;
            case 4:
                return 150;
            default:
                return 0;
        }
    }

    private ItemArgs GetReward(int index)
    {
        switch (index)
        {
            case 1:
                return new ItemArgs(101, 150);
            case 2:
                return new ItemArgs(101, 120);
            case 3:
                return new ItemArgs(101, 135);
            case 4:
                return new ItemArgs(101, 150);
            default:
                return new ItemArgs(0, 0);
        }
    }

    public void OnAddDifficulty()
    {
        if (difficultyIndex < MAX_DIFFICULTY - 1)
        {
            difficultyIndex++;
            SetDifficulty(difficultyIndex);
        }
    }

    public void OnRemoveDifficulty()
    {
        if (difficultyIndex > 0)
        {
            difficultyIndex--;
            SetDifficulty(difficultyIndex);
        }
    }

    public void OnClickAutoEquipment()
    {
        UnityAction yes = () =>
        {
            UserEquipmentDB userEquipmentDB = DatabaseCenter.Get<UserEquipmentDB>();
            userEquipmentDB.AutoDeckEquip();
        };
        popupAgent.ShowYesOrNo("자동으로 장비를 장착합니다.\n기존에 장착하고 있던 장비가 있다면 해제됩니다.", yes, null);
    }

    public void PlayStage()
    {
        if(outGameEventSystem.IsEventActive(1) == false)
        {
            popupAgent.ShowMessage("이벤트가 종료되었습니다.");
            return;
        }

        OnPlayStage();
    }

    public ItemArgs GetEnterCost()
    {
        return new ItemArgs(0, 0);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger useItemValue = itemsDB.GetItem(103).value;

        if (useItemValue > 0)
        {
            return new ItemArgs(103, 1); // Use one item for stage play
        }
        else
        {
            return new ItemArgs(12, 450);
        }
    }

    public bool IsCanEnterStage()
    {
        ItemArgs enterCost = GetEnterCost();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger itemValue = itemsDB.GetItem(enterCost.id).value;
        return itemValue >= enterCost.value;
    }

    public void UseCost()
    {
        ItemArgs enterCost = GetEnterCost();
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.AddItem(enterCost.id, -enterCost.value); // Use the item for stage play
    }

    public void OnPlayStage()
    {
        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        if(userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType()).nemoPosition.Count == 0)
        {
            popupAgent.ShowMessage("편성된 네모가 없습니다.");
            return;
        }
        if (!IsCanEnterStage())
        {
            return;
        }

        ItemArgs enterCost = GetEnterCost();

        if(enterCost.id == 12)
        {
            popupAgent.ShowYesOrNo(
                string.Format("다이아 {0}개를 사용하고 입장하시겠습니까?", enterCost.value),
                () =>
                {
                    EnterStage();
                },
                () =>
                {
                    // Do nothing on cancel
                });
        }
        else
        {
            EnterStage();
        }

    }

    public void EnterStage()
    {
        UseCost();
        NormalStageSystem.STAGE_KEY = 1000 + "-" + 51;
        NormalStageSystem.STAGE_TYPE = StageType.STAGE;
        NormalStageSystem.stageInfo.isHardMode = false;
        infoString = NormalStageSystem.STAGE_KEY;
        StageFlowController.SetStageKey(infoString, 1000, 51, infoString, new StageFlowData()
        {
            stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>(),
            targetStageDB = DatabaseCenter.Get<StageDB>()
        });
        sceneLoadingSystem.StartLoad(2, 3);
    }

    
    public void PlaySkipStage()
    {
        BigInteger stamina = DatabaseCenter.Get<ItemsDB>().GetItem(16).value;

        UserDeckDB userDeckDB = DatabaseCenter.Get<UserDeckDB>();
        if (userDeckDB.GetDeckData(userDeckDB.GetCurrentStageDeckType()).nemoPosition.Count == 0)
        {
            popupAgent.ShowMessage("편성된 네모가 없습니다.");
            return;
        }
        StageDB stageDB = DatabaseCenter.Get<StageDB>();

        if (IsCanEnterStage())
        {

        }
        else
        {
            return;
        }

        string infoText = "스테이지를 즉시 완료하여 보상을 받습니다.";

        ItemArgs enterCost = GetEnterCost();
        if (enterCost.id == 12)
        {
            infoText = string.Format("다이아 {0}개를 사용하고 스테이지를 즉시 완료합니다.", enterCost.value);
        }

         popupAgent.ShowYesOrNo(
                infoText,
                () =>
                {
                    UseCost();
                    ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                    ItemArgs itemArgs = GetReward(difficultyIndex + 1);
                    itemsDB.AddItem(itemArgs.id, itemArgs.value);
                    ItemRewardPopup itemRewardPopup;
                    itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();

                    itemRewardPopup.SetReward(new List<ItemArgs> { itemArgs });

                    EventBroadcaster.Broadcast(new FlowDot.Events.MissionEvent(MissionType.Clear_event_stage, 1, difficultyIndex + 1));
                },
                () =>
                {
                    // Do nothing on cancel
                });
    }

    public void OpenRank()
    {
        popupAgent.PushPopup("Popup/EventRank");
    }
    public void ShowMyRank()
    {

        RankDB.RankData rankData = smEventStageRankSystem.GetMyRankData();

        long score = rankData.score;
        int stage = (int)(score / 10000000000);


        scoreText.text = string.Format("점수 : {0}", score);
        rankText.text = string.Format("랭크 : {0}", rankData.rank);

        if(score == 0)
        {
            rewardElement.Init(
                "랭크 보상",
                new List<ItemArgs> {}, // 다이아 300개, 일반 네모 티켓 5개
                0);
        }
        else
        {
            int rank = rankData.rank;
            rewardElement.Init(
                string.Format("랭크 {0} 보상", rankData.rank),
                SMEventRankRewardPopup.GetRankReward(SMEventRankRewardPopup.GetIndex(rankData.rank)),
                SMEventRankRewardPopup.GetRewardTitle(SMEventRankRewardPopup.GetIndex(rankData.rank))
            );
        }
    }
}
