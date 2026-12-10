using UnityEngine;
using UniRx;
using UnityEngine.UI;
using System.Linq;
using Zenject;

public class TutorialVillage : TutorialSequnceBase
{
    private System.IDisposable disposable;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private Button towerButton;
    [SerializeField] private Button villageButton;
    [SerializeField] private MainProgressOpenPopup.MainProgressData village;
    [SerializeField] private MainProgressOpenPopup.MainProgressData woodGetData;
    
    private NemoInfoUI nemoInfoUI;
    private EquipmentSelectPopup equipmentSelectList;

 
    [SerializeField] private bool isActiveTutorial = true;
    [SerializeField] private int id = 2;

    private TutorialBase currentTutorial;
    private string nickName = "폐하";

    public void Awake()
    {
    }

    public void Start()
    {
        // 스팀판: 이 튜토리얼이 안내하는 기능(가챠 · 장비 · 보물 · 마을 · 공장 · 정원 · 승계)은 숨겼다(F2PCut).
        if (F2PCut.Enabled) return;
        if(isActiveTutorial)
        {
            TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();

            StageDB stageDB = DatabaseCenter.Get<StageDB>();

            var lastCleared = stageDB.GetLastClearStageData();

            if(lastCleared.world == 1 && lastCleared.stage == 5)
            {
                if(!tutorialDB.IsClearedTutorial(id))
                {
                    base.attendanceStartPopup.SetActive(false);
                    nickName = OfflinePlayer.NickName;
                    StartTutoirial(1);
                    base.StartTutorialMode();
                }
            }
        }
    }

    public TutorialBase GetTutorial(int id)
    {
        switch(id)
        {
            case 1:
                return new MessageTutorial(0, 1).SetMessage("네모타워에 빌리지가 해금되었어요!", TutorialMessagePosition.Bottom);
            case 2:
                return new ButtonClickTutorial(1, 2, mainCanvas, towerButton);
            case 3:
                return new ButtonClickTutorial(2, 3, mainCanvas, villageButton);
            case 4:
                return new MessageTutorial(3, 4).SetAnimationType(TutorialAnimationType.Down).SetMessage("'어나더 스토리'를 플레이해서 획득한 건축 재료로 다양한 건물을 레벨업 할 수 있어요.", TutorialMessagePosition.Bottom);
            case 5:

                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                if(itemsDB.GetItem(301).value <= 0)
                {
                    itemsDB.SetItem(301, 10);
                }

                return new MessageTutorial(4, 5).SetMessage("시험삼아 수련장을 레벨업 해볼까요?", TutorialMessagePosition.Bottom);
            case 6:
                VillageMainUI villageMainUI = FindObjectOfType<VillageMainUI>();
                VillageBuildingElement buildingElement = villageMainUI.BuildingElements.FirstOrDefault(x => x.Id == 1);
                Button openButton = buildingElement.DetailButton;
                return new ButtonClickTutorial(5, 6, mainCanvas, openButton);
            case 7:
                VillageBuildPopup villageBuildPopup = FindObjectOfType<VillageBuildPopup>();
                Button levelUpButton = villageBuildPopup.LevelUpButton;
                return new ButtonClickTutorial(6, 7, mainCanvas, levelUpButton);
            case 8:
                return new MessageTutorial(7, 8).SetMessage("건물의 효과는 모든 네모에게 적용돼요. 다양한 건물들을 레벨업 하고 강력한 효과를 획득하세요!", TutorialMessagePosition.Bottom);
            }

        return null;
    }

    public void RegistStart(int id, TutorialBase tutorialBase)
    {
        switch(id)
        {  
            case 1:
                MainProgressOpenPopup mainProgressOpenPopup = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false).GetComponent<MainProgressOpenPopup>();
                mainProgressOpenPopup.Open(village);
                mainProgressOpenPopup.OnEndSubject.Take(1).Subscribe(_ =>
                {
                    tutorialBase.StartTutorial();
                });
                break;
            case 6:
                MainProgressOpenPopup mainProgressOpenPopup2 = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false)
                    .GetComponent<MainProgressOpenPopup>();
                mainProgressOpenPopup2.Open(woodGetData);
                mainProgressOpenPopup2.OnEndSubject.Take(1).Subscribe(_ =>
                {
                    tutorialBase.StartTutorial();
                });
                break;

            case 8:
                MainProgressOpenPopup mainProgressOpenPopup3 = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false)
                    .GetComponent<MainProgressOpenPopup>();
                mainProgressOpenPopup3.VoidOpen(5);
                Observable.Timer(System.TimeSpan.FromSeconds(5f)).Subscribe(_ =>
                {
                    tutorialBase.StartTutorial();
                });
                break;

            default:
                tutorialBase.StartTutorial();
                break;
        }
    }

    public void StartTutoirial(int index)
    {
        if(disposable != null)
        {
            disposable.Dispose();
        }

        TutorialBase tutorialBase = GetTutorial(index);
        if(tutorialBase == null)
        {
            TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();
            tutorialDB.SetClearedTutorial(id);
            base.EndTutorialMode();
            return;
        }

        RegistStart(index, tutorialBase);

        disposable = tutorialBase.OnTutorialEnd.Subscribe((_) =>
        {
            // if(index + 1 == 6 || index + 1 == 7 || )
            // {
                Observable.Timer(System.TimeSpan.FromSeconds(0.05f)).Subscribe(_ =>
                {
                    StartTutoirial(index + 1);
                });
            // }
            // else
            //    StartTutoirial(index + 1);
        });
    }
}