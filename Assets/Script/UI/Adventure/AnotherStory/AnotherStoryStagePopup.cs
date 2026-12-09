using UnityEngine;
using UniRx;
using UnityEngine.UI;
using TMPro;
using Zenject;
using System.Numerics;

public class AnotherStoryStagePopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI themaText;
    [SerializeField] private Button startButton;
    [SerializeField] private Button backButton;
    public Button StartButton => startButton;
    public Button BackButton =>  backButton;
    [SerializeField] private AnotherStoryStageInfoGroup anotherStoryStageInfoGroup;

    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private DungeonKeyCount dungeonKeyCount;

    [Header("Stage Select")]
    [SerializeField] private AnotherStoryStageText prevStageText;
    [SerializeField] private AnotherStoryStageText stageText;
    [SerializeField] private AnotherStoryStageText nextStageText;

    [SerializeField] private Button addStageButton;
    [SerializeField] private Button subStageButton;

    private int currentThemaId;
    private int currentStage;
    private AnotherStoryThemaInfoDatabase.AnotherStoryInfo currentInfo;

    [Inject] private PopupAgent popupAgent;

    public void Start()
    {
        addStageButton.onClick.AddListener(OnClickAddStage);
        subStageButton.onClick.AddListener(OnClickSubStage);

        startButton.onClick.AddListener(OpenStage);
    }

    public void SetId(int id)
    {
        currentThemaId = id;
        Debug.Log($"SetId {id}");
        AnotherStoryThemaInfoDatabase anotherStoryThemaInfoDatabase = DatabaseCenter.Get<AnotherStoryThemaInfoDatabase>();
        currentInfo = anotherStoryThemaInfoDatabase.GetAnotherStoryInfo(id);
        anotherStoryStageInfoGroup.SetAnotherStoryThemaInfo(currentInfo);
        themaText.text = currentInfo.name;

        AnotherStageDBFactory anotherStageDBFactory = DatabaseCenter.Get<AnotherStageDBFactory>();
        AnotherStoryStageDB anotherStoryStageDB = anotherStageDBFactory.GetAnotherStoryStageDB(id);
        int lastClearedStage = anotherStoryStageDB.GetLastClearStageData().stage;
        currentStage = lastClearedStage + 1;
        if (currentStage > currentInfo.max_stage)
        {
            currentStage = currentInfo.max_stage;
        }
        Debug.Log($"getsaveKey {anotherStoryStageDB.GetSaveKey()}");

        progressText.text = $"진행도 {lastClearedStage}/{currentInfo.max_stage}";

        ReloadStage();
    }

    public void ReloadStage()
    {
        AnotherStageDBFactory anotherStageDBFactory = DatabaseCenter.Get<AnotherStageDBFactory>();
        AnotherStoryStageDB anotherStoryStageDB = anotherStageDBFactory.GetAnotherStoryStageDB(currentThemaId);

        AnotherStageInfoDatabaseFactory anotherStageInfoDatabaseFactory = DatabaseCenter.Get<AnotherStageInfoDatabaseFactory>();
        AnotherStoryStageInfoDatabase anotherStoryStageInfoDatabase = anotherStageInfoDatabaseFactory.GetAnotherStoryStageInfoDB(currentThemaId);

        StageInfoDatabase.StageInfo stageInfo = anotherStoryStageInfoDatabase.GetStageInfo("1-"+currentStage);

        int lastClearedStage = anotherStoryStageDB.GetLastClearStageData().stage;

        prevStageText.SetText(currentStage - 1, lastClearedStage >= (currentStage - 1), IsLockStage(currentStage - 1, lastClearedStage));
        prevStageText.gameObject.SetActive(currentStage > 1);

        stageText.SetText(currentStage, lastClearedStage >= currentStage, IsLockStage(currentStage, lastClearedStage));

        nextStageText.gameObject.SetActive(currentStage < currentInfo.max_stage);
        nextStageText.SetText(currentStage + 1, lastClearedStage >= (currentStage + 1), IsLockStage(currentStage + 1, lastClearedStage));

        subStageButton.gameObject.SetActive(currentStage > 1);
        addStageButton.gameObject.SetActive(currentStage < currentInfo.max_stage);

        startButton.interactable = !IsLockStage(currentStage, lastClearedStage);

        ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
        BigInteger ticketCount = itemsDB.GetItem(43).value;
        if(ticketCount <= stageInfo.stageCostStamina)      
        {
            startButton.interactable = false;
        }

        dungeonKeyCount.SetMaxKeyCount(stageInfo.stageCostStamina);
    }

    public bool IsLockStage(int currentStage, int lastClearedStage)
    {
        return currentStage > lastClearedStage + 1;
    }

    public void OnClickAddStage()
    {
        AnotherStageDBFactory anotherStageDBFactory = DatabaseCenter.Get<AnotherStageDBFactory>();
        AnotherStoryStageDB anotherStoryStageDB = anotherStageDBFactory.GetAnotherStoryStageDB(currentThemaId);
        int lastClearedStage = anotherStoryStageDB.GetLastClearStageData().stage;

        if (currentStage < currentInfo.max_stage)
        {
            currentStage++;
            ReloadStage();
        }
    }

    public void OnClickSubStage()
    {
        if (currentStage > 1)
        {
            currentStage--;
            ReloadStage();
        }
    }

    public void OpenStage()
    {  
        string infoString = string.Format("{0}-{1}", 1, currentStage);
        NormalStageSystem.STAGE_TYPE = StageType.STAGE;
        GameObject newPopup = popupAgent.PushPopup("Popup/StageInfo");

        AnotherStageInfoDatabaseFactory anotherStageInfoDatabaseFactory = DatabaseCenter.Get<AnotherStageInfoDatabaseFactory>();
        AnotherStageDBFactory anotherStageDBFactory = DatabaseCenter.Get<AnotherStageDBFactory>();

        NormalStageSystem.stageInfo.isSideStage = true;

        DisplayStageInformation.StagePopupInfo stagePopupInfo = new DisplayStageInformation.StagePopupInfo()
        {
            world = 1,
            stage = currentStage,
            infoString = infoString,
            stageDB = anotherStageDBFactory.GetAnotherStoryStageDB(currentThemaId),
            stageInfoDatabase = anotherStageInfoDatabaseFactory.GetAnotherStoryStageInfoDB(currentThemaId),
            costId = 43,
            anotherStoryKey = $"{currentThemaId}-{currentStage}"
        };

        Debug.Log("PUSH POPUP " + (stagePopupInfo.stageDB as AnotherStoryStageDB).GetSaveKey());

        NormalStageSystem.STAGE_KEY = $"{currentThemaId}-{currentStage}";
        StageFlowController.ANOTHER_ID = currentThemaId;
        newPopup.GetComponent<DisplayStageInformation>().Initialize(stagePopupInfo);
       
    }

    public void OnToggleInfoGroup()
    {
        anotherStoryStageInfoGroup.gameObject.SetActive(!anotherStoryStageInfoGroup.gameObject.activeSelf);
    }
}
