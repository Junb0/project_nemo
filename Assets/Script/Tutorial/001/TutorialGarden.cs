using UnityEngine;
using UniRx;
using UnityEngine.UI;
using System.Linq;
using Zenject;

public class TutorialGarden : TutorialSequnceBase
{
    private System.IDisposable disposable;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private Button towerButton;
    [SerializeField] private Button gardenButton;
    [SerializeField] private MainProgressOpenPopup.MainProgressData garden;
    
    private NemoInfoUI nemoInfoUI;
    private EquipmentSelectPopup equipmentSelectList;

 
    [SerializeField] private bool isActiveTutorial = true;
    [SerializeField] private int id = 2;
    [SerializeField] private AttendanceStartPopup attendanceStartPopup;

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
                return new MessageTutorial(0, 1)
                .SetMessage("네모타워 3층에 식물원이 오픈했다고 해요!", TutorialMessagePosition.Bottom);
            case 2:
                return new ButtonClickTutorial(1, 2, mainCanvas, towerButton);
            case 3:
                return new ButtonClickTutorial(2, 3, mainCanvas, gardenButton);
            case 4:
                return new MessageTutorial(3, 4).SetAnimationType(TutorialAnimationType.Down).SetMessage("아직은 <shake>텅</shake> 비어있네요..\n첫번째 식물인 네모 장미를 해금해보죠.", TutorialMessagePosition.Bottom);
            case 5:
                TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();
                tutorialDB.SetClearedTutorial(this.id);
                NemoGarden nemoGarden = FindObjectOfType<NemoGarden>();
                PlantElement plantElement = nemoGarden.PlantElements.FirstOrDefault(x => x.PlantData.id == 0);
                Button unlockButton = plantElement.UnlockButton;
                return new ButtonClickTutorial(4, 5, mainCanvas, unlockButton);
            case 6:
                return new MessageTutorial(5, 6).SetMessage("식물이 성장하려면 물이 필요하죠! 물주기를 터치해보세요.", TutorialMessagePosition.Bottom);
            case 7:
                NemoGarden nemoGarden1 = FindObjectOfType<NemoGarden>();
                PlantElement plantElement1 = nemoGarden1.PlantElements.FirstOrDefault(x => x.PlantData.id == 0);
                Button waterButton = plantElement1.AddWaterButton;
                return new ButtonClickTutorial(6, 7, mainCanvas, waterButton);
            case 8:
                return new MessageTutorial(7, 8).SetMessage("생산된 나뭇잎은 하단의 회수 버튼을 통해 획득 할 수 있어요.", TutorialMessagePosition.Bottom);
            case 9:
                return new MessageTutorial(8, 9).SetMessage("나뭇잎으로는 식물을 강화하거나 나뭇잎 상점을 통해 다양한 보너스 효과를 구매할 수 있답니다!", TutorialMessagePosition.Bottom);
        }

        return null;
    }

    public void RegistStart(int id, TutorialBase tutorialBase)
    {
        switch(id)
        {  
            case 1:
                MainProgressOpenPopup mainProgressOpenPopup = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false).GetComponent<MainProgressOpenPopup>();
                mainProgressOpenPopup.Open(garden);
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