using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;
using UnityEngine.UI;
using System.Linq;
using Zenject;

public class TutorialTreasureGacha : TutorialSequnceBase
{
    private System.IDisposable disposable;

    [SerializeField] private ShopCategory shopCategory;
    [SerializeField] private Canvas mainCanvas;
    [SerializeField] private Button shopButton;
    [SerializeField] private Button gachaButton;
    [SerializeField] private Button nemoTowerButton;
    [SerializeField] private Button treasureTowerButton;
    [SerializeField] private DisplayUnitList displayUnitList;
    [SerializeField] private ScrollRect shopScroll;
    
    private NemoInfoUI nemoInfoUI;
    private EquipmentSelectPopup equipmentSelectList;
    [Inject] private PopupAgent popupAgent;
    [SerializeField] private MainProgressOpenPopup.MainProgressData getDiaData;
 

 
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

            if(lastCleared.world == 1 && lastCleared.stage == 7)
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
                return new MessageTutorial(0, 1).SetMessage("왕국에 보물창고가 개장했어요!", TutorialMessagePosition.Bottom);
            case 2:
                return new MessageTutorial(1, 2).SetMessage($"창고에 보관할 보물을 획득해 볼까요?", TutorialMessagePosition.Bottom);
            case 3:
                return new ButtonClickTutorial(2, 3, mainCanvas, shopButton);
            case 4:
                ItemsDB itemsDB = DatabaseCenter.Get<ItemsDB>();
                if(itemsDB.GetItem(19).value < 1)
                    itemsDB.AddItem(19, 1);
                TreasureGachaButton nemoGachaButton = gachaButton.GetComponent<TreasureGachaButton>();
                nemoGachaButton.SetWaitingSave(false);
                int[] ids = new int[] { 528 };
                nemoGachaButton.SetConstResult(ids);
                ButtonClickTutorial buttonClickTutorial = new ButtonClickTutorial(3, 4, mainCanvas, gachaButton);

                shopScroll.verticalNormalizedPosition = 0.2f;
                shopScroll.velocity = Vector2.zero;
                
                buttonClickTutorial.OnTutorialEnd.Take(1).Subscribe((_) =>
                {
                    nemoGachaButton.SetConstResult(null);
                    nemoGachaButton.SetWaitingSave(true);
                });
                TutorialDB tutorialDB = DatabaseCenter.Get<TutorialDB>();
                tutorialDB.SetClearedTutorial(this.id);
                return buttonClickTutorial;

            case 5:
                return new MessageTutorial(4, 5).SetMessage("보물을 획득하셨네요! 보물을 확인하러 가볼까요?", TutorialMessagePosition.Bottom);
            case 6:
                return new ButtonClickTutorial(5, 6, mainCanvas, nemoTowerButton);
            case 7:
                return new ButtonClickTutorial(6, 7, mainCanvas, treasureTowerButton);
            case 8:
                TreasurePopup treasurePopup = FindObjectOfType<TreasurePopup>();
                TreasureListElement element = null;

                ScrollRect scrollView = treasurePopup.ScrollRect;
                // scrollView.verticalNormalizedPosition = 0.1f;
                scrollView.velocity = Vector2.zero;
                for(int i = 0; i < treasurePopup.ElementList.Count; ++i)
                {
                    if(treasurePopup.ElementList[i].CurrentTreasureData.id == 528)
                    {
                        element = treasurePopup.ElementList[i];
                        break;
                    }
                }
            
                Button nemoButton = element.GetComponent<Button>();
                return new ButtonClickTutorial(7, 8, mainCanvas, nemoButton);
            case 9:
                TreasureInfoPopup treasureInfoPopup = FindObjectOfType<TreasureInfoPopup>();
                Button equipIcon = treasureInfoPopup.LevelUpButton;
                return new ButtonClickTutorial(8, 9, mainCanvas, equipIcon);
            case 10:
                return new MessageTutorial(9, 10).SetMessage("보물은 “보유하기만 해도” 각 보물의 고유 효과가 적용돼요!", TutorialMessagePosition.Bottom);
            case 11:
                return new MessageTutorial(10, 11).SetMessage("동일한 보물을 획득하여 경험치를 올리면 보물을 레벨업 할 수 있어요.", TutorialMessagePosition.Bottom);
            case 12:
                SaveDataManager.Instance.SetLock(false);
                return new MessageTutorial(11, 12).SetMessage("보물을 레벨업 할 수록 보물의 고유 효과가 더욱 강해져요! ", TutorialMessagePosition.Bottom);
        }

        return null;
    }

    public void RegistStart(int id, TutorialBase tutorialBase)
    {
        switch(id)
        {
            case 4:
                MainProgressOpenPopup mainProgressOpenPopup = popupAgent.PushPopup("Popup/MainProgressOpenPopup", false).GetComponent<MainProgressOpenPopup>();
                mainProgressOpenPopup.Open(getDiaData);
                mainProgressOpenPopup.OnEndSubject.Take(1).Subscribe(_ =>
                {
                    shopScroll.verticalNormalizedPosition = 0.2f;
                    shopScroll.velocity = Vector2.zero;
                    tutorialBase.StartTutorial();
                });
                // Observable.NextFrame().Subscribe(_ =>
                // {
                //     shopCategory.Change(1);
                // });
                break;
            case 5:

            TreasureGachaPopup treasureGachaPopup = FindObjectOfType<TreasureGachaPopup>();

                treasureGachaPopup.gameObject
                    .ObserveEveryValueChanged(x => treasureGachaPopup.gameObject.activeSelf)
                    .Where(x => !x)
                    .Take(1).Subscribe((_) =>
                    {
                        tutorialBase.StartTutorial();
                    });
                break;
            case 8:
                // Observable.EveryUpdate().Where(_ => equipmentSelectList != null).Take(1).Subscribe(_ =>
                // {
                //     tutorialBase.StartTutorial();
                // });
                // break;

                Observable.NextFrame().Subscribe(_ =>
                {
                    Observable.NextFrame().Subscribe(_ =>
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
