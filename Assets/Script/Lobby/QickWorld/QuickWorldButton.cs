using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using Zenject;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using UniRx;

public class QuickWorldButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI worldText;
    [SerializeField] private TextMeshProUGUI stageText;
    [SerializeField] private TextMeshProUGUI difficultyText;
    [SerializeField] private TextMeshProUGUI staminaText;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button prevButton;
    [SerializeField] private Button enterButton;

    [SerializeField] private Image beforeRewardsHaveImage;
    [SerializeField] private Image afterRewardsHaveImage;
    [SerializeField] private StageProgressRewardGroup stageProgressRewardGroup;
    [SerializeField] private QuickWorldDifficultySelectButton modeButton;
    [Inject] private PopupAgent popupAgentSetup;

    private StageProgressRewardFactory stageProgressRewardFactory;
    private StageProgressRewardSystem normalStageProgressRewardSystem;
    private StageProgressRewardSystem hardStageProgressRewardSystem;

    private StageProgressRewardSystem stageProgressRewardSystem
    {
        get
        {
            return isHardMode ? hardStageProgressRewardSystem : normalStageProgressRewardSystem;
        }
    }

    [SerializeField] private Sprite[] buttonSprites;

    private int targetWorld;
    public int TargetWorld => targetWorld;
    private int targetStage;
    public int TargetStage => targetStage;

    public Subject<(int world, int stage)> OnChangeTargetStage = new Subject<(int world, int stage)>();
    public Subject<bool> OnChangeDifficulty = new Subject<bool>();

    private int reqStamina;

    private StageDB nowStageDB;
    public StageDB NowStageDB => nowStageDB;
    private StageInfoDatabase nowStageInfoDatabase;

    private bool isHardMode = false;
    public bool IsHardMode => isHardMode;

    private CompositeDisposable disposables = new CompositeDisposable();

    [Inject]
    public void Construct(StageProgressRewardFactory stageProgressRewardFactory)
    {
        this.stageProgressRewardFactory = stageProgressRewardFactory;
        if(stageProgressRewardFactory != null)
        {
            normalStageProgressRewardSystem = stageProgressRewardFactory.normalStageProgressRewardSystem;
            hardStageProgressRewardSystem = stageProgressRewardFactory.hardStageProgressRewardSystem;
        }

        if(NormalStageSystem.stageInfo.isHardMode)
            OnChangeHardModeStageDB();
        else
            OnChangeNormalModeStageDB();
    }

    public void Start()
    {
        StageDB stageDB = DatabaseCenter.Get<StageDB>();
        var lastCleared = stageDB.GetLastClearStageData();

        bool isClearWorld1 = lastCleared.world > 1 || (lastCleared.world == 1 && lastCleared.stage >= StageDB.MAX_STAGE_PER_WORLD[0]);
        modeButton.SetLockedState(!isClearWorld1);
        modeButton.SetClickAction(() =>
        {
            OnToggleDifficulty();
        });
        SetStageDB(DatabaseCenter.Get<StageDB>(), DatabaseCenter.Get<StageInfoDatabase>());

        disposables.Clear();
        disposables.Add(normalStageProgressRewardSystem.OnAllClaimed.Subscribe((_) =>
        {
            beforeRewardsHaveImage.gameObject.SetActive(false);
            afterRewardsHaveImage.gameObject.SetActive(false);
        }));

        SetUI();

        modeButton.SetDifficultyVisual(false);
        OnChangeDifficulty.OnNext(isHardMode);
        nextButton.onClick.AddListener(OnAddStage);
        prevButton.onClick.AddListener(OnSubStage);

        if(NormalStageSystem.stageInfo.isHardMode)
            OnChangeHardModeStageDB();
        else
            OnChangeNormalModeStageDB();
    }

    public void OnToggleDifficulty()
    {
        if(isHardMode)
        {
            OnChangeNormalModeStageDB();
        }
        else
        {
            OnChangeHardModeStageDB();
        }
    }

    public void OnChangeHardModeStageDB()
    {
        stageProgressRewardGroup.SetStageProgressRewardSystem(hardStageProgressRewardSystem);
        isHardMode = true;
        SetStageDB(DatabaseCenter.Get<HardStageDB>(), DatabaseCenter.Get<HardStageInfoDatabase>());

        disposables.Clear();
        disposables.Add(hardStageProgressRewardSystem.OnAllClaimed.Subscribe((_) =>
        {
            beforeRewardsHaveImage.gameObject.SetActive(false);
            afterRewardsHaveImage.gameObject.SetActive(false);
        }));
        
        SetUI();

        modeButton.SetDifficultyVisual(true);

        OnChangeDifficulty.OnNext(isHardMode);
    }

    public void OnChangeNormalModeStageDB()
    {
        stageProgressRewardGroup.SetStageProgressRewardSystem(normalStageProgressRewardSystem);
        isHardMode = false;
        SetStageDB(DatabaseCenter.Get<StageDB>(), DatabaseCenter.Get<StageInfoDatabase>());

        disposables.Clear();
        disposables.Add(normalStageProgressRewardSystem.OnAllClaimed.Subscribe((_) =>
        {
            beforeRewardsHaveImage.gameObject.SetActive(false);
            afterRewardsHaveImage.gameObject.SetActive(false);
        }));

        SetUI();

        modeButton.SetDifficultyVisual(false);
        OnChangeDifficulty.OnNext(isHardMode);
    }

    public void SetStageDB(StageDB stageDB, StageInfoDatabase stageInfoDatabase)
    {
        nowStageDB = stageDB;
        nowStageInfoDatabase = stageInfoDatabase;
        StageWorldDataBase worldDataBase = DatabaseCenter.Get<StageWorldDataBase>();
        var lastCleared = nowStageDB.GetLastClearStageData();

        var target = worldDataBase.GetOutOfBoundsStage(lastCleared.world, lastCleared.stage + 1,isHardMode);

        targetWorld = target.world;
        targetStage = target.stage;

        SetUI();

        ButtonScaleCheck();
    }

    public void OnAddStage()
    {
        targetStage++;
        StageWorldDataBase worldDataBase = DatabaseCenter.Get<StageWorldDataBase>();
        var (newWorld, newStage) = worldDataBase.GetOutOfBoundsStage(targetWorld, targetStage,isHardMode);
        targetWorld = newWorld;
        targetStage = newStage;
        SetUI();
    }

    public void OnSubStage()
    {
        targetStage--;
        StageWorldDataBase worldDataBase = DatabaseCenter.Get<StageWorldDataBase>();
        var (newWorld, newStage) = worldDataBase.GetOutOfBoundsStage(targetWorld, targetStage,isHardMode);
        targetWorld = newWorld;
        targetStage = newStage;
        SetUI();
    }

    public void SetStage(int world, int stage)
    {
        targetWorld = world;
        targetStage = stage;
        SetUI();
    }

    public void SetUI()
    {

        string infoString = string.Format("{0}-{1}", targetWorld, targetStage);
        StageInfoDatabase.StageInfo stageInfo = nowStageInfoDatabase.GetStageInfo(infoString);
    
        reqStamina = F2PCut.EntryCost(F2PCut.STAMINA_ITEM_ID, stageInfo.stageCostStamina);
        staminaText.text = "x" + reqStamina.ToString();
        // worldText.text = string.Format("World {0}-{1}", targetWorld, targetStage);
        worldText.text = string.Format("월드 {0}", targetWorld);
        difficultyText.text = isHardMode ? "-하드-" : "-노멀-";
        difficultyText.color = isHardMode ? //하드일 시 ff5e45 반환 노멀은 6cbcff 반환 
        new Color32(255, 94, 69, 255) : new Color32(108, 188, 255, 255);
        stageText.text = string.Format("스테이지 {0}", targetStage);
        
        StageWorldDataBase stageWorldDataBase = DatabaseCenter.Get<StageWorldDataBase>();
        var lastCleared = nowStageDB.GetLastClearStageData();
        // var max = stageWorldDataBase.GetOutOfBoundsStage(lastCleared.world, lastCleared.stage + 1,isHardMode);

        // nextButton.gameObject.SetActive(max.stage > targetStage || targetWorld < max.world);
        // prevButton.gameObject.SetActive(targetWorld > 1 || targetStage > 1);

        stageProgressRewardGroup.SetStageProgressRewardGroup(targetWorld, targetStage);

        // beforeRewardsHaveImage.gameObject.SetActive(stageProgressRewardSystem.HasBeforeNotClaimedReward(targetWorld, targetStage));
        // afterRewardsHaveImage.gameObject.SetActive(stageProgressRewardSystem.HasAfterNotClaimedReward(targetWorld, targetStage));
        OnChangeTargetStage.OnNext((targetWorld, targetStage));

        enterButton.image.sprite = buttonSprites[Mathf.Min(targetWorld - 1, buttonSprites.Length - 1)];
    }


    public void OnClick()
    {
        GameObject newPopup = popupAgentSetup.PushPopup("Popup/StageInfo");
        if(isHardMode)
        {
            HardStageDB stageDB = DatabaseCenter.Get<HardStageDB>();
            var lastCleared = stageDB.GetLastClearStageData();
            if(lastCleared.world == targetWorld && lastCleared.stage + 1 < targetStage)
            {
                return;
            }

            string infoString = string.Format("{0}-{1}", targetWorld, targetStage);
            NormalStageSystem.STAGE_TYPE = StageType.STAGE;
            NormalStageSystem.stageInfo.isHardMode = true;
            DisplayStageInformation.StagePopupInfo stagePopupInfo = new DisplayStageInformation.StagePopupInfo()
            {
                world = targetWorld,
                stage = targetStage,
                infoString = infoString,
                stageDB = DatabaseCenter.Get<HardStageDB>(),
                stageInfoDatabase = DatabaseCenter.Get<HardStageInfoDatabase>(),
                costId = 16
            };
            newPopup.GetComponent<DisplayStageInformation>().Initialize(stagePopupInfo);
        }
        else
        {
            StageDB stageDB = DatabaseCenter.Get<StageDB>();
            var lastCleared = stageDB.GetLastClearStageData();

            if(lastCleared.world == targetWorld && lastCleared.stage + 1 < targetStage)
            {
                return;
            }

            string infoString = string.Format("{0}-{1}", targetWorld, targetStage);
            NormalStageSystem.STAGE_TYPE = StageType.STAGE;
            NormalStageSystem.stageInfo.isHardMode = false;
            DisplayStageInformation.StagePopupInfo stagePopupInfo = new DisplayStageInformation.StagePopupInfo()
            {
                world = targetWorld,
                stage = targetStage,
                infoString = infoString,
                stageDB = DatabaseCenter.Get<StageDB>(),
                stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>(),
                costId = 16
            };
            newPopup.GetComponent<DisplayStageInformation>().Initialize(stagePopupInfo);
        }
    }

    public void ButtonScaleCheck()
    {
        var lastCleared = nowStageDB.GetLastClearStageData();
        
        if(lastCleared.world == 1 && lastCleared.stage == 0)
        {
            enterButton.transform.DOScale(Vector3.one * 1.04f, 0.5f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);
        }
    }
}
