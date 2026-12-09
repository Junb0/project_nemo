using UnityEngine;
using Zenject;
using System.Collections.Generic;
using UnityEngine.UI;
using UniRx;
using TMPro;

public class StageRewardPopup : MonoBehaviour
{
    [SerializeField] private StageRewardStageElement elementPrefab;
    [SerializeField] private StageRewardButtonSelectButton[] selectButtons;
    [SerializeField] private Transform content;
    [Inject] private StageProgressRewardFactory stageProgressRewardFactory;
    [SerializeField] private ScrollRect scrollRect;
    [Inject] private PopupAgent popupAgent;
    [Inject] private QuickWorldButton quickWorldButton;
    [Inject] private ToastMessage toastMessage;
    [SerializeField] private Button allRewardClaimButton;
    public Button AllRewardClaimButton => allRewardClaimButton;

    [Header("Toggle")]
    [SerializeField] private Button modeToggleButton;
    [SerializeField] private Sprite normalModeToggleSprite;
    [SerializeField] private Sprite hardModeToggleSprite;
    [SerializeField] private TextMeshProUGUI modeToggleButtonText;

    private List<StageRewardStageElement> stageRewardStageElements = new List<StageRewardStageElement>();

    private bool isHardMode = false;
    public void Start()
    {
        for(int i = 0; i < selectButtons.Length; i++)
        {
            int world = i + 1;
            selectButtons[i].SelectButton.onClick.AddListener(() =>
            {
                SetWorld(world);
            });
        }

        if(quickWorldButton.IsHardMode)
        {
            SetHardMode();
            SetWorld(quickWorldButton.TargetWorld, DatabaseCenter.Get<HardStageDB>(), DatabaseCenter.Get<HardStageInfoDatabase>()
                , stageProgressRewardFactory.hardStageProgressRewardSystem);
        }
        else
        {
            SetNormalMode();
            SetWorld(quickWorldButton.TargetWorld, DatabaseCenter.Get<StageDB>(), DatabaseCenter.Get<StageInfoDatabase>()
                , stageProgressRewardFactory.normalStageProgressRewardSystem);
        }
        // SetNormalMode();

    }

    public void ToggleMode()
    {
        if(isHardMode)
        {
            SetNormalMode();
        }
        else
        {
            SetHardMode();
        }
    }

    public void SetNormalMode()
    {
        this.isHardMode = false;
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        (int world, int stage) clearedStage = stageDB.GetLastClearStageData();
        SetWorld(clearedStage.world, stageDB, DatabaseCenter.Get<StageInfoDatabase>(), stageProgressRewardFactory.normalStageProgressRewardSystem);
        SetSelectWorldButton(false);
        SetToggleButton(isHardMode);
    }

    public void SetWorld(int world)
    {
        StageDB stageDB = isHardMode ? DatabaseCenter.Get<HardStageDB>() : DatabaseCenter.Get<StageDB>();
        StageInfoDatabase stageInfoDatabase = isHardMode ? DatabaseCenter.Get<HardStageInfoDatabase>() : DatabaseCenter.Get<StageInfoDatabase>();
        StageProgressRewardSystem stageProgressRewardSystem = isHardMode ? stageProgressRewardFactory.hardStageProgressRewardSystem : stageProgressRewardFactory.normalStageProgressRewardSystem;
        SetWorld(world, stageDB, stageInfoDatabase, stageProgressRewardSystem);
        
    }

    public void SetToggleButton(bool isHardMode)
    {
        modeToggleButtonText.text = isHardMode ? "노말 모드" : "하드 모드";
        modeToggleButton.image.sprite = isHardMode ? normalModeToggleSprite : hardModeToggleSprite;
    }

    public void SetHardMode()
    {
        StageDB normalStageDB = DatabaseCenter.Get<StageDB>();
        (int world, int stage) clearedNormalStage = normalStageDB.GetLastClearStageData();

        bool isClearWorld1 = clearedNormalStage.world > 1 || (clearedNormalStage.world == 1 && clearedNormalStage.stage >= StageDB.MAX_STAGE_PER_WORLD[0]);
        if(!isClearWorld1)
        {
            toastMessage.DoMessage($"노멀 1-{StageDB.MAX_STAGE_PER_WORLD[0]} 스테이지를 클리어해야 하드 모드를 이용할 수 있습니다.");
            return;
        }

        this.isHardMode = true;
        HardStageDB stageDB = DatabaseCenter.Get<HardStageDB>();
        (int world, int stage) clearedStage = stageDB.GetLastClearStageData();
        SetWorld(clearedStage.world, stageDB, DatabaseCenter.Get<HardStageInfoDatabase>(), stageProgressRewardFactory.hardStageProgressRewardSystem);
        SetSelectWorldButton(true);
        SetToggleButton(isHardMode);
    }

