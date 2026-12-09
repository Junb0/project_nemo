using UnityEngine;
using UniRx;
using UnityEngine.UI;
using BackEnd;
using System.Linq;
using Zenject;

public class TutorialDailyDungeon : TutorialSequnceBase
{
    private System.IDisposable disposable;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private Button dungeonButton;
    [SerializeField] private MainProgressOpenPopup.MainProgressData dailyDungeonUnlockData;
    [SerializeField] private AttendanceStartPopup attendanceStartPopup;
 
    [SerializeField] private bool isActiveTutorial = true;
    [SerializeField] private int id = 2;

    private TutorialBase currentTutorial;
    private string nickName = "폐하";

    public void Awake()
    {
    }

    public void Start()
    {
        if(isActiveTutorial)
        {
            TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();

            StageDB stageDB = DatabaseCenter.Get<StageDB>();

            var lastCleared = stageDB.GetLastClearStageData();

            if(lastCleared.world == 1 && lastCleared.stage == 4)
            {
                if(!tutorialDB.IsClearedTutorial(id))
                {
                    nickName = Backend.UserNickName;
                    attendanceStartPopup.SetActive(false);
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
                return new MessageTutorial(0, 1).SetAnimationType(TutorialAnimationType.Win).SetMessage("일일던전이 해금되었어요!", TutorialMessagePosition.Bottom);
            case 2:
                return new ButtonClickTutorial(1, 2, mainCanvas, dungeonButton);
            case 3:
                return new MessageTutorial(2, 3).SetMessage("일일던전을 클리어 하면 골드, 다이아, 강화석과 같은 중요한 자원들을 획득 할 수 있어요.", TutorialMessagePosition.Bottom);
            case 4:
                return new MessageTutorial(3, 4).SetMessage("입장에 필요한 각 일일던전의 열쇠는 매일 재충전 된답니다.", TutorialMessagePosition.Bottom);
            case 5:
                return new MessageTutorial(4, 5).SetMessage("고대의 탑은 신비로운 힘과 각종 시련이 잠든 탑이에요.", TutorialMessagePosition.Bottom);
            case 6:
                return new MessageTutorial(5, 6).SetMessage("각 층을 클리어하고 다양한 보상을 획득할 수 있어요!", TutorialMessagePosition.Bottom);
        }

        return null;
    }

    public void RegistStart(int id, TutorialBase tutorialBase)
    {
        switch(id)
        {  
            case 1:
                MainProgressOpenPopup mainProgressOpenPopup = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false).GetComponent<MainProgressOpenPopup>();
                mainProgressOpenPopup.Open(dailyDungeonUnlockData);
                mainProgressOpenPopup.OnEndSubject.Take(1).Subscribe(_ =>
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
            attendanceStartPopup.SetActive(true);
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
