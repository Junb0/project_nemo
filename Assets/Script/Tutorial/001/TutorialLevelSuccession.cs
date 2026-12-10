using UnityEngine;
using UniRx;
using UnityEngine.UI;
using System.Linq;
using Zenject;

public class TutorialLevelSuccession : TutorialSequnceBase
{
    private System.IDisposable disposable;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private Button towerButton;
    [SerializeField] private Button factoryButton;
    [SerializeField] private MainProgressOpenPopup.MainProgressData successionData;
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

            if(lastCleared.world == 1 && lastCleared.stage == 8)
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
                return new MessageTutorial(0, 1).SetMessage("대장! 혹시 레벨이 낮아 사용하지 못하는 네모가 있으신가요?", TutorialMessagePosition.Bottom);
            case 2:
                return new ButtonClickTutorial(1, 2, mainCanvas, towerButton);
            case 3:
                return new ButtonClickTutorial(2, 3, mainCanvas, factoryButton);
            case 4:
                return new MessageTutorial(3, 4).SetMessage("맨 위의 5개 슬롯에는 가장 높은 레벨의 최강의 네모 5명이 표시돼요!", TutorialMessagePosition.Bottom);
            case 5:
                return new MessageTutorial(4, 5).SetMessage("하단의 비어있는 슬롯에 네모를 장착하면, 해당 네모의 레벨을 최강의 네모들 중 가장 낮은 네모의 레벨로 고정시켜요!", TutorialMessagePosition.Bottom);
            case 6:
                return new MessageTutorial(5, 6).SetMessage("성장이 덜 된 네모를 즉시 전장에 투입하고 싶을 때 유용한 기능이죠!", TutorialMessagePosition.Bottom);
            case 7:
                return new MessageTutorial(6, 7).SetMessage("주의할 점이 있어요. 레벨을 승계받고 있는 네모는 훈련티켓을 사용할 수 없어요.", TutorialMessagePosition.Bottom);
            case 8:
                return new MessageTutorial(7, 8).SetMessage("또 네모를 슬롯에서 해제하면 24시간동안 해당 슬롯은 사용할 수 없게 돼요.", TutorialMessagePosition.Bottom);
            case 9:
                return new MessageTutorial(8, 9).SetMessage("상황에 맞게 효과적으로 사용해보세요!", TutorialMessagePosition.Bottom);
        }

        return null;
    }

    public void RegistStart(int id, TutorialBase tutorialBase)
    {
        switch(id)
        {  
            case 1:
                MainProgressOpenPopup mainProgressOpenPopup2 = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false).GetComponent<MainProgressOpenPopup>();
                mainProgressOpenPopup2.Open(successionData);
                mainProgressOpenPopup2.OnEndSubject.Take(1).Subscribe(_ =>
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