    public void SetSelectWorldButton(bool isHard)
    {
        StageDB targetStageDB = isHard ? DatabaseCenter.Get<HardStageDB>() : DatabaseCenter.Get<StageDB>();
        StageInfoDatabase targetStageInfoDatabase = isHard ? DatabaseCenter.Get<HardStageInfoDatabase>() : DatabaseCenter.Get<StageInfoDatabase>();

        (int world, int stage) clearedStage = targetStageDB.GetLastClearStageData();
        for(int i = 0; i < selectButtons.Length; i++)
        {
            int maxStage = targetStageInfoDatabase.GetStageCount(i + 1);

            int curWorld = i + 1;
            int curStage;
            if(curWorld < clearedStage.world)
            {
                curStage = maxStage;
            }
            else if(curWorld == clearedStage.world)
            {
                curStage = clearedStage.stage;
            }
            else
            {
                curStage = 0;
            }
            selectButtons[i].SetWorld(i + 1, curStage, maxStage);
        }
    }

    public void SetWorld(int world, StageDB stageDB, StageInfoDatabase stageInfoDatabase, StageProgressRewardSystem stageProgressRewardSystem)
    {
        int worldCount = selectButtons.Length;
        Debug.Log("SetWorld: " + world + " WORLD COUNT = " + worldCount);

        if(world > worldCount)
        {
            world = worldCount;
        }

        int stageCount = stageInfoDatabase.GetStageCount(world);

        int lastClearedWorld = stageDB.GetLastClearStageData().world;
        int clearedStage = stageDB.GetLastClearStageData().stage;

        // 이전 월드를 이미 다 깼다면(예: 3-100 클리어) 아직 해당 월드 스테이지를 하나도 안 깼어도
        // 새 월드가 바로 진입 가능한 "현재 월드"여야 한다 (마지막 클리어 기록은 이전 월드에 남아있으므로 보정)
        if (world > 1 && lastClearedWorld == world - 1 && clearedStage >= stageInfoDatabase.GetStageCount(world - 1))
        {
            lastClearedWorld = world;
            clearedStage = 0;
        }

        bool isClearedWorld = lastClearedWorld > world || (lastClearedWorld == world && clearedStage >= stageCount);
        bool isCurrentWorld = lastClearedWorld == world;
        bool isLockedWorld = lastClearedWorld < world;
        
        for(int i = 0; i < stageCount; i++)
        {
            bool isActiveMoveButton = false;
            float progress = 0;
            if(isClearedWorld)
            {
                progress = 1;
                isActiveMoveButton = true;
            }
            else if(isCurrentWorld)
            {
                int stage = i + 1;
                if(stage <= clearedStage)
                {
                    progress = 1;
                    
                    isActiveMoveButton = true;
                }
                else if(stage == clearedStage + 1)
                {
                    progress = stageDB.GetClearWave(world, stage) / 60f;
                    isActiveMoveButton = true;
                }
            }
            else if(isLockedWorld)
            {
                progress = 0;
            }

            if(stageRewardStageElements.Count > i)
            {
                stageRewardStageElements[i].gameObject.SetActive(true);
                stageRewardStageElements[i].SetStageProgressRewardSystem(stageProgressRewardSystem);
                stageRewardStageElements[i].SetStage(world, i + 1, progress, isActiveMoveButton);
            }
            else
            {
                var element = ObjectPool.Spawn(elementPrefab, content);
                element.transform.localScale = Vector3.one;
                element.SetStageProgressRewardSystem(stageProgressRewardSystem);
                element.SetStage(world, i + 1, progress, isActiveMoveButton);
                stageRewardStageElements.Add(element);

                element.OnClickStage.Subscribe(tuple =>
                {
                    if(isHardMode)
                    {
                        quickWorldButton.OnChangeHardModeStageDB();
                    }
                    else
                    {
                        quickWorldButton.OnChangeNormalModeStageDB();
                    }
                    quickWorldButton.SetStage(tuple.world, tuple.stage);
                    popupAgent.ClosePopup();
                }).AddTo(element);
            }
        }

        for(int i = stageCount; i < stageRewardStageElements.Count; i++)
        {
            stageRewardStageElements[i].gameObject.SetActive(false);
        }

        Observable.Timer(System.TimeSpan.FromSeconds(0.01f)).Subscribe(_ =>
        {
            if(isClearedWorld)
            {
                scrollRect.verticalNormalizedPosition = 0f;
            }
            else if(isCurrentWorld)
            {
                scrollRect.verticalNormalizedPosition = 1f - (float)(clearedStage) / stageCount;
            }
            else if(isLockedWorld)
            {
                scrollRect.verticalNormalizedPosition = 1f;
            }
        }).AddTo(this);

        allRewardClaimButton.interactable = stageProgressRewardSystem.HasNotClaimedReward();

        for(int i = 0; i < selectButtons.Length; i++)
        {
            selectButtons[i].SetSelected(i + 1 == world, isHardMode);
        }
    }

    public void OnClickAllRewardClaimButton()
    {
        StageProgressRewardSystem stageProgressRewardSystem = isHardMode ? stageProgressRewardFactory.hardStageProgressRewardSystem : stageProgressRewardFactory.normalStageProgressRewardSystem;
        List<ItemArgs> reward = stageProgressRewardSystem.ClaimAll();
        ItemRewardPopup itemRewardPopup = popupAgent.PushPopup("Popup/ItemRewardPopup").GetComponent<ItemRewardPopup>();
        itemRewardPopup.SetReward(reward);
        allRewardClaimButton.interactable = false;
    }
}
