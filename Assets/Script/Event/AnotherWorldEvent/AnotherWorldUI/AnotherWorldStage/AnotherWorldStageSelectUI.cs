using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Zenject;
using BackEnd;
using UniRx;
using System.Numerics;

public class AnotherWorldStageSelectUI : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private TextMeshProUGUI startButtonText;

    [SerializeField] private ItemIconUI ticketIcon;
    [SerializeField] private TextMeshProUGUI ticketCountText;

    [Inject] private AnotherWorldEventSystem anotherWorldEventSystem;
    [Inject] private PopupAgent popupAgent;
    private AnotherWorldStageSystem stageSystem;

    private int currentStage = 1;

    [Inject] private SceneLoadingSystem sceneLoadingSystem;
    [SerializeField] private Button debugButton;

    [SerializeField] private Button nextArrowButton;
    [SerializeField] private Button prevArrowButton;

    [SerializeField] private AnotherWorldStageElement[] stageElements;

    [SerializeField] private Button skipButton;

    public void Start()
    {
        stageSystem = anotherWorldEventSystem.StageSystem;

        int lastClearStage = stageSystem.GetLastClearStage();
        SetStage(Mathf.Min(lastClearStage + 1, AnotherWorldStageSystem.MAX_STAGE));

        startButton.onClick.AddListener(OnStartStage);
        nextArrowButton.onClick.AddListener(OnClickNext);
        prevArrowButton.onClick.AddListener(OnClickPrev);

        for (int i = 0; i < stageElements.Length; i++)
        {
            stageElements[i].SetStage(i + 1);
            stageElements[i].SetCurrentStage(currentStage);
        }

        ticketIcon.SetItem(AnotherWorldStageSystem.TICKET_ID, 0);
        UpdateTicketCount();

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        itemsDB.OnChangedItemValue.Subscribe(id =>
        {
            if (id == AnotherWorldStageSystem.TICKET_ID)
            {
                UpdateTicketCount();
            }
        }).AddTo(this);

        skipButton.onClick.AddListener(OnClickSkip);
        debugButton.onClick.AddListener(() => 
        {
            stageSystem.Debug_SetLastClearStage(currentStage);
            UpdateTicketCount();
            SetStage(currentStage);
        });
    }


    private void UpdateTicketCount()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger ticketCount = itemsDB.GetItem(AnotherWorldStageSystem.TICKET_ID).value;
        ticketCountText.text = string.Format("{0}/{1}", ticketCount, AnotherWorldStageSystem.TICKET_MAX);

        startButton.interactable = ticketCount > 0;

        skipButton.interactable = ticketCount >= 1;
        skipButton.gameObject.SetActive(stageSystem.GetLastClearStage() > 0);

    }

    public void OnClickSkip()
    {
        popupAgent.ShowYesOrNo("소탕을 진행 하고, 입장권을 1장 소모합니다.", ()=>
        {
            ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
            BigInteger ticketCount = itemsDB.GetItem(AnotherWorldStageSystem.TICKET_ID).value;
            if (ticketCount <= 0)
            {
                return;
            }
            List<ItemArgs> rewards = new List<ItemArgs>();
            rewards.Add(new ItemArgs(124, 100));
            rewards.Add(new ItemArgs(125, 50));
            itemsDB.AddItem(AnotherWorldStageSystem.TICKET_ID, -1);
            itemsDB.AddItem(rewards);

            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(rewards);

        }, null);
    }

    public void SetStage(int stage)
    {
        currentStage = stage;
        startButtonText.text = string.Format("어나더 월드 {0}",  currentStage);

        int lastClearStage = stageSystem.GetLastClearStage();
        prevArrowButton.gameObject.SetActive(currentStage > 1);
        nextArrowButton.gameObject.SetActive(currentStage <= lastClearStage && currentStage < AnotherWorldStageSystem.MAX_STAGE);
    }

    public void OnClickNext()
    {
        SetStage(currentStage + 1);
    }

    public void OnClickPrev()
    {
        SetStage(currentStage - 1);
    }


    public void OnStartStage()
    {
        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger ticketCount = itemsDB.GetItem(AnotherWorldStageSystem.TICKET_ID).value;
        if (ticketCount <= 0)
        {
            return;
        }

        string infoString = 1000 + "-" + currentStage.ToString();
        NormalStageSystem.STAGE_KEY = infoString;
        NormalStageSystem.STAGE_TYPE = StageType.STAGE;
        NormalStageSystem.stageInfo.isHardMode = false;
        StageFlowController.SetStageKey(infoString, 1000, currentStage, infoString, new StageFlowData()
        {
            stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>(),
            targetStageDB = DatabaseCenter.Get<StageDB>()
        });
        sceneLoadingSystem.StartLoad(2, 3);
    }
}
