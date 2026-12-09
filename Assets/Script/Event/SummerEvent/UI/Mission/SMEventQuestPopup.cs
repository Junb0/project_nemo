using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using System.Linq;
using UniRx;
using UnityEngine.UI;
using TMPro;

public class SMEventQuestPopup : MonoBehaviour
{
    public enum QuestType
    {
        Daily,
        Mission
    }
    
    [SerializeField] private Transform content;
    [SerializeField] private SMEventQuestElement questElementPrefab;
    [Inject] private PopupAgent popupAgent;
    private List<SMEventQuestElement> questElements = new List<SMEventQuestElement>();

    [SerializeField] private Button dailyButton;
    [SerializeField] private Button missionButton;

    private SMEventQuestSystem smEventQuestSystem;

    [Inject] private OutGameEventSystem outGameEventSystem;

    [Header("NULL ABLE")]
    [SerializeField] private SlicedFilledImage dailyProgressGauge;
    [SerializeField] private Button dailyRewardButton;
    [SerializeField] private TextMeshProUGUI dailyRewardButtonText;
    [SerializeField] private ItemIconUI[] dailyRewardItemIcon;
    [SerializeField] private GameObject haloEffect;

    private QuestType currentQuestType = QuestType.Daily;

    public void SetQuestSystem(SMEventQuestSystem smEventQuestSystem, int eventId)
    {
        this.smEventQuestSystem = smEventQuestSystem;
        if(outGameEventSystem.IsEventActive(eventId))
        {
            Initialize();
        }
    }

    private void Initialize()
    {
        Debug.Log("SMEventQuestPopup Initialize");
        Show(QuestType.Daily);

        dailyButton.onClick.AddListener(() =>
        {
            if (currentQuestType != QuestType.Daily)
            {
                Show(QuestType.Daily);
            }
        });
        
        missionButton.onClick.AddListener(() =>
        {
            if (currentQuestType != QuestType.Mission)
            {
                Show(QuestType.Mission);
            }
        });

        SetDailyRewardUI();

        smEventQuestSystem.DailyMissions.Select(x => x.OnMissionComplete).Merge()
            .Subscribe(_ =>
            {
                SetDailyRewardUI();
            }).AddTo(this);

        if(HasDailyRewardButton())
        {
            dailyRewardButton.onClick.AddListener(() =>
            {
                ClaimDailyBonusReward();
            });
        }
    }

    public void Show(QuestType questType)
    {
        currentQuestType = questType;

        if( questType == QuestType.Daily )
        {
            Debug.Log("smEvent notnull : " + (smEventQuestSystem != null));
            Debug.Log("DailyMissionNotNull : " + (smEventQuestSystem.DailyMissions != null));
            Show(smEventQuestSystem.DailyMissions);
        }
        else if (questType == QuestType.Mission)
        {
            Show(smEventQuestSystem.EventMissions);
        }

        dailyButton.interactable = questType != QuestType.Daily;
        missionButton.interactable = questType != QuestType.Mission;
    }

    public void Show(List<Mission> missions)
    {
        Clear();


        Debug.Log("SMEventQuestPopup Show : " + missions.Count);
        foreach (var mission in missions)
        {
            var questElement = Instantiate(questElementPrefab, content);
            questElement.Initialize(mission, popupAgent);
            questElement.SetRewardIcon();
            questElements.Add(questElement);
        }

        Resort();
    }

    public void Resort()
    {
        for(int i = 0; i < questElements.Count; i++)
        {
            var element = questElements[i];
            if (element.Mission.IsRewardsClaimable)
            {
                element.transform.SetAsFirstSibling();
            }
            else if (element.Mission.IsRewardsClaimed)
            {
                element.transform.SetAsLastSibling();
            }
        }
    }

    public void Clear()
    {
        foreach (var questElement in questElements)
        {
            Destroy(questElement.gameObject);
        }
        questElements.Clear();
    }

    public bool HasDailyRewardButton()
    {
        return dailyProgressGauge != null;
    }

    public void SetDailyRewardUI()
    {
        if(!HasDailyRewardButton())
            return;

        int clearCount = smEventQuestSystem.GetClearDailyMissionCount();
        int totalCount = 5;
        dailyProgressGauge.fillAmount = (float)clearCount / totalCount;
        dailyRewardButtonText.text = string.Format("일일 보너스 보상 ({0}/{1})", clearCount, totalCount);

        if(smEventQuestSystem.IsCanClaimBonusReward())
        {
            dailyRewardButton.interactable = true;
            haloEffect.SetActive(true);
        }
        else
        {
            dailyRewardButton.interactable = false;
            haloEffect.SetActive(false);
        }

        // dailyRewardItemIcon.SetItem(smEventQuestSystem.GetDailyRewardItem());

        List<ItemArgs> rewardItems = smEventQuestSystem.GetDailyRewardItem();
        for(int i = 0; i < dailyRewardItemIcon.Length; i++)
        {
            if(i < rewardItems.Count)
            {
                dailyRewardItemIcon[i].gameObject.SetActive(true);
                dailyRewardItemIcon[i].SetItem(rewardItems[i]);
            }
            else
            {
                dailyRewardItemIcon[i].gameObject.SetActive(false);
            }
        }

    }

    public void ClaimDailyBonusReward()
    {
        if(!smEventQuestSystem.IsCanClaimBonusReward())
        {
            return;
        }

        List<ItemArgs> rewardItems = smEventQuestSystem.ClaimDailyBonusReward();
        if(rewardItems != null && rewardItems.Count > 0)
        {
            ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
            itemRewardPopup.SetReward(rewardItems);
        }

        SetDailyRewardUI();
    }
}