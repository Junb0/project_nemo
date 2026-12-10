using UnityEngine;
using UniRx;
using UnityEngine.UI;
using System.Linq;
using Zenject;

public class TutorialEquipmentUpgrade : TutorialSequnceBase
{
    private System.IDisposable disposable;
    [Inject] private PopupAgent popupAgent;

    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private Button equipButton;
    [SerializeField] private EquipmentLevelUpUI equipmentLevelUpUI;
    [SerializeField] private EquipmentList equipmentList;
    [SerializeField] private MainProgressOpenPopup.MainProgressData equipmentUnlockData;
    [SerializeField] private MainProgressOpenPopup.MainProgressData getGoldData;
    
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

            if(lastCleared.world == 1 && lastCleared.stage == 3)
            {
                if(!tutorialDB.IsClearedTutorial(id))
                {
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
                SaveDataManager.Instance.SetLock(true);
                return new MessageTutorial(0, 1).SetMessage("골드와 강화석을 사용해서 장비를 레벨업 할 수 있어요.\n전에 얻었던 희귀 등급 장비를 레벨업 해볼까요?", TutorialMessagePosition.Bottom);
            case 2:
                return new ButtonClickTutorial(1, 2, mainCanvas, equipButton);
            case 3:
            
            Button targetButton = null;

            if(equipmentList.EquipmentIconList != null)
            {
                if(equipmentList.EquipmentIconList.Count > 0)
                    targetButton = equipmentList.EquipmentIconList[0].GetComponent<Button>();
            }
                // for(int i = 0; i < equipmentList.EquipmentIconList.Count; i++)
                // {
                //     if(equipmentList.EquipmentIconList[i].TargetEquipmentData.equipmentId == 5003)
                //     {
                //         Button button = equipmentList.EquipmentIconList[i].GetComponent<Button>();
                //         return new ButtonClickTutorial(2, 3, mainCanvas, button);
                //     }
                // }
            if(targetButton != null)
            {
                return new ButtonClickTutorial(2, 3, mainCanvas, targetButton);
            }
            else
            {
                return null;
            }
            case 4:
                TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();
                tutorialDB.SetClearedTutorial(this.id);
                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                itemsDB.AddItem(11, 5000); // 골드 지급
                SaveDataManager.Instance.SetLock(false);
                SaveDataManager.Instance.SaveImmediately();
                return new MessageTutorial(3, 4).SetMessage("좋아요! 우선 5레벨 까지만 강화해볼까요?\n처음이니 강화에 필요한 골드를 지급해드릴게요!", TutorialMessagePosition.Bottom);
            case 5:
                return new ButtonClickTutorial(4, 5, mainCanvas, equipmentLevelUpUI.LevelUpButton);
            case 6:
                return new ButtonClickTutorial(5, 6, mainCanvas, equipmentLevelUpUI.LevelUpButton);
            case 7:
                return new ButtonClickTutorial(6, 7, mainCanvas, equipmentLevelUpUI.LevelUpButton);
            case 8:
                return new ButtonClickTutorial(7, 8, mainCanvas, equipmentLevelUpUI.LevelUpButton);
            case 9:
                TutorialCanvas.Instance.DisableArrow();
                return new MessageTutorial(8, 9).SetMessage("장비가 더욱 강해졌네요.\n나중에 강화석을 얻게 되면 더 높은 레벨까지 올릴 수 있을거에요!", TutorialMessagePosition.Bottom);
            case 10:
                return new MessageTutorial(9, 10).SetMessage("높은 등급의 장비를 얻고 싶다면 장비 합성 기능을 이용해 보는 것도 좋아요.", TutorialMessagePosition.Bottom);
        }

        return null;
    }

    public void RegistStart(int id, TutorialBase tutorialBase)
    {
        switch(id)
        {  
            case 2:
                MainProgressOpenPopup mainProgressOpenPopup = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false).GetComponent<MainProgressOpenPopup>();
                mainProgressOpenPopup.Open(equipmentUnlockData);
                mainProgressOpenPopup.OnEndSubject.Take(1).Subscribe(_ =>
                {
                    tutorialBase.StartTutorial();
                });
                break;
            
            case 5:
                MainProgressOpenPopup mainProgressOpenPopup2 = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false).GetComponent<MainProgressOpenPopup>();
                mainProgressOpenPopup2.Open(getGoldData);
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
            if(index < 5)
            {
                Observable.Timer(System.TimeSpan.FromSeconds(0.05f)).Subscribe(_ =>
                {
                    StartTutoirial(index + 1);
                });
            }
            else
               StartTutoirial(index + 1);
        });
    }
}
