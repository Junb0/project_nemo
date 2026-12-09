using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UniRx;

public class AdventureMenuNavigation : MonoBehaviour
{
    [SerializeField] private TabSwitch topTabSwitch;
    private PopupAgent popupAgent;

    [SerializeField]
    private GameObject stageSelectPopup;

    [SerializeField]
    private Button backButton;

    [SerializeField]
    private GameObject[] categoryObjects;

    private int world;
    private int stage;

    [SerializeField]
    private Transform stageButtonParent;
    [SerializeField]
    private GameObject stageButtonPrefab;
    private List<GameObject> stageButtonPool = new List<GameObject>();
    public List<GameObject> StageButtonPool => stageButtonPool;

    [SerializeField] private int defaultIndex = 0;

    private void OnEnable()
    {
        SelectCategory(defaultIndex);
    }
    private void Awake()
    {
        popupAgent = GetComponent<PopupAgent>();

        backButton.onClick.AddListener(OnClickBackButton);

        CheckBackButton();
    }

    public void CheckBackButton()
    {
        backButton.gameObject.SetActive(true);
    }

    public void SelectCategory(int key)
    {
        for (int i = 0; i < categoryObjects.Length; ++i)
        {
            categoryObjects[i].SetActive(i == key);
        }
    }

    public bool IsActiveOtherCategory()
    {
        for(int i = 1; i< categoryObjects.Length; ++i)
        {
            if(categoryObjects[i].activeSelf)
            {
                return true;
            }
        }

        return false;
    }

    public void OnClickBackButton()
    {
        if(IsActiveOtherCategory())
        {
            SelectCategory(0);
        }
        else
        {
            topTabSwitch.CloseTab();   
        }
    }

    public void BackToWorld()
    {
    }

    public void SelectWorld(int key)
    {
        world = key;
        UpdateStageList();
    }

    public void SelectStage(int key)
    {
        stage = key;
        DisplayStageInformation.StagePopupInfo stagePopupInfo = new DisplayStageInformation.StagePopupInfo()
        {
            world = world,
            stage = stage,
            infoString = string.Format("{0}-{1}", world, stage),
            stageDB = DatabaseCenter.Get<StageDB>(),
            stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>(),
            costId = 16
        };
        stageSelectPopup.GetComponent<DisplayStageInformation>().Initialize(stagePopupInfo);
        popupAgent.PushPopup(stageSelectPopup);
    }

    private void UpdateStageList()
    {
        StageInfoDatabase stageInfoDatabase = DatabaseCenter.Get<StageInfoDatabase>();
        StageDB stageDB = DatabaseCenter.Get<StageDB>();

        int stageCount = stageInfoDatabase.GetStageCount(world);

        for (int i = 0; i < stageButtonPool.Count; ++i)
        {
            stageButtonPool[i].SetActive(i < stageCount);
        }

        for (int i = stageButtonPool.Count; i < stageCount; ++i)
        {
            GameObject stageButton = Instantiate(stageButtonPrefab, stageButtonParent);
            stageButton.SetActive(true);
            stageButton.transform.GetChild(0).localPosition = new Vector3(320*((i+1)%2)-160, 0, 0);
            stageButtonPool.Add(stageButton.transform.GetChild(0).gameObject);
        }

        for (int i = 0; i < stageCount; ++i)
        {
            int stage = i + 1;
            stageButtonPool[i].GetComponentInChildren<TMPro.TextMeshProUGUI>().text = string.Format("{0}-{1}", world, stage);
            Button button = stageButtonPool[i].GetComponent<Button>();
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => SelectStage(stage));
            button.interactable = stageDB.IsClearedStage(world, stage) || stageDB.IsToClearStage(world, stage, DatabaseCenter.Get<StageInfoDatabase>());

        }
    }
}
