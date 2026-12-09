using UnityEngine;
using UniRx;
using UnityEngine.UI;
using System.Linq;
using Zenject;

public class TutorialFactory : TutorialSequnceBase
{
    private System.IDisposable disposable;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private Button towerButton;
    [SerializeField] private Button factoryButton;
    [SerializeField] private MainProgressOpenPopup.MainProgressData towerData;
    [SerializeField] private MainProgressOpenPopup.MainProgressData factortyData;
    [SerializeField] private AttendanceStartPopup attendanceStartPopup;
    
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

            if(lastCleared.world == 1 && lastCleared.stage == 6)
            {
                if(!tutorialDB.IsClearedTutorial(id))
                {
                    attendanceStartPopup.SetActive(false);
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
                return new MessageTutorial(0, 1).SetAnimationType(TutorialAnimationType.Win).SetMessage("대장님! 숨만 쉬어도 <shake>골드</shake>를 벌 수 있다는데요?!\n막 오픈한 네모타워로 가보자구요!", TutorialMessagePosition.Bottom);
            case 2:
                return new ButtonClickTutorial(1, 2, mainCanvas, towerButton);
            case 3:
                return new ButtonClickTutorial(2, 3, mainCanvas, factoryButton);
            case 4:
                return new MessageTutorial(3, 4).SetMessage("네모 팩토리는 골드, 훈련티켓, 스태미너 배터리를 자동으로 생산해요!", TutorialMessagePosition.Bottom);
            case 5:
                return new MessageTutorial(4, 5).SetMessage("더 높은 단계의 스테이지를 클리어 할 수록 자원 생산량 또한 올라간답니다.", TutorialMessagePosition.Bottom);
        }

        return null;
    }

    public void RegistStart(int id, TutorialBase tutorialBase)
    {
        switch(id)
        {  
            case 1:
                MainProgressOpenPopup mainProgressOpenPopup = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false).GetComponent<MainProgressOpenPopup>();
                mainProgressOpenPopup.Open(towerData);
                mainProgressOpenPopup.OnEndSubject.Take(1).Subscribe(_ =>
                {
                    MainProgressOpenPopup mainProgressOpenPopup2 = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false).GetComponent<MainProgressOpenPopup>();
                    mainProgressOpenPopup2.Open(factortyData);
                    mainProgressOpenPopup2.OnEndSubject.Take(1).Subscribe(_ =>
                    {
                        tutorialBase.StartTutorial();
                    });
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
